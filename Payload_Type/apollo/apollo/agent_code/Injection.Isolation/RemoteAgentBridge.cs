using ApolloInterop.Interfaces;
using System;

namespace Injection.Isolation
{
    public sealed class RemoteAgentBridge : MarshalByRefObject
    {
        private readonly IAgent _agent;
        private readonly RemoteApiBridge _api;

        public RemoteAgentBridge(IAgent agent)
        {
            _agent = agent;
            _api = new RemoteApiBridge(agent.GetApi());
        }

        public void Start() => _agent.Start();
        public void Exit() => _agent.Exit();
        public void SetSleep(int seconds, double jitter = 0) => _agent.SetSleep(seconds, jitter);
        public bool IsAlive() => _agent.IsAlive();
        public string GetUUID() => _agent.GetUUID();
        public void SetUUID(string newUUID) => _agent.SetUUID(newUUID);
        public void AcquireOutputLock() => _agent.AcquireOutputLock();
        public void ReleaseOutputLock() => _agent.ReleaseOutputLock();
        public RemoteApiBridge GetApiBridge() => _api;

        public override object InitializeLifetimeService()
        {
            return null!;
        }
    }
}
