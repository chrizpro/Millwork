# AccordionItem Class

A disclosure panel with an independent header and body: one item of an Accordion, or a standalone panel.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class AccordionItem : HeaderedContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [HeaderedContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_HeaderedContentControl) → [AccordionItem](/csharp/accordion-item)

<!-- inherits Avalonia.Controls.Primitives.HeaderedContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `AccordionItem()` | Creates a `AccordionItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CollapseIconProperty` | `StyledProperty<object?>` | Identifies the `CollapseIcon` property. |
| `ContentPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `ContentPadding` property. |
| `ExpandIconProperty` | `StyledProperty<object?>` | Identifies the `ExpandIcon` property. |
| `HeaderPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `HeaderPadding` property. |
| `IndicatorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IndicatorTemplate` property. |
| `IsExpandedProperty` | `StyledProperty<bool>` | Identifies the `IsExpanded` property. |
| `IsHeaderEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsHeaderEnabled` property. |
| `ShowDividerProperty` | `StyledProperty<bool>` | Identifies the `ShowDivider` property. |
| `ShowExpandIconProperty` | `StyledProperty<bool>` | Identifies the `ShowExpandIcon` property. |
| `SubtitleProperty` | `StyledProperty<string?>` | Identifies the `Subtitle` property. |
| `VariantProperty` | `StyledProperty<AccordionVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollapseIcon` | `object?` | Indicator content when expanded. |
| `ContentPadding` | `Thickness` | Padding around the disclosed content. The default is `16,4,16,16`. |
| `ExpandIcon` | `object?` | Indicator content when collapsed. |
| `HeaderPadding` | `Thickness` | Padding around the header. The default is `16,12,16,12`. |
| `IndicatorTemplate` | `IDataTemplate?` | Template for the expansion indicator. |
| `IsExpanded` | `bool` | Whether the body is visible. Binds two-way. |
| `IsHeaderEnabled` | `bool` | Allows header activation. The body and programmatic methods remain available. The default is `true`. |
| `ShowDivider` | `bool` | Shows the rule between the header and body. The default is `true`. |
| `ShowExpandIcon` | `bool` | Shows the expansion indicator. The default is `true`. |
| `Subtitle` | `string?` | Optional supporting text beside the header. |
| `Variant` | [`AccordionVariant`](/csharp/accordion-variant) | The look of the panel. Inherited from the accordion, unless set here. The default is `Outlined`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Collapse()` | `void` | Closes the body while preserving an existing binding. |
| `Expand()` | `void` | Opens the body while preserving an existing binding. |
| `OnCollapsed()` <span class="kit-access">protected</span> | `void` | Raises `Collapsed`. Override for a reusable panel family. |
| `OnCollapsing(CancelEventArgs)` <span class="kit-access">protected</span> | `void` | Raises the cancelable closing event. |
| `OnExpanded()` <span class="kit-access">protected</span> | `void` | Raises `Expanded`. Override for a reusable panel family. |
| `OnExpanding(CancelEventArgs)` <span class="kit-access">protected</span> | `void` | Raises the cancelable opening event. |
| `Toggle()` | `void` | Changes the disclosure state. |

::: details Declarations
```csharp
public void Collapse();
public void Expand();
protected virtual void OnCollapsed();
protected virtual void OnCollapsing(CancelEventArgs e);
protected virtual void OnExpanded();
protected virtual void OnExpanding(CancelEventArgs e);
public void Toggle();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Collapsed` | `EventArgs` | Raised after the body closes. |
| `Collapsing` | `CancelEventArgs` | Raised before closing. Set Cancel to keep the panel open. |
| `Expanded` | `EventArgs` | Raised after the body opens. |
| `Expanding` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the panel closed. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnCollapsed()` | Raises `Collapsed`. Override for a reusable panel family. |
| `void OnCollapsing(CancelEventArgs e)` | Raises the cancelable closing event. |
| `void OnExpanded()` | Raises `Expanded`. Override for a reusable panel family. |
| `void OnExpanding(CancelEventArgs e)` | Raises the cancelable opening event. |

## See also

- [AccordionItem component](/components/accordion)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
