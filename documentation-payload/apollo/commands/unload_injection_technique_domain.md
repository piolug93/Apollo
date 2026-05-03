+++
title = "unload_injection_technique_domain"
chapter = false
weight = 105
hidden = false
+++

## Summary
Unload an isolated AppDomain that contains dynamically loaded injection techniques.

## Usage
```
unload_injection_technique_domain [domain_id]
```

## Detailed Summary
The `unload_injection_technique_domain` command removes all techniques that were loaded into a specific isolated AppDomain and unloads that AppDomain from the agent.

The easiest way to use this command is from [`get_injection_techniques`](/agents/apollo/commands/get_injection_techniques/). Each isolated domain group has an `unload domain` button that passes the correct domain ID. If the current injection technique belongs to the unloaded domain, Apollo switches back to the built-in default technique.

Built-in techniques and techniques loaded into the default AppDomain are not unloadable.
