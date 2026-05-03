from mythic_container.MythicCommandBase import *
import json


class UnloadInjectionTechniqueDomainArguments(TaskArguments):

    def __init__(self, command_line, **kwargs):
        super().__init__(command_line, **kwargs)
        self.args = [
            CommandParameter(
                name="domain_id",
                cli_name="DomainId",
                display_name="Domain ID",
                type=ParameterType.String,
                parameter_group_info=[ParameterGroupInfo(required=True)]
            ),
            CommandParameter(
                name="domain_name",
                cli_name="DomainName",
                display_name="Domain",
                type=ParameterType.String,
                parameter_group_info=[ParameterGroupInfo(required=False)]
            ),
        ]

    async def parse_arguments(self):
        if len(self.command_line.strip()) == 0:
            raise Exception("unload_injection_technique_domain requires a domain id.")
        if self.command_line[0] == "{":
            self.load_args_from_json_string(self.command_line)
        else:
            self.add_arg("domain_id", self.command_line.strip())


class UnloadInjectionTechniqueDomainCommand(CommandBase):
    cmd = "unload_injection_technique_domain"
    needs_admin = False
    help_cmd = "unload_injection_technique_domain [domain_id]"
    description = "Unload an isolated AppDomain that contains dynamically loaded injection techniques. Built-in/default techniques cannot be unloaded."
    version = 1
    author = "@piolug93"
    argument_class = UnloadInjectionTechniqueDomainArguments
    attackmapping = []
    supported_ui_features = ["unload_injection_technique_domain"]

    async def create_go_tasking(self, taskData: PTTaskMessageAllData) -> PTTaskCreateTaskingMessageResponse:
        response = PTTaskCreateTaskingMessageResponse(
            TaskID=taskData.Task.ID,
            Success=True,
        )
        response.DisplayParams = taskData.args.get_arg("domain_name") or taskData.args.get_arg("domain_id")
        return response

    async def process_response(self, task: PTTaskMessageAllData, response: any) -> PTTaskProcessResponseMessageResponse:
        resp = PTTaskProcessResponseMessageResponse(TaskID=task.Task.ID, Success=True)
        return resp
