# TreeNode Class

One node of a Tree.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TreeNode : TreeViewItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [HeaderedItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_HeaderedItemsControl) → [TreeViewItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeViewItem) → [TreeNode](/csharp/tree-node)

<!-- inherits Avalonia.Controls.TreeViewItem -->

## Constructors

| Name | Description |
| --- | --- |
| `TreeNode()` | Creates a `TreeNode`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanReceiveNodeProperty` | `StyledProperty<Func<TreeNode, int, bool>?>` | Identifies the `CanReceiveNode` property. |
| `CanRenameProperty` | `StyledProperty<bool>` | Identifies the `CanRename` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IndentPerLevel` | `double` | How far each level is indented. |
| `IndentProperty` | `DirectProperty<TreeNode, Thickness>` | Identifies the `Indent` property. |
| `IsCheckedProperty` | `StyledProperty<bool?>` | Identifies the `IsChecked` property. |
| `IsLoadingProperty` | `DirectProperty<TreeNode, bool>` | Identifies the `IsLoading` property. |
| `IsRenamingProperty` | `DirectProperty<TreeNode, bool>` | Identifies the `IsRenaming` property. |
| `KeyProperty` | `StyledProperty<object?>` | Identifies the `Key` property. |
| `LoadChildrenAsyncProperty` | `StyledProperty<Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>?>` | Identifies the `LoadChildrenAsync` property. |
| `LoadErrorProperty` | `DirectProperty<TreeNode, string?>` | Identifies the `LoadError` property. |
| `PropagateChecksProperty` | `StyledProperty<bool>` | Identifies the `PropagateChecks` property. |
| `RenameValidatorProperty` | `StyledProperty<Func<string, string?>?>` | Identifies the `RenameValidator` property. |
| `SaveLabelAsyncProperty` | `StyledProperty<Func<string, CancellationToken, Task<string?>>?>` | Identifies the `SaveLabelAsync` property. |
| `ShowCheckBoxProperty` | `StyledProperty<bool>` | Identifies the `ShowCheckBox` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanReceiveNode` | `Func<TreeNode, int, bool>?` | Decides whether a dragged or moved node can be placed in this one, at the given position. |
| `CanRename` | `bool` | Lets the label be edited, with F2 or `BeginRename()`. |
| `Icon` | `object?` | A glyph before the header. |
| `Indent` | `Thickness` | The indent for this node's depth in the tree. Read-only. |
| `IsChecked` | `bool?` | Whether the checkbox is checked. Null means that only some of the nodes below it are. |
| `IsLoading` | `bool` | Whether the children are being loaded. Read-only. |
| `IsRenaming` | `bool` | Whether the label is being edited. Read-only. |
| `Key` | `object?` | What identifies the node to your code, such as a record's id. |
| `LoadChildrenAsync` | `Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>?` | Loads children on expansion; a placeholder preserves the native expand affordance. |
| `LoadError` | `string?` | Why loading the children failed, or null. Read-only. |
| `PropagateChecks` | `bool` | Makes checking a node check the nodes below it, and keeps the nodes above it in step. The default is `true`. |
| `RenameValidator` | `Func<string, string?>?` | Checks a new label. Return an error message to refuse it, or null to accept it. |
| `SaveLabelAsync` | `Func<string, CancellationToken, Task<string?>>?` | Saves a new label. Return an error message to keep the editor open, or null when it was saved. |
| `ShowCheckBox` | `bool` | Shows a checkbox before the label. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `BeginRename()` | `bool` | Turns the label into a text field. Returns false when the node cannot be renamed. |
| `CancelRename()` | `void` | Puts the old label back. |
| `CommitRename(CancellationToken)` | `Task<bool>` | Keeps the new label. Returns false when it is refused. |
| `LoadChildren(bool)` | `Task` | Loads the children, again if asked to. It happens by itself when the node is first expanded. |
| `MoveTo(TreeNode, int)` | `bool` | Moves the node under another one. Returns false when that would put it inside itself. |

::: details Declarations
```csharp
public bool BeginRename();
public void CancelRename();
public Task<bool> CommitRename(CancellationToken cancellationToken = default);
public Task LoadChildren(bool reload = false);
public bool MoveTo(TreeNode newParent, int index);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CheckChanged` | `EventArgs` | Raised when the checkbox changes. |
| `ChildrenLoaded` | `EventArgs` | Raised after the children have been loaded. |
| `LabelChanged` | `EventArgs` | Raised after the node is renamed. |

## See also

- [Tree component](/components/tree)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
