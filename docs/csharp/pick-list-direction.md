# PickListDirection Enum

Which way items moved in a `PickList`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum PickListDirection
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [PickListDirection](/csharp/pick-list-direction)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `ToTarget` | 0 | From the available list to the chosen one. |
| `ToSource` | 1 | From the chosen list back to the available one. |
| `Reorder` | 2 | Within the chosen list, to change its order. |

## Used by

- [`PickListMovedEventArgs.Direction`](/csharp/pick-list-moved-event-args)

## See also

- [PickList component](/components/pick-list)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
