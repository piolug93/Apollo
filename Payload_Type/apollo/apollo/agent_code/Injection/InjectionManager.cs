using ApolloInterop.Classes.Core;
using ApolloInterop.Interfaces;
using Injection.Isolation;
using Injection.Techniques;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

namespace Injection
{
    public class InjectionManager : IInjectionManager
    {
        private const string BuiltInDomainId = "builtin";
        private const string BuiltInDomainName = "Built-in";
        private const string BuiltInSource = "builtin";
        private const string DefaultSource = "default";
        private const string IsolatedSource = "isolated";

        private readonly IAgent _agent;
        private readonly RemoteAgentBridge _agentBridge;
        private readonly ConcurrentDictionary<string, TechniqueRegistration> _loadedTechniques = new ConcurrentDictionary<string, TechniqueRegistration>();
        private readonly ConcurrentDictionary<string, TechniqueDomainRegistration> _domains = new ConcurrentDictionary<string, TechniqueDomainRegistration>();
        private TechniqueRegistration _currentTechnique;

        public InjectionManager(IAgent agent)
        {
            _agent = agent;
            _agentBridge = new RemoteAgentBridge(agent);
            RegisterBuiltInTechniques();
            _currentTechnique = GetDefaultTechnique();
        }

        public InjectionTechnique CreateInstance(byte[] code, int pid)
        {
            return _currentTechnique.CreateInstance(_agent, code, pid);
        }

        public InjectionTechnique CreateInstance(byte[] code, IntPtr hProcess)
        {
            return _currentTechnique.CreateInstance(_agent, code, hProcess);
        }

        public InjectionTechniqueInfo GetCurrentTechnique()
        {
            return ToInfo(_currentTechnique);
        }

        public InjectionTechniqueInfo[] GetTechniques()
        {
            return _loadedTechniques.Values
                .Select(ToInfo)
                .OrderBy(t => t.Name)
                .ThenBy(t => t.DomainName)
                .ToArray();
        }

        public InjectionTechniqueCandidate[] DiscoverTechniques(byte[] assembly, string name)
        {
            string packageChecksum = ComputePackageChecksum(assembly);
            AppDomain? domain = null;
            try
            {
                domain = TechniqueDomainFactory.CreateDomain("Discovery");
                IsolatedTechniqueLoader loader = TechniqueDomainFactory.CreateLoader(domain);

                string[] techniques = TechniqueTypeDiscovery.Filter(loader.LoadTechnique(assembly, packageChecksum), name);
                return techniques
                    .Select(technique => CreateCandidate(technique, packageChecksum))
                    .ToArray();
            }
            catch
            {
                return new InjectionTechniqueCandidate[0];
            }
            finally
            {
                if (domain != null)
                {
                    TechniqueDomainFactory.Unload(domain);
                }
            }
        }

        public InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string name)
        {
            return LoadTechnique(assembly, name, isolated: true);
        }

