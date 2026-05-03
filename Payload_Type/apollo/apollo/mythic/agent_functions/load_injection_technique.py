from mythic_container.MythicCommandBase import *
from mythic_container.MythicRPC import *


class LoadInjectionTechniqueArguments(TaskArguments):

    def __init__(self, command_line, **kwargs):
        super().__init__(command_line, **kwargs)
        self.args = [
            CommandParameter(
                name="file",
                cli_name="File",
                display_name="File",
                type=ParameterType.File,
                description=
                    "New DLL package that contains injection techniques. Techniques must be in the " \
                    "Injection.Techniques namespace and derive from ApolloInterop.Classes.Core.InjectionTechnique.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=True,
                        group_name="NewFile",
                        ui_position=1
                    ),
                ],
            ),
            CommandParameter(
                name="existingFile",
                cli_name="fileName",
                display_name="File Name",
                type=ParameterType.ChooseOne,
                dynamic_query_function=self.get_files,
                description="Existing uploaded DLL package that contains injection techniques.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=True, 
                        group_name="ExistingFile", 
                        ui_position=1
                    )
                ],
            ),
            CommandParameter(
                name="isolated",
                cli_name="Isolated",
                display_name="Isolated AppDomain",
                type=ParameterType.Boolean,
                default_value=True,
                description="Load the technique package into an isolated AppDomain instead of the default AppDomain.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=False,
                        group_name="NewFile",
                        ui_position=2
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ExistingFile",
                        ui_position=2
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ResolvedFile",
                        ui_position=3
                    ),
                ],
            ),
            CommandParameter(
                name="discover_only",
                cli_name="DiscoverOnly",
                display_name="Discover Only",
                type=ParameterType.Boolean,
                default_value=True,
                description="List techniques from the package first and let the operator choose which ones to load.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=False,
                        group_name="NewFile",
                        ui_position=5
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ExistingFile",
                        ui_position=5
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ResolvedFile",
                        ui_position=6
                    ),
                ],
            ),
            CommandParameter(
                name="load_all",
                cli_name="LoadAll",
                display_name="Load All",
                type=ParameterType.Boolean,
                default_value=False,
                description="Load all techniques from the package immediately without discovery.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=False,
                        group_name="NewFile",
                        ui_position=3
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ExistingFile",
                        ui_position=3
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ResolvedFile",
                        ui_position=4
                    ),
                ],
            ),
            CommandParameter(
                name="per_technique_domain",
                cli_name="PerTechniqueDomain",
                display_name="Domain Per Technique",
                type=ParameterType.Boolean,
                default_value=False,
                description="Load each selected technique into a separate isolated AppDomain. By default, one package loads into one AppDomain and is reused by checksum.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=False,
                        group_name="NewFile",
                        ui_position=4
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ExistingFile",
                        ui_position=4
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ResolvedFile",
                        ui_position=5
                    ),
                ],
            ),
            CommandParameter(
                name="techniques",
                cli_name="Techniques",
                display_name="Techniques",
                type=ParameterType.Array,
                default_value=[],
                description="Specific technique names to load from the package.",
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=False,
                        group_name="NewFile",
                        ui_position=6
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ExistingFile",
                        ui_position=6
                    ),
                    ParameterGroupInfo(
                        required=False,
                        group_name="ResolvedFile",
                        ui_position=7
                    ),
                ],
            ),
            CommandParameter(
                name="file_name",
                cli_name="FileName",
                display_name="Resolved File Name",
                type=ParameterType.String,
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=True,
                        group_name="ResolvedFile",
                        ui_position=1
                    ),
                ],
            ),
            CommandParameter(
                name="file_id",
                cli_name="FileId",
                display_name="Resolved File ID",
                type=ParameterType.String,
                parameter_group_info=[
                    ParameterGroupInfo(
                        required=True,
                        group_name="ResolvedFile",
                        ui_position=2
                    ),
                ],
            ),
        ]

    async def get_files(
        self, inputMsg: PTRPCDynamicQueryFunctionMessage
    ) -> PTRPCDynamicQueryFunctionMessageResponse:
        fileResponse = PTRPCDynamicQueryFunctionMessageResponse(Success=False)
        file_resp = await SendMythicRPCFileSearch(
            MythicRPCFileSearchMessage(
                CallbackID=inputMsg.Callback,
                LimitByCallback=False,
                Filename="",
            )
        )
        if file_resp.Success:
            file_names = []
            for f in file_resp.Files:
                if f.Filename not in file_names and f.Filename.endswith(".dll"):
                    file_names.append(f.Filename)
            fileResponse.Success = True
            fileResponse.Choices = file_names
            return fileResponse
        else:
            fileResponse.Error = file_resp.Error
            return fileResponse

    async def parse_arguments(self):
        if len(self.command_line) == 0:
            raise Exception("Require an assembly to load.\n\tUsage: {}".format(LoadInjectionTechniqueCommand.help_cmd))
        if self.command_line[0] == "{":
            self.load_args_from_json_string(self.command_line)
        else:
            parts = self.command_line.split(" ", maxsplit=1)
            self.add_arg("existingFile", parts[0])
            if len(parts) > 1:
                self.add_arg("isolated", parts[1].strip().lower() not in ["false", "0", "no"])


