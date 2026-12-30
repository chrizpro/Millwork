# KitPreferences Class

Inherited application preferences shared by control subtrees.

**Namespace:** `AvaloniaControls.Kit`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public static class KitPreferences
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [KitPreferences](/csharp/kit-preferences)

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ReduceMotionProperty` | `AttachedProperty<bool>` | Identifies the `ReduceMotion` property. |
| `StringsProperty` | `AttachedProperty<KitStrings>` | Identifies the `Strings` property. |

## Attached properties

| Name | Type | Description |
| --- | --- | --- |
| `ReduceMotion` | `bool` | Defines a subtree's reduced motion preference. Applications can forward their platform setting here. |
| `Strings` | [`KitStrings`](/csharp/kit-strings) | Defines localized default action labels for a subtree. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `GetReduceMotion(StyledElement)` <span class="kit-access">static</span> | `bool` | Gets the reduced motion preference. |
| `GetStrings(StyledElement)` <span class="kit-access">static</span> | [`KitStrings`](/csharp/kit-strings) | Gets the localized default labels. |
| `SetReduceMotion(StyledElement, bool)` <span class="kit-access">static</span> | `void` | Overrides the reduced motion preference for a subtree. |
| `SetStrings(StyledElement, KitStrings)` <span class="kit-access">static</span> | `void` | Sets localized default labels for a subtree. |

::: details Declarations
```csharp
public static bool GetReduceMotion(StyledElement element);
public static KitStrings GetStrings(StyledElement element);
public static void SetReduceMotion(StyledElement element, bool value);
public static void SetStrings(StyledElement element, KitStrings value);
```
:::

## See also

- [AvaloniaControls.Kit namespace](/csharp/namespaces/kit)
