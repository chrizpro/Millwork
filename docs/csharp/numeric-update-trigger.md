# NumericUpdateTrigger Enum

When editable text updates the numeric value.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum NumericUpdateTrigger
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [NumericUpdateTrigger](/csharp/numeric-update-trigger)

## Examples

```csharp
using Millwork.Controls;

var control = new NumericField { UpdateTrigger = NumericUpdateTrigger.PropertyChanged };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `PropertyChanged` | 0 | Update as each valid edit is made. |
| `LostFocus` | 1 | Commit when focus leaves the field. |
| `Explicit` | 2 | Commit only through Enter, Submit, or CommitText. |

## Used by

- [`NumericField.UpdateTrigger`](/csharp/numeric-field)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
