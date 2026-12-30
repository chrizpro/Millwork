# HierarchyRow Class

A visible node and how deep it is, as a tree view lists it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class HierarchyRow
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [HierarchyRow](/csharp/hierarchy-row)

## Constructors

| Name | Description |
| --- | --- |
| `HierarchyRow(HierarchyNode, int)` | A visible node and how deep it is, as a tree view lists it. |

::: details Declarations
```csharp
public HierarchyRow(HierarchyNode node, int depth);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Depth` | `int` | How many levels down the node is, starting at 0. |
| `Node` | [`HierarchyNode`](/csharp/hierarchy-node) | The node this row shows. |

## Used by

- [`HierarchyModel.Rows`](/csharp/hierarchy-model)

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
