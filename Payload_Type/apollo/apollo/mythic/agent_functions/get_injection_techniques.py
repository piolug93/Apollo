from mythic_container.MythicCommandBase import *
import json


class GetInjectionTechniquesArguments(TaskArguments):

    def __init__(self, command_line, **kwargs):
        super().__init__(command_line, **kwargs)
        self.args = []

    async def parse_arguments(self):
        pass

class GetInjectionTechniquesCommand(CommandBase):
    cmd = "get_injection_techniques"
    needs_admin = False
    help_cmd = "get_injection_techniques"
    description = "List available injection techniques grouped by AppDomain, including the current technique and unload actions for isolated domains."
    version = 1
    author = "@piolug93"
    argument_class = GetInjectionTechniquesArguments
    attackmapping = []
    browser_script = BrowserScript(script_name="get_injection_techniques", author="@piolug93", for_new_ui=True)

    async def create_go_tasking(self, taskData: PTTaskMessageAllData) -> PTTaskCreateTaskingMessageResponse:
        response = PTTaskCreateTaskingMessageResponse(
            TaskID=taskData.Task.ID,
            Success=True,
        )
        return response

    async def process_response(self, task: PTTaskMessageAllData, response: any) -> PTTaskProcessResponseMessageResponse:
        resp = PTTaskProcessResponseMessageResponse(TaskID=task.Task.ID, Success=True)
        return resp
