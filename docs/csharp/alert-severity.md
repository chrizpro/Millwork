# AlertSeverity Enum

Semantic meaning and visual treatment of an `Alert`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum AlertSeverity
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [AlertSeverity](/csharp/alert-severity)

## Examples

```csharp
using Millwork.Controls;

var control = new Alert { Severity = AlertSeverity.Info };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Info` | 0 | Neutral informational message. |
| `Success` | 1 | Successful outcome. |
| `Warning` | 2 | Condition requiring attention. |
| `Error` | 3 | Error or destructive condition. |
| `Neutral` | 4 | A plain notice with no color of its own: gray, for something that is not news. |

## Used by

- [`Alert.Severity`](/csharp/alert)
- [`ToastItem.Severity`](/csharp/toast-item)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
