#define COMMAND_NAME_UPPER

#if DEBUG
#define UNLOAD_INJECTION_TECHNIQUE_DOMAIN
#endif

#if UNLOAD_INJECTION_TECHNIQUE_DOMAIN

using ApolloInterop.Classes;
using ApolloInterop.Interfaces;
using ApolloInterop.Structs.MythicStructs;
using System.Runtime.Serialization;

namespace Tasks
{
    public class unload_injection_technique_domain : Tasking
    {
        [DataContract]
        internal struct UnloadInjectionTechniqueDomainParameters
        {
            [DataMember(Name = "domain_id")]
            public string DomainId;
            [DataMember(Name = "domain_name")]
            public string DomainName;
        }

        public unload_injection_technique_domain(IAgent agent, MythicTask data) : base(agent, data)
        {
        }

        public override void Start()
        {
            MythicTaskResponse resp;
            try
            {
                UnloadInjectionTechniqueDomainParameters parameters =
                    _jsonSerializer.Deserialize<UnloadInjectionTechniqueDomainParameters>(_data.Parameters);

                if (string.IsNullOrEmpty(parameters.DomainId))
                {
                    resp = CreateTaskResponse("Domain id is required.", true, "error");
                }
                else
                {
                    string domainName = string.IsNullOrEmpty(parameters.DomainName)
                        ? parameters.DomainId
                        : parameters.DomainName;
                    resp = _agent.GetInjectionManager().UnloadTechniqueDomain(parameters.DomainId)
                        ? CreateTaskResponse($"Unloaded injection technique domain {domainName}.", true)
                        : CreateTaskResponse($"Unable to unload injection technique domain {domainName}.", true, "error");
                }
            }
            catch (System.Exception ex)
            {
                resp = CreateTaskResponse($"Invalid unload_injection_technique_domain parameters: {ex.Message}", true, "error");
            }

            _agent.GetTaskManager().AddTaskResponseToQueue(resp);
        }
    }
}

#endif
