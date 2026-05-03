#define COMMAND_NAME_UPPER

#if DEBUG
#define SET_INJECTION_TECHNIQUE
#endif

#if SET_INJECTION_TECHNIQUE

using ApolloInterop.Classes;
using ApolloInterop.Classes.Core;
using ApolloInterop.Interfaces;
using ApolloInterop.Structs.MythicStructs;
using System.Runtime.Serialization;

namespace Tasks
{
    public class set_injection_technique : Tasking
    {
        [DataContract]
        internal struct SetInjectionTechniqueParameters
        {
            [DataMember(Name = "id")]
            public string Id;
            [DataMember(Name = "name")]
            public string Name;
        }

        public set_injection_technique(IAgent agent, ApolloInterop.Structs.MythicStructs.MythicTask data) : base(agent, data)
        {
        }


        public override void Start()
        {
            MythicTaskResponse resp;
            try
            {
                SetInjectionTechniqueParameters parameters = GetParameters();
                string technique = string.IsNullOrEmpty(parameters.Id)
                    ? parameters.Name
                    : parameters.Id;

                if (string.IsNullOrEmpty(technique))
                {
                    resp = CreateTaskResponse(
                        _jsonSerializer.Serialize(_agent.GetInjectionManager().GetTechniques()),
                        true);
                }
                else if (_agent.GetInjectionManager().SetTechnique(technique))
                {
                    InjectionTechniqueInfo current = _agent.GetInjectionManager().GetCurrentTechnique();
                    resp = CreateTaskResponse(
                        $"Set injection technique to {current.Name} ({current.DomainName})",
                        true);
                }
                else
                {
                    resp = CreateTaskResponse($"Unknown or ambiguous technique: {technique}", true, "error");
                }
            }
            catch (System.Exception ex)
            {
                resp = CreateTaskResponse($"Invalid set_injection_technique parameters: {ex.Message}", true, "error");
            }

            _agent.GetTaskManager().AddTaskResponseToQueue(resp);
        }

        private SetInjectionTechniqueParameters GetParameters()
        {
            string parameters = (_data.Parameters ?? string.Empty).TrimStart();
            if (string.IsNullOrEmpty(parameters))
            {
                return new SetInjectionTechniqueParameters();
            }

            if (parameters.StartsWith("{"))
            {
                return _jsonSerializer.Deserialize<SetInjectionTechniqueParameters>(_data.Parameters);
            }

            return new SetInjectionTechniqueParameters
            {
                Id = _data.Parameters,
                Name = _data.Parameters
            };
        }
    }
}

#endif
