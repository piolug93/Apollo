using Injection.Isolation;
using System;
using System.Reflection;

namespace Injection
{
    internal static class TechniqueDomainFactory
    {
        private const string DomainNamePrefix = "ApolloInjectionTechnique";

        public static AppDomain CreateDomain(string name)
        {
            AppDomainSetup setup = new AppDomainSetup
            {
                ApplicationBase = AppDomain.CurrentDomain.SetupInformation.ApplicationBase,
                PrivateBinPath = AppDomain.CurrentDomain.SetupInformation.PrivateBinPath
            };

            string domainName = string.IsNullOrEmpty(name)
                ? $"{DomainNamePrefix}-{Guid.NewGuid()}"
                : $"{DomainNamePrefix}-{name}-{Guid.NewGuid()}";

            return AppDomain.CreateDomain(domainName, null, setup);
        }

        public static IsolatedTechniqueLoader CreateLoader(AppDomain domain)
        {
            Type loaderType = typeof(IsolatedTechniqueLoader);
            Assembly loaderAssembly = loaderType.Assembly;
            Assembly hostAssembly = typeof(InjectionManager).Assembly;

            if (TryCreateLoaderFromPath(domain, loaderType, loaderAssembly, out IsolatedTechniqueLoader loader))
            {
                AssemblyLoadHelper.EnsureAvailableInDomain(domain, hostAssembly);
                return loader;
            }

            AssemblyLoadHelper.EnsureAvailableInDomain(domain, loaderAssembly);
            AssemblyLoadHelper.EnsureAvailableInDomain(domain, hostAssembly);
            return CreateLoaderFromAssemblyName(domain, loaderType, loaderAssembly);
        }

        public static void Unload(AppDomain domain)
        {
            try
            {
                AppDomain.Unload(domain);
            }
            catch
            {
            }
        }

        private static bool TryCreateLoaderFromPath(
            AppDomain domain,
            Type loaderType,
            Assembly loaderAssembly,
            out IsolatedTechniqueLoader loader)
        {
            if (!AssemblyLoadHelper.TryGetAssemblyPath(loaderAssembly, out string loaderAssemblyPath))
            {
                loader = null!;
                return false;
            }

            loader = (IsolatedTechniqueLoader)domain.CreateInstanceFromAndUnwrap(
                loaderAssemblyPath,
                loaderType.FullName!);
            return true;
        }

        private static IsolatedTechniqueLoader CreateLoaderFromAssemblyName(
            AppDomain domain,
            Type loaderType,
            Assembly loaderAssembly)
        {
            return (IsolatedTechniqueLoader)domain.CreateInstanceAndUnwrap(
                loaderAssembly.FullName,
                loaderType.FullName!);
        }
    }
}
