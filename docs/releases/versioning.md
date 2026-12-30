# Versioning and upgrading

The library follows [Semantic Versioning](https://semver.org/). This page says what that means for
*this* library: what counts as public, and what a bump should tell you.

## What a version number promises

Versions are `MAJOR.MINOR.PATCH`.

| Bump | Means |
| --- | --- |
| **Patch** (0.1.0 → 0.1.1) | Bug fixes. No API change, no intended visual change beyond the fix. |
| **Minor** (0.1.0 → 0.2.0) | New controls, properties and members. Existing API keeps working. |
| **Major** (0.x → 1.0, 1.x → 2.0) | Breaking changes to public API. |

### While the major version is 0

Semantic Versioning treats `0.y.z` as **initial development**: anything may change at any time. In
practice, for this library, that means a **minor** bump in 0.x may contain breaking changes, and the
release notes will mark them **Changed** and say what to do. Patch releases will not.

Pin to a minor version while the major is 0 — `0.1.*` — and read the notes before moving.

## What is public API

Public API is what the documentation describes and what the compiler lets you reach.

| Public | Not public |
| --- | --- |
| Every control, its properties, methods, events and pseudo-classes | Internal helper types (gesture trackers, adaptive watchers, the per-field validator) |
| The `PART_` names a control theme must provide, as listed on each page | Any `PART_` name not listed, and the structure of a default template |
| Resource keys of the design tokens (`MillworkBrushPrimary`, `MillworkRadiusMd`…) | Resource keys not documented on [Theming](/guide/theming) |
| `MillworkAdaptive`, the chart data types and the markdown helpers | Anything marked `internal`, or not reachable from the public surface |
| The XAML namespace `urn:millwork` | CLR namespaces other than through that XAML namespace |

The [C# API](/csharp/) section says the same of its own classes: "this section does not make internal
gesture trackers, adaptive watchers, or template implementation details part of the supported
application API." Depending on the *structure* of a default template is the most common way to
be broken by a minor release; [Extending controls](/guide/extending-controls) shows the supported
alternatives at each step.

## Keeping an appearance fixed

Semantic Versioning is about API, and a control's look is not part of its API. If your application
depends on exact spacing, radii or colors, do not rely on the defaults staying put: every color is a
token, so an application that has overridden a token keeps its override, and a replaced control theme
is yours entirely. [Control themes](/recipes/control-themes) shows how.

## Upgrading

A short checklist, in order:

1. Read the release notes between your version and the target, looking for **Changed**.
2. Build with warnings visible, in case a member has been marked obsolete.
3. Run your tests. If you have a headless test project, the visual regressions that matter —
   a control that does not render, a template part that was renamed — show up as a control with no
   template, which is one assertion:

   ```csharp
   Assert.True(control is TemplatedControl { Template: not null }, $"{control.GetType().Name} has no control theme.");
   ```

   This repository runs exactly that over every control on every build.
4. Look at the pages you use. Each component page ends with the API as it is in that version.

## Releasing

For maintainers: a release is a tag. Pushing `v0.1.0` runs the full test suite, packs the library
with that version, and pushes it to NuGet. The version in the repository is a placeholder; the tag
decides.

```sh
git tag v0.1.0
git push origin v0.1.0
```
