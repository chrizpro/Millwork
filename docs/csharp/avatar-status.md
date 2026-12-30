# AvatarStatus Enum

Optional presence indicator on an `Avatar`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum AvatarStatus
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [AvatarStatus](/csharp/avatar-status)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Avatar { Status = AvatarStatus.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No status indicator. |
| `Success` | 1 | Available or successful. |
| `Warning` | 2 | Away or needs attention. |
| `Danger` | 3 | Unavailable or in an error state. |

## Used by

- [`Avatar.Status`](/csharp/avatar)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
