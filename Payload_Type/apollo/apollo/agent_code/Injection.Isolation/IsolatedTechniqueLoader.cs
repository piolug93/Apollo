using ApolloInterop.Classes.Core;
using ApolloInterop.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Injection.Isolation
{
    public sealed class IsolatedTechniqueLoader : MarshalByRefObject
    {
        private readonly ConcurrentDictionary<string, Type> _techniques = new ConcurrentDictionary<string, Type>();
        private readonly ConcurrentDictionary<string, InjectionTechnique> _instances = new ConcurrentDictionary<string, InjectionTechnique>();
        private readonly ConcurrentDictionary<string, bool> _loadedPackages = new ConcurrentDictionary<string, bool>();
        private IAgent _agent = null!;
        private string _lastLoadErrors = string.Empty;

        public void Initialize(RemoteAgentBridge agent)
        {
            _agent = new LocalAgentAdapter(agent);
        }

        public string[] LoadTechnique(byte[] assembly)
        {
            return LoadTechnique(assembly, string.Empty);
        }

        public string[] LoadTechnique(byte[] assembly, string packageChecksum)
        {
            if (!string.IsNullOrEmpty(packageChecksum) && _loadedPackages.ContainsKey(packageChecksum))
            {
                return _techniques.Keys.ToArray();
            }

            Assembly loadedAssembly = Assembly.Load(assembly);
            Type[] loadedTypes = TypeLoadDiagnostics.GetLoadableTypes(loadedAssembly, out _lastLoadErrors);
            RegisterTechniqueTypes(loadedTypes);

            if (!string.IsNullOrEmpty(packageChecksum))
            {
                _loadedPackages[packageChecksum] = true;
            }

            if (_techniques.IsEmpty && !string.IsNullOrEmpty(_lastLoadErrors))
            {
                throw new InvalidOperationException(
                    $"Unable to load injection technique types from {loadedAssembly.FullName}.{Environment.NewLine}{_lastLoadErrors}");
            }

            return _techniques.Keys.ToArray();
        }

        public string GetLastLoadErrors() => _lastLoadErrors;

        public string CreateInstance(string technique, byte[] code, int pid)
        {
            return CreateAndStoreInstance(technique, code, pid);
        }

        public string CreateInstance(string technique, byte[] code, IntPtr hProcess)
        {
            return CreateAndStoreInstance(technique, code, hProcess);
        }

        public bool Inject(string instanceId, string arguments)
        {
            return _instances[instanceId].Inject(arguments);
        }

        public void ReleaseInstance(string instanceId)
        {
            _instances.TryRemove(instanceId, out _);
        }

        public override object InitializeLifetimeService()
        {
            return null!;
        }

        private void RegisterTechniqueTypes(IEnumerable<Type> types)
        {
            foreach (Type type in types.Where(TechniqueTypeDiscovery.IsTechniqueType))
            {
                _techniques[TechniqueTypeDiscovery.GetKey(type)] = type;
            }
        }

        private string CreateAndStoreInstance(string technique, byte[] code, object processTarget)
        {
            InjectionTechnique instance = (InjectionTechnique)Activator.CreateInstance(
                _techniques[technique],
                new[] { _agent, code, processTarget });

            string instanceId = Guid.NewGuid().ToString();
            _instances[instanceId] = instance;
            return instanceId;
        }
    }
}
