# HierarchyNodeEventArgs Class

Which node was chosen.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class HierarchyNodeEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [HierarchyNodeEventArgs](/csharp/hierarchy-node-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `HierarchyNodeEventArgs(HierarchyNode)` | Which node was chosen. |

::: details Declarations
```csharp
public HierarchyNodeEventArgs(HierarchyNode node);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Node` | [`HierarchyNode`](/csharp/hierarchy-node) | The node that was chosen. |

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
