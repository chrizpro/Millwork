# Tree Class

A hierarchy to browse and pick from: folders, an org chart, categories.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Tree : TreeView
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView) → [Tree](/csharp/tree)

<!-- inherits Avalonia.Controls.TreeView -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var tree = new Tree
{
    Items =
    {
        new TreeNode
        {
            Header = "src",
            Items = { new TreeNode { Header = "Program.cs" } },
        },
    },
};
```

## Remarks

Selection, arrow keys and TreeDataTemplate come from Avalonia's TreeView.

## Constructors

| Name | Description |
| --- | --- |
| `Tree()` | Creates a `Tree`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CollapseAll()` | `void` | Closes every node. |
| `ExpandAll()` | `void` | Opens every node, loading children as they appear. |

## See also

- [Tree component](/components/tree)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
