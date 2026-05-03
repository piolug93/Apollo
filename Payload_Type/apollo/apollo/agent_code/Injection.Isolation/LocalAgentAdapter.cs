using ApolloInterop.Features.KerberosTickets;
using ApolloInterop.Interfaces;
using System;
using System.Threading;

namespace Injection.Isolation
{
    internal sealed class LocalAgentAdapter : IAgent
    {
        private readonly RemoteAgentBridge _agentBridge;
        private readonly IApi _api;

        public LocalAgentAdapter(RemoteAgentBridge agentBridge)
        {
            _agentBridge = agentBridge;
            _api = new LocalApiAdapter(agentBridge.GetApiBridge());
        }

        public void Start() => _agentBridge.Start();
        public void Exit() => _agentBridge.Exit();
        public void SetSleep(int seconds, double jitter = 0) => _agentBridge.SetSleep(seconds, jitter);
        public void Sleep(WaitHandle[] handles = null!) => throw UnsupportedAgentMember(nameof(Sleep));
        public bool IsAlive() => _agentBridge.IsAlive();
        public string GetUUID() => _agentBridge.GetUUID();
        public void SetUUID(string newUUID) => _agentBridge.SetUUID(newUUID);
        public void AcquireOutputLock() => _agentBridge.AcquireOutputLock();
        public void ReleaseOutputLock() => _agentBridge.ReleaseOutputLock();
        public ITaskManager GetTaskManager() => throw UnsupportedAgentMember(nameof(GetTaskManager));
        public IPeerManager GetPeerManager() => throw UnsupportedAgentMember(nameof(GetPeerManager));
        public ISocksManager GetSocksManager() => throw UnsupportedAgentMember(nameof(GetSocksManager));
        public IRpfwdManager GetRpfwdManager() => throw UnsupportedAgentMember(nameof(GetRpfwdManager));
        public IC2ProfileManager GetC2ProfileManager() => throw UnsupportedAgentMember(nameof(GetC2ProfileManager));
        public IFileManager GetFileManager() => throw UnsupportedAgentMember(nameof(GetFileManager));
        public IIdentityManager GetIdentityManager() => throw UnsupportedAgentMember(nameof(GetIdentityManager));
        public IProcessManager GetProcessManager() => throw UnsupportedAgentMember(nameof(GetProcessManager));
        public IInjectionManager GetInjectionManager() => throw UnsupportedAgentMember(nameof(GetInjectionManager));
        public ITicketManager GetTicketManager() => throw UnsupportedAgentMember(nameof(GetTicketManager));
        public IApi GetApi() => _api;

        private static NotSupportedException UnsupportedAgentMember(string memberName)
        {
            return new NotSupportedException(
                $"{memberName} is not available inside an isolated injection technique AppDomain. " +
                "Only the API resolver and primitive agent operations are bridged.");
        }
    }
}
