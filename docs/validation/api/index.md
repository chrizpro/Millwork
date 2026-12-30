# Validation API reference

Everything public in `Millwork.Validation`, plus the `Form`, `ValidationSummary` and
`ValidationMessage` controls in `Millwork.Controls`. Both namespaces are covered by the
single `mw:` XAML namespace.

The [concept pages](/validation/rules) explain when to use each; this section answers *what is the
exact member, and what does it do?*

<SectionCards :items="[
  { tag: 'Attached', title: 'Validation', text: 'The attached properties and static methods that put rules on a control and read the result.', link: '/validation/api/validation' },
  { tag: 'Classes', title: 'Rule classes', text: 'ValidationRule, AsyncValidationRule, every built-in rule, and the short-form parser.', link: '/validation/api/rules' },
  { tag: 'Controls', title: 'Form and its companions', text: 'Form, ValidationSummary and ValidationMessage.', link: '/validation/api/form' },
  { tag: 'Types', title: 'Supporting types', text: 'ValidationContext, ValidationError, ValidationMode and the event types.', link: '/validation/api/types' },
]" />

## Namespaces

| Namespace | Contains |
| --- | --- |
| `Millwork.Validation` | `Validation`, `ValidationRule`, `AsyncValidationRule`, the rule classes, `ValidationRuleCollection`, `ValidationContext`, `ValidationError`, `ValidationMode` |
| `Millwork.Controls` | `Form`, `ValidationSummary`, `ValidationMessage` |

In XAML both are `mw:`. In C#:

```csharp
using Millwork.Controls;
using Millwork.Validation;
```

### The name `Validation`

The static class and its namespace share a name. Outside the library that is harmless —
`Validation.AddRules(...)` resolves to the class once the namespace is imported. Code *inside* a
namespace beginning `Millwork` (the library's own tests, for one) finds the namespace
first; give the class an alias there:

```csharp
using V = Millwork.Validation.Validation;

V.AddRules(field, new RequiredRule());
```

## At a glance

```csharp
// Attach
Validation.SetRule(field, "required|email");
Validation.AddRules(field, new RequiredRule(), new MinLengthRule { Length = 8 });
Validation.SetMode(form, ValidationMode.Lazy);
Validation.SetName(checkBox, "The terms");

// Ask
bool ok = Validation.Validate(field);
bool all = await Validation.ValidateAsync(field);
string? message = Validation.GetError(field);
bool touched = Validation.GetIsTouched(field);

// A form
bool submitted = await form.SubmitAsync();
IReadOnlyList<Control> fields = form.Fields;
bool wrong = form.Errors.Count > 0;
form.Reset();
```

## Stability

Everything on these pages is public API and follows [semantic versioning](/releases/versioning).
The classes that run the rules internally — the per-field validator that watches focus and value
changes — are not: they may change shape without notice, and nothing here depends on them.

## See also

- [Validation overview](/validation/) and [Getting started](/validation/getting-started).
- The [C# API](/csharp/) section for the rest of the library's classes.
