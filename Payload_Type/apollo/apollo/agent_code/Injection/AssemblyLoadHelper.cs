using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;

namespace Injection
{
    internal static class AssemblyLoadHelper
    {
        private const string CosturaAssemblyLoaderType = "Costura.AssemblyLoader";

        public static void EnsureAvailableInDomain(AppDomain domain, Assembly assembly)
        {
            if (!TryAttachCosturaAssemblyResolver(domain))
            {
                LoadWithDependencies(domain, assembly, new HashSet<string>());
            }
        }

        public static bool TryGetAssemblyPath(Assembly assembly, out string assemblyPath)
        {
            if (IsMatchingAssemblyPath(assembly.Location, assembly))
            {
                assemblyPath = assembly.Location;
                return true;
            }

            try
            {
                Uri codeBase = new Uri(assembly.CodeBase);
                assemblyPath = codeBase.LocalPath;
                return IsMatchingAssemblyPath(assemblyPath, assembly);
            }
            catch
            {
                assemblyPath = string.Empty;
                return false;
            }
        }

        private static bool TryAttachCosturaAssemblyResolver(AppDomain domain)
        {
            Type? costuraLoader = AppDomain.CurrentDomain
                .GetAssemblies()
                .Select(a => a.GetType(CosturaAssemblyLoaderType, false))
                .FirstOrDefault(t => t != null);

            MethodInfo? attach = costuraLoader?.GetMethod(
                "Attach",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);

            if (attach == null)
            {
                return false;
            }

            try
            {
                CrossAppDomainDelegate attachDelegate =
                    (CrossAppDomainDelegate)Delegate.CreateDelegate(typeof(CrossAppDomainDelegate), attach);
                domain.DoCallBack(attachDelegate);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void LoadWithDependencies(AppDomain domain, Assembly assembly, HashSet<string> loadedAssemblies)
        {
            if (!loadedAssemblies.Add(assembly.FullName))
            {
                return;
            }

            foreach (AssemblyName reference in assembly.GetReferencedAssemblies())
            {
                if (ShouldSkipPreload(reference))
                {
                    continue;
                }

                if (TryFindLoadedAssembly(reference, out Assembly referencedAssembly))
                {
                    LoadWithDependencies(domain, referencedAssembly, loadedAssemblies);
                    continue;
                }

                try
                {
                    domain.Load(reference);
                }
                catch
                {
                }
            }

            if (TryReadAssemblyBytes(assembly, out byte[] assemblyBytes))
            {
                domain.Load(assemblyBytes);
                return;
            }

            domain.Load(assembly.GetName());
        }

        private static bool ShouldSkipPreload(AssemblyName reference)
        {
            string name = reference.Name;
            return name == "mscorlib" ||
                   name == "netstandard" ||
                   name.StartsWith("System", StringComparison.OrdinalIgnoreCase) ||
                   name.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryFindLoadedAssembly(AssemblyName assemblyName, out Assembly assembly)
        {
            assembly = AppDomain.CurrentDomain
                .GetAssemblies()
                .FirstOrDefault(a => AssemblyName.ReferenceMatchesDefinition(a.GetName(), assemblyName));

            return assembly != null;
        }

        private static bool IsMatchingAssemblyPath(string assemblyPath, Assembly assembly)
        {
            if (string.IsNullOrEmpty(assemblyPath) || !File.Exists(assemblyPath))
            {
                return false;
            }

            try
            {
                AssemblyName candidate = AssemblyName.GetAssemblyName(assemblyPath);
                return AssemblyName.ReferenceMatchesDefinition(candidate, assembly.GetName());
            }
            catch
            {
                return false;
            }
        }

        private static bool TryReadAssemblyBytes(Assembly assembly, out byte[] assemblyBytes)
        {
            if (TryGetAssemblyPath(assembly, out string assemblyPath))
            {
                assemblyBytes = File.ReadAllBytes(assemblyPath);
                return true;
            }

            if (TryReadCosturaAssemblyBytes(assembly.GetName(), out assemblyBytes))
            {
                return true;
            }

            assemblyBytes = new byte[0];
            return false;
        }

        private static bool TryReadCosturaAssemblyBytes(AssemblyName assemblyName, out byte[] assemblyBytes)
        {
            string normalizedName = assemblyName.Name.ToLowerInvariant();
            string[] resourceNames =
            {
                $"costura.{normalizedName}.dll.compressed",
                $"costura.{normalizedName}.dll",
                $"costura.{normalizedName}.exe.compressed",
                $"costura.{normalizedName}.exe"
            };

            foreach (Assembly resourceAssembly in GetResourceAssemblies())
            {
                foreach (string resourceName in resourceNames)
                {
                    using (Stream resourceStream = resourceAssembly.GetManifestResourceStream(resourceName))
                    {
                        if (resourceStream == null)
                        {
                            continue;
                        }

                        assemblyBytes = resourceName.EndsWith(".compressed", StringComparison.OrdinalIgnoreCase)
                            ? Decompress(resourceStream)
                            : ReadAllBytes(resourceStream);
                        return assemblyBytes.Length > 0;
                    }
                }
            }

            assemblyBytes = new byte[0];
            return false;
        }

        private static IEnumerable<Assembly> GetResourceAssemblies()
        {
            Assembly entryAssembly = Assembly.GetEntryAssembly();
            if (entryAssembly != null)
            {
                yield return entryAssembly;
            }

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (entryAssembly != null && assembly == entryAssembly)
                {
                    continue;
                }

                yield return assembly;
            }
        }

        private static byte[] Decompress(Stream stream)
        {
            using (DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress))
            {
                return ReadAllBytes(deflateStream);
            }
        }

        private static byte[] ReadAllBytes(Stream stream)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }
    }
}
