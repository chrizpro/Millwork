# SparklineKind Enum

How a compact trend is drawn.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum SparklineKind
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SparklineKind](/csharp/sparkline-kind)

## Examples

```csharp
using Millwork.Controls;

var control = new Sparkline { Kind = SparklineKind.Line };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Line` | 0 | A connected trend line. |
| `Area` | 1 | A trend line with the area beneath it filled. |
| `Bar` | 2 | One narrow column for each value. |

## Used by

- [`Sparkline.Kind`](/csharp/sparkline)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
