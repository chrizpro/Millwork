# DataViewLayout Enum

How a `DataView` arranges its items.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataViewLayout
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataViewLayout](/csharp/data-view-layout)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataView { Layout = DataViewLayout.List };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `List` | 0 | A native virtualized vertical list. |
| `Tiles` | 1 | A wrapping tile layout; this mode is not virtualized. |

## Used by

- [`DataView.Layout`](/csharp/data-view)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
