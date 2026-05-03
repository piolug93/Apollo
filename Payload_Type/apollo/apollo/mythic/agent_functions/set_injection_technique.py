from mythic_container.MythicCommandBase import *
from mythic_container.MythicRPC import *


class SetInjectionTechniqueArguments(TaskArguments):

    def __init__(self, command_line, **kwargs):
        super().__init__(command_line, **kwargs)
        self.args = [
            CommandParameter(
                name="id",
                cli_name="ID",
                display_name="Technique ID",
                type=ParameterType.String,
                description="Technique to activate.",
                parameter_group_info=[ParameterGroupInfo(required=False)]
            ),
            CommandParameter(
                name="name",
                cli_name="Name",
                display_name="Technique Name",
                type=ParameterType.String,
                parameter_group_info=[ParameterGroupInfo(required=False)]
            ),
        ]

    async def parse_arguments(self):
        if len(self.command_line.strip()) == 0:
            return
        if self.command_line[0] == "{":
            self.load_args_from_json_string(self.command_line)
        else:
            parts = self.command_line.split(" ", maxsplit=1)
            self.add_arg("id", parts[0])
            if len(parts) > 1:
                self.add_arg("name", parts[1])


class SetInjectionTechniqueCommand(CommandBase):
    cmd = "set_injection_technique"
    needs_admin = False
    help_cmd = "set_injection_technique [technique_id]"
    description = "Set the injection technique used in post-ex jobs that require injection. Leave the technique empty to list available techniques grouped by AppDomain."
    version = 1
    author = "@piolug93"
    argument_class = SetInjectionTechniqueArguments
    attackmapping = ["T1055"]
    supported_ui_features = ["set_injection_technique"]
    browser_script = BrowserScript(script_name="get_injection_techniques", author="@piolug93", for_new_ui=True)

    async def create_go_tasking(self, taskData: PTTaskMessageAllData) -> PTTaskCreateTaskingMessageResponse:
        response = PTTaskCreateTaskingMessageResponse(
            TaskID=taskData.Task.ID,
            Success=True,
        )
        technique_id = taskData.args.get_arg("id")
        if technique_id == "":
            response.DisplayParams = "list techniques"
            taskData.args.add_arg("id", "")
            taskData.args.add_arg("name", "")
            return response

        response.DisplayParams = taskData.args.get_arg("name") or taskData.args.get_arg("id")
        return response

    async def process_response(self, task: PTTaskMessageAllData, response: any) -> PTTaskProcessResponseMessageResponse:
        resp = PTTaskProcessResponseMessageResponse(TaskID=task.Task.ID, Success=True)
        return resp
