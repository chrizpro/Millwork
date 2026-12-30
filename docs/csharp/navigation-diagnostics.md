# NavigationDiagnostics Class

Publishes navigation outcomes for diagnostic tools when a listener is attached.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public static class NavigationDiagnostics
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [NavigationDiagnostics](/csharp/navigation-diagnostics)

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Report(string, string, string, string?, string?, Control?, int?)` <span class="kit-access">static</span> | `void` | Reports the requested and resulting destination and an application-defined outcome. |

::: details Declarations
```csharp
public static void Report(string source, string operation, string outcome, string? requested, string? destination, Control? origin = null, int? depth = null);
```
:::

## See also

- [NavigationStack component](/components/navigation-stack)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
