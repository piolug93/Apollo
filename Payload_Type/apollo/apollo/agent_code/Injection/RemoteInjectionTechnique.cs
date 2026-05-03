using ApolloInterop.Classes.Core;
using Injection.Isolation;

namespace Injection
{
    internal sealed class RemoteInjectionTechnique : InjectionTechnique
    {
        private readonly IsolatedTechniqueLoader _loader;
        private readonly string _instanceId;
        private bool _released;

        public RemoteInjectionTechnique(IsolatedTechniqueLoader loader, string instanceId)
        {
            _loader = loader;
            _instanceId = instanceId;
        }

        public override bool Inject(string arguments = "")
        {
            try
            {
                return _loader.Inject(_instanceId, arguments);
            }
            finally
            {
                ReleaseRemoteInstance();
            }
        }

        ~RemoteInjectionTechnique()
        {
            ReleaseRemoteInstance();
        }

        private void ReleaseRemoteInstance()
        {
            if (_released)
            {
                return;
            }

            _released = true;
            try
            {
                _loader.ReleaseInstance(_instanceId);
            }
            catch
            {
            }
        }
    }
}
