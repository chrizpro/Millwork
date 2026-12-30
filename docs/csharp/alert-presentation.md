# AlertPresentation Enum

How an `Alert` is presented.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum AlertPresentation
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [AlertPresentation](/csharp/alert-presentation)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Alert { Presentation = AlertPresentation.Inline };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Inline` | 0 | A message in the flow of the page, tinted by its severity. The default. |
| `Snackbar` | 1 | A short-lived bar floating at the bottom of the screen, like the snackbars of a phone app. |

## Used by

- [`Alert.Presentation`](/csharp/alert)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
