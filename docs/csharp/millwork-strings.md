# MillworkStrings Record

Localized default action labels. Set MillworkPreferences.Strings on the application root.

**Namespace:** `Millwork`  
**Assembly:** `Millwork.dll`

```csharp
public sealed record MillworkStrings
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [MillworkStrings](/csharp/millwork-strings)

## Constructors

| Name | Description |
| --- | --- |
| `MillworkStrings(string, string, string, string, string, string, string, string, string, string, string)` | Localized default action labels. Set MillworkPreferences.Strings on the application root. |

::: details Declarations
```csharp
public MillworkStrings(string Apply = "Apply", string Cancel = "Cancel", string Retry = "Retry", string Loading = "Loading…", string NoResults = "No results", string Remove = "Remove", string ExpandPath = "Show full path", string Optional = "Optional", string Skipped = "Skipped", string Completed = "Completed", string TypeExample = "Type it, such as {0}");
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Apply` | `string` | The button that accepts a draft. |
| `Cancel` | `string` | The button that abandons a draft. |
| `Completed` | `string` | What a screen reader says about a finished step. |
| `ExpandPath` | `string` | What a screen reader calls the button that shows the collapsed part of a breadcrumb. |
| `Loading` | `string` | Shown while something is loading. |
| `NoResults` | `string` | Shown when a search finds nothing. |
| `Optional` | `string` | The note under a step that can be left out. |
| `Remove` | `string` | What a screen reader calls the button that removes a chosen value. |
| `Retry` | `string` | The button that tries a failed load again. |
| `Skipped` | `string` | The note under a step that was skipped. |
| `TypeExample` | `string` | The hint in a date or time field that can be typed in. {0} is replaced by an example in the right format. |

## See also

- [Millwork namespace](/csharp/namespaces/millwork)
