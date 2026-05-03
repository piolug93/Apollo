+++
title = "get_injection_techniques"
chapter = false
weight = 103
hidden = false
+++

## Summary
Retrieve a list of available injection techniques the agent can use, grouped by source AppDomain.

## Usage
```
get_injection_techniques
```

## Detailed Summary
The `get_injection_techniques` command displays the process injection techniques the agent can use for post-exploitation jobs. The browser script groups techniques by their source AppDomain, highlights the current technique, and provides `set` buttons for switching techniques.

Techniques loaded into isolated AppDomains also show an `unload domain` action. Built-in techniques and techniques loaded into the default AppDomain cannot be unloaded without restarting the agent.

Each technique has a stable ID in the format `domain_id:technique_name`. Use the `set` button or pass that ID to [`set_injection_technique`](/agents/apollo/commands/set_injection_technique/).

### Available techniques

Apollo includes built-in techniques and can load additional custom techniques with [`load_injection_technique`](/agents/apollo/commands/load_injection_technique/).

#### CreateRemoteThread
"Classic" process injection technique that uses the `VirtualAllocEx`, `WriteProcessMemory` and `CreateRemoteThread` Windows APIs to execute shellcode in a specified process.

#### Early-Bird QueueUserAPC
Works for all jobs spawning sacrificial processes, but mileage may vary for injection-type commands. Calls `VirtualAllocEx`, `WriteProcessMemory`, `QueueUserAPC` and `ResumeThread` calls.

#### NtCreateThreadEx
Leverages syscalls from the NTDLL library to directly invoke shellcode associated with `NtOpenProcess`, `NtClose`, `NtDuplicateObject`, `NtAllocateVirtualMemory`, `NtProtectVirtualMemory`, `NtWriteVirtualMemory`, and `NtCreateThreadEx`


![get_injection_techniques](../images/get_injection_techniques.png)
