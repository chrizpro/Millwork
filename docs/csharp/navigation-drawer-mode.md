# NavigationDrawerMode Enum

How a `NavigationDrawer` shares the window with the page.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum NavigationDrawerMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [NavigationDrawerMode](/csharp/navigation-drawer-mode)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Overlay` | 0 | Over the page, with the rest dimmed. |
| `Persistent` | 1 | Beside the page, which moves over while the drawer is open. |
| `Permanent` | 2 | Beside the page, always open. |
| `Rail` | 3 | Beside the page, shrinking to a narrow strip when it is closed. |

## Used by

- [`NavigationDrawer.Mode`](/csharp/navigation-drawer)

## See also

- [NavigationDrawer component](/components/navigation-drawer)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