class LoadInjectionTechniqueCommand(CommandBase):
    cmd = "load_injection_technique"
    needs_admin = False
    help_cmd = "load_injection_technique [dll]"
    description = "Discover or load custom injection techniques from a DLL package. Isolated loading is enabled by default, techniques from the same package share an AppDomain by checksum, and already loaded techniques are not overwritten."
    version = 1
    author = "@piolug93"
    argument_class = LoadInjectionTechniqueArguments
    attackmapping = ["T1055"]
    supported_ui_features = ["load_injection_technique"]
    browser_script = BrowserScript(script_name="load_injection_technique", author="@piolug93", for_new_ui=True)

    async def create_go_tasking(self, taskData: PTTaskMessageAllData) -> PTTaskCreateTaskingMessageResponse:
        response = PTTaskCreateTaskingMessageResponse(
            TaskID=taskData.Task.ID,
            Success=True,
        )


        isolated = self.get_bool_arg(taskData, "isolated", True)
        load_all = self.get_bool_arg(taskData, "load_all", False)
        per_technique_domain = self.get_bool_arg(taskData, "per_technique_domain", False)
        techniques = taskData.args.get_arg("techniques") or []
        discover_only = self.get_bool_arg(taskData, "discover_only", True)
        if load_all or len(techniques) > 0:
            discover_only = False
        parameter_group_name = taskData.Task.ParameterGroupName

        if taskData.args.get_arg("file_id") and taskData.args.get_arg("file_name"):
            original_file_name = taskData.args.get_arg("file_name")
            selected_file_id = taskData.args.get_arg("file_id")
        elif parameter_group_name == "NewFile":
            file_resp = await SendMythicRPCFileSearch(MythicRPCFileSearchMessage(
                TaskID=taskData.Task.ID,
                AgentFileID=taskData.args.get_arg("file")
            ))
            if not file_resp.Success or len(file_resp.Files) == 0:
                raise Exception("Failed to fetch uploaded file from Mythic.")

            original_file_name = file_resp.Files[0].Filename
            selected_file_id = file_resp.Files[0].AgentFileId
        else:
            file_resp = await SendMythicRPCFileSearch(MythicRPCFileSearchMessage(
                TaskID=taskData.Task.ID,
                Filename=taskData.args.get_arg("existingFile"),
                MaxResults=1,
            ))
            if not file_resp.Success or len(file_resp.Files) == 0:
                raise Exception("Failed to fetch uploaded file from Mythic.")

            original_file_name = file_resp.Files[0].Filename
            selected_file_id = file_resp.Files[0].AgentFileId

        taskData.args.add_arg("file_name", original_file_name, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        taskData.args.add_arg("file_id", selected_file_id, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        taskData.args.add_arg("isolated", isolated, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        taskData.args.add_arg("discover_only", discover_only, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        taskData.args.add_arg("load_all", load_all, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        taskData.args.add_arg("per_technique_domain", per_technique_domain, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        taskData.args.add_arg("techniques", techniques, parameter_group_info=[ParameterGroupInfo(
            group_name=parameter_group_name
        )])
        if taskData.args.get_arg("file"):
            taskData.args.remove_arg("file")
        if taskData.args.get_arg("existingFile"):
            taskData.args.remove_arg("existingFile")

        response.DisplayParams = "{} ({})".format(
            original_file_name,
            "load all" if load_all else ("discover" if discover_only else "load selected")
        )

        return response

    def get_bool_arg(self, taskData: PTTaskMessageAllData, name: str, default: bool) -> bool:
        value = taskData.args.get_arg(name)
        if value is None:
            return default
        if isinstance(value, bool):
            return value
        if isinstance(value, str):
            return value.lower() not in ["false", "0", "no"]
        return bool(value)

    async def process_response(self, task: PTTaskMessageAllData, response: any) -> PTTaskProcessResponseMessageResponse: # pyright: ignore[reportGeneralTypeIssues]
        resp = PTTaskProcessResponseMessageResponse(TaskID=task.Task.ID, Success=True)
        return resp
