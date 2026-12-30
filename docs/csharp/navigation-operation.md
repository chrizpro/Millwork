# NavigationOperation Enum

The mutation requested of a `NavigationStack`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum NavigationOperation
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [NavigationOperation](/csharp/navigation-operation)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Push` | 0 | A page was added. |
| `Pop` | 1 | The top page was removed. |
| `PopToRoot` | 2 | Every page above the root was removed. |
| `Replace` | 3 | The top page was replaced. |
| `Reset` | 4 | The root property reset the stack. |

## Used by

- [`NavigationStackEventArgs.Operation`](/csharp/navigation-stack-event-args)

## See also

- [NavigationStack component](/components/navigation-stack)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
