# ProgressShape Enum

The corners of the bar of a linear `Progress`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum ProgressShape
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ProgressShape](/csharp/progress-shape)

## Examples

```csharp
using Millwork.Controls;

var control = new Progress { Value = 65, Shape = ProgressShape.Square };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Full` | 0 | Fully rounded ends. The default. |
| `Rounded` | 1 | Gently rounded corners. |
| `Square` | 2 | Square corners. |

## Used by

- [`Progress.Shape`](/csharp/progress)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
