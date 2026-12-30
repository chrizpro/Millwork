# AvaloniaControls.Kit.Primitives Namespace

Contains building blocks that other controls are made from, such as the skeleton placeholder and the ripple.

## Classes

| Name | Description |
| --- | --- |
| [KitSymbols](/csharp/kit-symbols) | The font behind the arrows and marks in the Kit's own templates: ‹ › « » ⌃ ⌄ ↑ ↓ ↔ ↕ ✓ ● … and play and pause. |
| [RipplePresenter](/csharp/ripple-presenter) | A clipped activation ripple used by the default button template. |
| [ScrollGutter](/csharp/scroll-gutter) | Lets a scroll viewer reach into the padding on its right, so the scroll bar runs there instead of over the content. Put the same amount of margin on the right of the content. |
| [SelectionSheet](/csharp/selection-sheet) | A `Sheet` holding a single-select list, used by `Dropdown` in place of its popup when the window is too narrow for one. |
| [Skeleton](/csharp/skeleton) | A shimmering placeholder block, used to sketch the shape of content that has not loaded yet. `Card` composes several of these to mirror its own slot layout while `IsLoading` is set. |

## Enums

| Name | Description |
| --- | --- |
| [SkeletonAnimation](/csharp/skeleton-animation) | The visual motion of a loading placeholder. |
| [SkeletonVariant](/csharp/skeleton-variant) | Shape of a skeleton placeholder. |
