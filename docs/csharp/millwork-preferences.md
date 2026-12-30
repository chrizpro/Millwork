# MillworkPreferences Class

Inherited application preferences shared by control subtrees.

**Namespace:** `Millwork`  
**Assembly:** `Millwork.dll`

```csharp
public static class MillworkPreferences
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [MillworkPreferences](/csharp/millwork-preferences)

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ReduceMotionProperty` | `AttachedProperty<bool>` | Identifies the `ReduceMotion` property. |
| `StringsProperty` | `AttachedProperty<MillworkStrings>` | Identifies the `Strings` property. |

## Attached properties

| Name | Type | Description |
| --- | --- | --- |
| `ReduceMotion` | `bool` | Defines a subtree's reduced motion preference. Applications can forward their platform setting here. |
| `Strings` | [`MillworkStrings`](/csharp/millwork-strings) | Defines localized default action labels for a subtree. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `GetReduceMotion(StyledElement)` <span class="millwork-access">static</span> | `bool` | Gets the reduced motion preference. |
| `GetStrings(StyledElement)` <span class="millwork-access">static</span> | [`MillworkStrings`](/csharp/millwork-strings) | Gets the localized default labels. |
| `SetReduceMotion(StyledElement, bool)` <span class="millwork-access">static</span> | `void` | Overrides the reduced motion preference for a subtree. |
| `SetStrings(StyledElement, MillworkStrings)` <span class="millwork-access">static</span> | `void` | Sets localized default labels for a subtree. |

::: details Declarations
```csharp
public static bool GetReduceMotion(StyledElement element);
public static MillworkStrings GetStrings(StyledElement element);
public static void SetReduceMotion(StyledElement element, bool value);
public static void SetStrings(StyledElement element, MillworkStrings value);
```
:::

## See also

- [Millwork namespace](/csharp/namespaces/millwork)
