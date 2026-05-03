+++
title = "load_injection_technique"
chapter = false
weight = 104
hidden = false
+++

## Summary
Discover or load custom injection techniques from a DLL package.

## Usage
```
load_injection_technique [dll]
```

## Detailed Summary
The `load_injection_technique` command loads custom process injection techniques for post-exploitation jobs. Technique classes must live in the `Injection.Techniques` namespace and derive from `ApolloInterop.Classes.Core.InjectionTechnique`.

By default, the command performs discovery first. Discovery lists the techniques found in the DLL and lets the operator load individual techniques or load all of them from the browser script. Already loaded techniques from the same package are disabled in the discovery view and are not overwritten.

The agent tracks a checksum for each uploaded DLL package. When a package has already been loaded into an isolated package AppDomain, loading additional techniques from the same DLL reuses that AppDomain. This keeps techniques from one package grouped together in [`get_injection_techniques`](/agents/apollo/commands/get_injection_techniques/).

## Custom Technique Contract

Discovery only registers types that match the following contract:

- The class is `public`, visible, concrete, and non-abstract.
- The namespace is `Injection.Techniques` or starts with `Injection.Techniques.`.
- The class derives from `InjectionTechnique`. This base class already implements `IInjectionTechnique`.
- The class exposes the constructor signatures used by Apollo when creating an injection instance:

```csharp
public MyTechnique(IAgent agent, byte[] code, int pid) : base(agent, code, pid)
{
}

public MyTechnique(IAgent agent, byte[] code, IntPtr hProcess) : base(agent, code, hProcess)
{
}

public override bool Inject(string arguments = "")
{
    return true;
}
```

Apollo creates a new technique instance for each injection request. The constructor receives:

- `IAgent agent`: the current agent or, for isolated techniques, a limited AppDomain bridge.
- `byte[] code`: the payload bytes that should be injected.
- `int pid`: the target process ID. The base constructor opens the process and stores the handle in `_hProcess`.
- `IntPtr hProcess`: an existing target process handle. The base constructor duplicates it and stores the duplicate in `_hProcess`.

The `InjectionTechnique` base class also exposes protected fields commonly used by implementations:

- `_agent`: access to the agent API resolver.
- `_code`: the payload bytes.
- `_processId`: the target PID when the PID constructor was used.
- `_hProcess`: the opened or duplicated process handle.
- `_pOpenProcess`, `_pDuplicateHandle`, `_pCloseHandle`: critical Win32 delegates resolved by the base constructor.

The `Inject(string arguments = "")` method performs the actual injection and returns `true` on success. The `arguments` value is an optional caller-supplied string. Current Apollo injection callers usually pass an empty string, but this is the safest built-in extension point for future per-injection options.

## Isolated AppDomain Notes

When a technique is loaded into an isolated AppDomain, Apollo does not pass the full agent object into that domain. It passes a `MarshalByRefObject` bridge and exposes it through a local `IAgent` adapter.

Inside an isolated technique, `_agent.GetApi()` is available for WinAPI resolution:

```csharp
_pVirtualAllocEx = _agent.GetApi().GetLibraryFunction<VirtualAllocEx>(
    Library.KERNEL32,
    "VirtualAllocEx");
```

The isolated API adapter resolves addresses through the main agent resolver, then creates delegates inside the isolated AppDomain. This is intentional: delegates, dynamic methods, and unmanaged function pointers should not be serialized across AppDomain boundaries.

Only primitive agent operations and the API resolver are bridged. Manager-style members such as `GetTaskManager()`, `GetFileManager()`, `GetProcessManager()`, `GetInjectionManager()`, and similar agent services are not available inside isolated techniques and will throw `NotSupportedException`.

## Passing Additional Data

Prefer passing additional per-injection options through the existing `arguments` string and parsing it inside `Inject`. JSON or another compact string format works well because `string` crosses AppDomain boundaries safely and the same path works for isolated and non-isolated techniques.

If a technique needs structured data at construction time, update both the default and isolated activation paths together. Adding a new constructor to the technique class alone is not enough, because Apollo currently creates techniques with only these signatures:

```csharp
new object[] { agent, code, pid }
new object[] { agent, code, hProcess }
```

For constructor-time data, extend the relevant methods in `IInjectionManager`, `TechniqueRegistration`, `IsolatedTechniqueLoader`, and the local/remote wrappers so both AppDomain modes pass the same values. Use primitives, strings, byte arrays, or DTOs marked `[Serializable]`. If the data represents behavior or an agent service, expose a narrow method on the `RemoteAgentBridge` and mirror it in the local adapter instead of passing the full manager object.

Avoid passing delegates, dynamic methods, unmanaged function pointers, or non-serializable agent objects into isolated techniques. Resolve native functions inside the isolated domain through `_agent.GetApi()` and keep cross-domain payloads explicit and serializable.

## Options

- `Isolated AppDomain`: enabled by default. Loads techniques into an unloadable AppDomain instead of the default AppDomain.
- `Discover Only`: enabled by default. Lists techniques before loading them.
- `Load All`: loads every technique from the package immediately and skips discovery.
- `Domain Per Technique`: creates a separate isolated AppDomain for each selected technique. By default, one DLL package loads into one AppDomain.
- `Techniques`: specific technique names to load from the package.

{{% notice info %}}
Techniques loaded into the default AppDomain cannot be unloaded. Use isolated loading when you want to unload a package later with [`unload_injection_technique_domain`](/agents/apollo/commands/unload_injection_technique_domain/).
{{% /notice %}}

## MITRE ATT&CK Mapping

- T1055
