+++
title = "Process Injection"
chapter = false
weight = 102
+++

## Process Injection in Apollo

Apollo has abstracted process injection into its own project and has the following techniques implemented:
- CreateRemoteThread
- QueueUserAPC (early bird)
- NtCreateThreadEx (via Syscalls)

As an operator, sometimes one injection technique is more desirable than another. To facilitate this, the [`get_injection_techniques`](/agents/apollo/commands/get_injection_techniques) command lists currently loaded techniques grouped by their source AppDomain, and [`set_injection_technique`](/agents/apollo/commands/set_injection_technique) updates the technique used by post-exploitation jobs.

Custom technique DLLs can be discovered or loaded with [`load_injection_technique`](/agents/apollo/commands/load_injection_technique). Isolated loading is enabled by default, so techniques from a package can be unloaded later with [`unload_injection_technique_domain`](/agents/apollo/commands/unload_injection_technique_domain). Apollo tracks package checksums so later loads from the same DLL can reuse the existing package AppDomain and avoid overwriting already loaded techniques.

Custom techniques should be public classes under the `Injection.Techniques` namespace and derive from `InjectionTechnique`. The detailed implementation contract, constructor data, isolated AppDomain limitations, and guidance for passing extra data are documented on the [`load_injection_technique`](/agents/apollo/commands/load_injection_technique) command page.

## Commands Leveraging Injection

All of Apollo's [fork and run commands](/agents/apollo/opsec/forkandrun/) use injection to inject into a sacrificial process; however, there are additional commands that inject into other processes. Those commands are:

- [`assembly_inject`](/agents/apollo/commands/assembly_inject/)
- [`inject`](/agents/apollo/commands/inject/)
- [`keylog_inject`](/agents/apollo/commands/keylog/)
- [`psinject`](/agents/apollo/commands/psinject/)
- [`shinject`](/agents/apollo/commands/shinject/)
- [`screenshot_inject`](/agents/apollo/commands/screenshot_inject)

{{% notice info %}}
Some injection techniques are incompatible with the aforementioned commands. For example: If QueueUserAPC is in use, the above commands will fail as it leverages the early bird version of QueueUserAPC, not the APC bombing technique. 
{{% /notice %}}