        public InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string name, bool isolated)
        {
            string[] techniqueNames = string.IsNullOrEmpty(name)
                ? new string[0]
                : new[] { name };
            return LoadTechnique(assembly, techniqueNames, isolated, name);
        }

        public InjectionTechniqueInfo[] LoadTechnique(byte[] assembly, string[] techniqueNames, bool isolated, string domainName)
        {
            return LoadTechnique(assembly, techniqueNames, isolated, domainName, perTechniqueDomain: false);
        }

        public InjectionTechniqueInfo[] LoadTechnique(
            byte[] assembly,
            string[] techniqueNames,
            bool isolated,
            string domainName,
            bool perTechniqueDomain)
        {
            string packageChecksum = ComputePackageChecksum(assembly);
            string[] names = techniqueNames ?? new string[0];
            if (isolated && perTechniqueDomain)
            {
                return LoadTechniquesInSeparateIsolatedDomains(assembly, names, domainName, packageChecksum);
            }

            return isolated
                ? LoadTechniqueInIsolatedDomain(assembly, names, domainName, packageChecksum)
                : LoadTechniqueInCurrentDomain(assembly, names, domainName, packageChecksum);
        }

        public bool UnloadTechniqueDomain(string domainId)
        {
            if (string.IsNullOrEmpty(domainId) || !_domains.TryRemove(domainId, out TechniqueDomainRegistration domain))
            {
                return false;
            }

            string[] techniqueIds = _loadedTechniques.Values
                .Where(t => t.DomainId == domainId)
                .Select(t => t.Id)
                .ToArray();

            foreach (string techniqueId in techniqueIds)
            {
                _loadedTechniques.TryRemove(techniqueId, out _);
            }

            if (_currentTechnique.DomainId == domainId)
            {
                _currentTechnique = GetDefaultTechnique();
            }

            TechniqueDomainFactory.Unload(domain.Domain);
            return true;
        }

        public bool SetTechnique(string technique)
        {
            if (!TryResolveTechnique(technique, out TechniqueRegistration registration))
            {
                return false;
            }

            _currentTechnique = registration;
            return true;
        }

        private InjectionTechniqueInfo[] LoadTechniquesInSeparateIsolatedDomains(
            byte[] assembly,
            string[] techniqueNames,
            string domainName,
            string packageChecksum)
        {
            string[] names = techniqueNames.Length == 0
                ? DiscoverTechniques(assembly, string.Empty).Select(candidate => candidate.Name).ToArray()
                : techniqueNames;

            if (names.Length == 0)
            {
                return new InjectionTechniqueInfo[0];
            }

            List<InjectionTechniqueInfo> loaded = new List<InjectionTechniqueInfo>();
            string packageName = GetDisplayDomainName(domainName, "package");
            foreach (string techniqueName in names)
            {
                if (TryGetLoadedPackageTechnique(packageChecksum, techniqueName, out TechniqueRegistration existing))
                {
                    loaded.Add(ToInfo(existing));
                    continue;
                }

                InjectionTechniqueInfo[] technique = LoadTechniqueInNewIsolatedDomain(
                    assembly,
                    new[] { techniqueName },
                    $"{packageName}:{techniqueName}",
                    packageChecksum,
                    isPackageDomain: false);
                loaded.AddRange(technique);
            }

            return loaded.ToArray();
        }

        private InjectionTechniqueInfo[] LoadTechniqueInIsolatedDomain(
            byte[] assembly,
            string[] techniqueNames,
            string domainName,
            string packageChecksum)
        {
            if (TryGetPackageDomain(packageChecksum, out TechniqueDomainRegistration existingDomain))
            {
                return LoadTechniqueInExistingIsolatedDomain(assembly, techniqueNames, packageChecksum, existingDomain);
            }

            return LoadTechniqueInNewIsolatedDomain(
                assembly,
                techniqueNames,
                domainName,
                packageChecksum,
                isPackageDomain: true);
        }

        private InjectionTechniqueInfo[] LoadTechniqueInNewIsolatedDomain(
            byte[] assembly,
            string[] techniqueNames,
            string domainName,
            string packageChecksum,
            bool isPackageDomain)
        {
            string domainId = CreateDomainId("domain");
            string displayDomainName = GetDisplayDomainName(domainName, domainId);
            AppDomain? domain = null;

            try
            {
                domain = TechniqueDomainFactory.CreateDomain(displayDomainName);
                IsolatedTechniqueLoader loader = TechniqueDomainFactory.CreateLoader(domain);
                loader.Initialize(_agentBridge);

                string[] techniques = TechniqueTypeDiscovery.Filter(loader.LoadTechnique(assembly, packageChecksum), techniqueNames);
                if (techniques.Length == 0)
                {
                    TechniqueDomainFactory.Unload(domain);
                    return new InjectionTechniqueInfo[0];
                }

                TechniqueRegistration[] existing = GetLoadedPackageTechniques(packageChecksum, techniques);
                string[] missing = GetMissingPackageTechniques(packageChecksum, techniques);
                if (missing.Length == 0)
                {
                    TechniqueDomainFactory.Unload(domain);
                    return existing.Select(ToInfo).ToArray();
                }

                _domains[domainId] = new TechniqueDomainRegistration(
                    domainId,
                    displayDomainName,
                    packageChecksum,
                    domain,
                    loader,
                    isPackageDomain);

                return existing
                    .Select(ToInfo)
                    .Concat(RegisterRemoteTechniques(
                        missing,
                        loader,
                        domainId,
                        displayDomainName,
                        packageChecksum,
                        IsolatedSource,
                        canUnload: true))
                    .ToArray();
            }
            catch
            {
                if (domain != null)
                {
                    TechniqueDomainFactory.Unload(domain);
                }

                return new InjectionTechniqueInfo[0];
            }
        }

        private InjectionTechniqueInfo[] LoadTechniqueInExistingIsolatedDomain(
            byte[] assembly,
            string[] techniqueNames,
            string packageChecksum,
            TechniqueDomainRegistration domain)
        {
            try
            {
                string[] techniques = TechniqueTypeDiscovery.Filter(domain.Loader.LoadTechnique(assembly, packageChecksum), techniqueNames);
                TechniqueRegistration[] existing = GetLoadedPackageTechniques(packageChecksum, techniques);
                string[] missing = GetMissingPackageTechniques(packageChecksum, techniques);

                return existing
                    .Select(ToInfo)
                    .Concat(RegisterRemoteTechniques(
                        missing,
                        domain.Loader,
                        domain.DomainId,
                        domain.DomainName,
                        packageChecksum,
                        IsolatedSource,
                        canUnload: true))
                    .ToArray();
            }
            catch
            {
                return new InjectionTechniqueInfo[0];
            }
        }

        private InjectionTechniqueInfo[] LoadTechniqueInCurrentDomain(
            byte[] assembly,
            string[] techniqueNames,
            string domainName,
            string packageChecksum)
        {
            try
            {
                Assembly loadedAssembly = Assembly.Load(assembly);
                Type[] loadedTypes = TypeLoadDiagnostics.GetLoadableTypes(loadedAssembly, out string loadErrors);
                Type[] techniques = TechniqueTypeDiscovery.FilterTypes(loadedTypes, techniqueNames);

                if (techniques.Length == 0)
                {
                    if (!string.IsNullOrEmpty(loadErrors))
                    {
                        throw new InvalidOperationException(
                            $"Unable to load injection technique types from {loadedAssembly.FullName}.{Environment.NewLine}{loadErrors}");
                    }

                    return new InjectionTechniqueInfo[0];
                }

                string[] techniqueKeys = techniques
                    .Select(TechniqueTypeDiscovery.GetKey)
                    .ToArray();
                TechniqueRegistration[] existing = GetLoadedPackageTechniques(packageChecksum, techniqueKeys);
                Type[] missing = techniques
                    .Where(type => !TryGetLoadedPackageTechnique(packageChecksum, TechniqueTypeDiscovery.GetKey(type), out _))
                    .ToArray();

                if (missing.Length == 0)
                {
                    return existing.Select(ToInfo).ToArray();
                }

                string domainId;
                string displayDomainName;
                if (TryGetPackageRegistration(packageChecksum, DefaultSource, out TechniqueRegistration packageRegistration))
                {
                    domainId = packageRegistration.DomainId;
                    displayDomainName = packageRegistration.DomainName;
                }
                else
                {
                    domainId = CreateDomainId("default");
                    string assemblyDomainName = string.IsNullOrEmpty(domainName)
                        ? loadedAssembly.GetName().Name
                        : domainName;
                    displayDomainName = GetDisplayDomainName(assemblyDomainName, domainId);
                }

                return existing
                    .Select(ToInfo)
                    .Concat(RegisterLocalTechniques(
                        missing,
                        domainId,
                        displayDomainName,
                        packageChecksum,
                        DefaultSource,
                        canUnload: false))
                    .ToArray();
            }
            catch
            {
                return new InjectionTechniqueInfo[0];
            }
        }

        private void RegisterBuiltInTechniques()
        {
            foreach (Type type in GetBuiltInTechniqueTypes())
            {
                RegisterLocalTechnique(
                    type,
                    BuiltInDomainId,
                    BuiltInDomainName,
                    string.Empty,
                    BuiltInSource,
                    canUnload: false);
            }
        }

        private InjectionTechniqueInfo[] RegisterLocalTechniques(
            IEnumerable<Type> types,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload)
        {
            return types
                .Select(type => RegisterLocalTechnique(type, domainId, domainName, packageChecksum, source, canUnload))
                .Select(ToInfo)
                .ToArray();
        }

        private TechniqueRegistration RegisterLocalTechnique(
            Type type,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload)
        {
            string key = TechniqueTypeDiscovery.GetKey(type);
            if (TryGetLoadedPackageTechnique(packageChecksum, key, out TechniqueRegistration existing))
            {
                return existing;
            }

            string id = CreateTechniqueId(domainId, key);
            TechniqueRegistration registration = TechniqueRegistration.Local(
                id,
                key,
                domainId,
                domainName,
                packageChecksum,
                source,
                canUnload,
                type);
            _loadedTechniques[id] = registration;
            return registration;
        }

        private InjectionTechniqueInfo[] RegisterRemoteTechniques(
            IEnumerable<string> techniques,
            IsolatedTechniqueLoader loader,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload)
        {
            return techniques
                .Select(technique => RegisterRemoteTechnique(technique, loader, domainId, domainName, packageChecksum, source, canUnload))
                .Select(ToInfo)
                .ToArray();
        }

        private TechniqueRegistration RegisterRemoteTechnique(
            string key,
            IsolatedTechniqueLoader loader,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload)
        {
            if (TryGetLoadedPackageTechnique(packageChecksum, key, out TechniqueRegistration existing))
            {
                return existing;
            }

            string id = CreateTechniqueId(domainId, key);
            TechniqueRegistration registration = TechniqueRegistration.Remote(
                id,
                key,
                domainId,
                domainName,
                packageChecksum,
                source,
                canUnload,
                loader);
            _loadedTechniques[id] = registration;
            return registration;
        }

        private bool TryResolveTechnique(string technique, out TechniqueRegistration registration)
        {
            if (_loadedTechniques.TryGetValue(technique, out registration))
            {
                return true;
            }

            TechniqueRegistration[] matches = _loadedTechniques.Values
                .Where(t => TechniqueTypeDiscovery.MatchesName(t.Key, technique))
                .ToArray();

            if (matches.Length == 1)
            {
                registration = matches[0];
                return true;
            }

            registration = null!;
            return false;
        }

        private bool TryGetPackageDomain(string packageChecksum, out TechniqueDomainRegistration registration)
        {
            registration = _domains.Values.FirstOrDefault(domain =>
                domain.IsPackageDomain &&
                string.Equals(domain.PackageChecksum, packageChecksum, StringComparison.OrdinalIgnoreCase));

            return registration != null;
        }

        private bool TryGetPackageRegistration(string packageChecksum, string source, out TechniqueRegistration registration)
        {
            registration = _loadedTechniques.Values.FirstOrDefault(technique =>
                string.Equals(technique.PackageChecksum, packageChecksum, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(technique.Source, source, StringComparison.Ordinal));

            return registration != null;
        }

        private TechniqueRegistration[] GetLoadedPackageTechniques(string packageChecksum, IEnumerable<string> techniques)
        {
            List<TechniqueRegistration> loaded = new List<TechniqueRegistration>();
            foreach (string technique in techniques)
            {
                if (TryGetLoadedPackageTechnique(packageChecksum, technique, out TechniqueRegistration registration) &&
                    loaded.All(existing => existing.Id != registration.Id))
                {
                    loaded.Add(registration);
                }
            }

            return loaded.ToArray();
        }

        private string[] GetMissingPackageTechniques(string packageChecksum, IEnumerable<string> techniques)
        {
            return techniques
                .Where(technique => !TryGetLoadedPackageTechnique(packageChecksum, technique, out _))
                .ToArray();
        }

        private bool TryGetLoadedPackageTechnique(string packageChecksum, string technique, out TechniqueRegistration registration)
        {
            if (string.IsNullOrEmpty(packageChecksum))
            {
                registration = null!;
                return false;
            }

            registration = _loadedTechniques.Values.FirstOrDefault(loaded =>
                string.Equals(loaded.PackageChecksum, packageChecksum, StringComparison.OrdinalIgnoreCase) &&
                TechniqueTypeDiscovery.MatchesName(loaded.Key, technique));

            return registration != null;
        }

        private TechniqueRegistration GetDefaultTechnique()
        {
            Type defaultType = TechniqueCatalog.DefaultTechniqueType;
            string defaultKey = TechniqueTypeDiscovery.GetKey(defaultType);
            string defaultId = CreateTechniqueId(BuiltInDomainId, defaultKey);
            return _loadedTechniques.TryGetValue(defaultId, out TechniqueRegistration registration)
                ? registration
                : RegisterLocalTechnique(defaultType, BuiltInDomainId, BuiltInDomainName, string.Empty, BuiltInSource, canUnload: false);
        }

        private InjectionTechniqueInfo ToInfo(TechniqueRegistration registration)
        {
            return new InjectionTechniqueInfo
            {
                Id = registration.Id,
                Name = registration.Key,
                DomainId = registration.DomainId,
                DomainName = registration.DomainName,
                PackageChecksum = registration.PackageChecksum,
                Source = registration.Source,
                CanUnload = registration.CanUnload,
                IsCurrent = registration.Id == _currentTechnique?.Id
            };
        }

        private InjectionTechniqueCandidate CreateCandidate(string technique, string packageChecksum)
        {
            bool isLoaded = TryGetLoadedPackageTechnique(packageChecksum, technique, out TechniqueRegistration registration);
            return new InjectionTechniqueCandidate
            {
                Name = technique,
                ExistingCount = _loadedTechniques.Values.Count(t => TechniqueTypeDiscovery.MatchesName(t.Key, technique)),
                PackageChecksum = packageChecksum,
                IsLoaded = isLoaded,
                LoadedId = isLoaded ? registration.Id : string.Empty,
                LoadedDomainId = isLoaded ? registration.DomainId : string.Empty,
                LoadedDomainName = isLoaded ? registration.DomainName : string.Empty
            };
        }

        private static string ComputePackageChecksum(byte[] assembly)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return BitConverter
                    .ToString(sha256.ComputeHash(assembly))
                    .Replace("-", string.Empty)
                    .ToLowerInvariant();
            }
        }

        private static string CreateTechniqueId(string domainId, string technique)
        {
            return $"{domainId}:{technique}";
        }

        private static string CreateDomainId(string prefix)
        {
            return $"{prefix}_{Guid.NewGuid():N}";
        }

        private static string GetDisplayDomainName(string domainName, string domainId)
        {
            return string.IsNullOrEmpty(domainName)
                ? domainId
                : domainName;
        }

        private static Type[] GetBuiltInTechniqueTypes()
        {
            return TechniqueCatalog.Assembly
                .GetTypes()
                .Where(TechniqueTypeDiscovery.IsTechniqueType)
                .ToArray();
        }
    }
}
