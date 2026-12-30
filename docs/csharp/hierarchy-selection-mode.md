# HierarchySelectionMode Enum

What choosing a node of a `HierarchyModel` selects.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum HierarchySelectionMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [HierarchySelectionMode](/csharp/hierarchy-selection-mode)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Single` | 0 | One independently selected node. |
| `Independent` | 1 | Several independently selected nodes. |
| `Leaf` | 2 | Only loaded leaves are selectable. |
| `Subtree` | 3 | Selected roots include descendants, except explicitly excluded subtrees. |

## Used by

- [`HierarchyModel.SelectionMode`](/csharp/hierarchy-model)
- [`TreeSelect.SelectionMode`](/csharp/tree-select)

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
