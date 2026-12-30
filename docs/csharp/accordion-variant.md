# AccordionVariant Enum

How the panels of an `Accordion` are drawn.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum AccordionVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [AccordionVariant](/csharp/accordion-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Accordion { Variant = AccordionVariant.Plain };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Outlined` | 0 | Each panel is a bordered card. The default. |
| `Plain` | 1 | No card: a thin rule under each panel, so the accordion sits quietly in the page. |
| `Filled` | 2 | Each panel is a tinted card with no border. |

## Used by

- [`Accordion.Variant`](/csharp/accordion)
- [`AccordionItem.Variant`](/csharp/accordion-item)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
