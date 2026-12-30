# EmptyState Class

What a screen shows in place of content it does not have: an icon, a title, a line of explanation and a way forward.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class EmptyState : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [EmptyState](/csharp/empty-state)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var empty = new EmptyState
{
    Title = "No results",
    Description = "Try a different search term.",
};
```

## Constructors

| Name | Description |
| --- | --- |
| `EmptyState()` | Creates an `EmptyState`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ContentSpacingProperty` | `StyledProperty<double>` | Identifies the `ContentSpacing` property. |
| `DescriptionProperty` | `StyledProperty<string?>` | Identifies the `Description` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconSizeProperty` | `StyledProperty<double>` | Identifies the `IconSize` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ContentSpacing` | `double` | Gap between the empty-state content sections. The default is `8`. |
| `Description` | `string?` | Why, and what to do about it. |
| `Icon` | `object?` | A glyph or image above the title. |
| `IconSize` | `double` | Size of the illustration surface. The default is `64`. |
| `IconTemplate` | `IDataTemplate?` | Template for the illustration or icon. |
| `Title` | `string?` | What is missing, in a few words. |

## See also

- [EmptyState component](/components/empty-state)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
