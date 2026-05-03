using System;
using Injection.Isolation;

namespace Injection
{
    internal sealed class TechniqueDomainRegistration
    {
        public TechniqueDomainRegistration(
            string domainId,
            string domainName,
            string packageChecksum,
            AppDomain domain,
            IsolatedTechniqueLoader loader,
            bool isPackageDomain)
        {
            DomainId = domainId;
            DomainName = domainName;
            PackageChecksum = packageChecksum;
            Domain = domain;
            Loader = loader;
            IsPackageDomain = isPackageDomain;
        }

        public string DomainId { get; }

        public string DomainName { get; }

        public string PackageChecksum { get; }

        public AppDomain Domain { get; }

        public IsolatedTechniqueLoader Loader { get; }

        public bool IsPackageDomain { get; }
    }
}
