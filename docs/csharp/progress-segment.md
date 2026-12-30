# ProgressSegment Record

One segment of a segmented `Progress`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed record ProgressSegment
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ProgressSegment](/csharp/progress-segment)

## Constructors

| Name | Description |
| --- | --- |
| `ProgressSegment(bool)` | One segment of a segmented `Progress`. |

::: details Declarations
```csharp
public ProgressSegment(bool IsFilled);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsFilled` | `bool` | Whether the segment counts as done. |

## Used by

- [`Progress.Segments`](/csharp/progress)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
