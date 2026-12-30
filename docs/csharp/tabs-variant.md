# TabsVariant Enum

How the strip of a `Tabs` and its selected tab are drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum TabsVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [TabsVariant](/csharp/tabs-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Tabs { Variant = TabsVariant.Pills };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Line` | 0 | A rule along the strip, with a bar under the selected tab. The default. |
| `Pills` | 1 | No rule. The selected tab is a tinted pill. |
| `Enclosed` | 2 | The strip is a shallow track, and the selected tab is raised out of it. |

## Used by

- [`Tab.Variant`](/csharp/tab)
- [`Tabs.Variant`](/csharp/tabs)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
