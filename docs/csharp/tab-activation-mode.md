# TabActivationMode Enum

When keyboard focus activates a tab.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum TabActivationMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [TabActivationMode](/csharp/tab-activation-mode)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Tabs { ActivationMode = TabActivationMode.Automatic };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Automatic` | 0 | Moving keyboard focus also selects the tab. |
| `Manual` | 1 | Focus moves independently; Enter or Space selects. |

## Used by

- [`Tabs.ActivationMode`](/csharp/tabs)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
