+++
title = "set_injection_technique"
chapter = false
weight = 103
hidden = false
+++

## Summary
Change the process injection technique the agent will use for post-exploitation jobs, or list available techniques when no value is provided.

## Usage (Positional)
```
set_injection_technique [technique_id]
```
Example
```
set_injection_technique builtin:CreateRemoteThread.CreateRemoteThread
```

Running `set_injection_technique` without arguments returns the same grouped technique view as [`get_injection_techniques`](/agents/apollo/commands/get_injection_techniques/). This makes the command usable as an interactive picker in Mythic.

Technique IDs are shown in the `id` column of the grouped view. The command can also resolve a name-only value when exactly one loaded technique matches that name, but IDs are preferred because custom packages can contain duplicate technique names across different AppDomains.

## MITRE ATT&CK Mapping

- T1055
