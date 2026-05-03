using ApolloInterop.Classes.Core;
using ApolloInterop.Interfaces;
using Injection.Isolation;
using System;

namespace Injection
{
    internal sealed class TechniqueRegistration
    {
        private readonly Type? _type;
        private readonly IsolatedTechniqueLoader? _loader;

        private TechniqueRegistration(
            string id,
            string key,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload,
            Type? type,
            IsolatedTechniqueLoader? loader)
        {
            Id = id;
            Key = key;
            DomainId = domainId;
            DomainName = domainName;
            PackageChecksum = packageChecksum;
            Source = source;
            CanUnload = canUnload;
            _type = type;
            _loader = loader;
        }

        public string Id { get; }

        public string Key { get; }

        public string DomainId { get; }

        public string DomainName { get; }

        public string PackageChecksum { get; }

        public string Source { get; }

        public bool CanUnload { get; }

        public Type Type => _type ?? typeof(RemoteInjectionTechnique);

        public static TechniqueRegistration Local(
            string id,
            string key,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload,
            Type type)
        {
            return new TechniqueRegistration(id, key, domainId, domainName, packageChecksum, source, canUnload, type, null);
        }

        public static TechniqueRegistration Remote(
            string id,
            string key,
            string domainId,
            string domainName,
            string packageChecksum,
            string source,
            bool canUnload,
            IsolatedTechniqueLoader loader)
        {
            return new TechniqueRegistration(id, key, domainId, domainName, packageChecksum, source, canUnload, null, loader);
        }

        public InjectionTechnique CreateInstance(IAgent agent, byte[] code, int pid)
        {
            return _type != null
                ? CreateLocalInstance(agent, code, pid)
                : CreateRemoteInstance(_loader!.CreateInstance(Key, code, pid));
        }

        public InjectionTechnique CreateInstance(IAgent agent, byte[] code, IntPtr hProcess)
        {
            return _type != null
                ? CreateLocalInstance(agent, code, hProcess)
                : CreateRemoteInstance(_loader!.CreateInstance(Key, code, hProcess));
        }

        private InjectionTechnique CreateLocalInstance(IAgent agent, byte[] code, object processTarget)
        {
            return (InjectionTechnique)Activator.CreateInstance(
                _type!,
                new[] { agent, code, processTarget });
        }

        private InjectionTechnique CreateRemoteInstance(string instanceId)
        {
            return new RemoteInjectionTechnique(_loader!, instanceId);
        }
    }
}
