# C# API

Use this section when a component page is not enough: you are building views in code, changing how a control behaves, or
making something new out of the parts Millwork is built from.

For everyday use, start at the [component pages](/components/). Each one lists the members you are most likely to need,
next to examples of them.

## Write views in code

[Code-first setup](/csharp/code-first) registers the theme and builds a view without XAML.

## Build on Millwork

| You want to | Start with |
| --- | --- |
| Change one decision a control makes, such as what can be selected | [Derive from a control](/csharp/derive) |
| Draw a chart Millwork does not have | [Draw your own chart](/csharp/own-chart) |
| Add a form field with a label, an error and validation | [Make a field of your own](/csharp/own-field) |
| Reuse paging, trees, drafts or filters behind your own view | [Use the models on their own](/csharp/models) |
| Edit or preview Markdown | [Markdown helpers](/csharp/markdown) |
| See everything a subclass can override | [Overridable members](/csharp/overridable-members) |

The code on these pages is part of Millwork's test project, so it compiles and runs against the current version.

## Look up a class

[All namespaces](/csharp/classes) lists every public type. The class pages follow the layout of the .NET documentation:

1. The summary, namespace, assembly and declaration.
2. The base classes, derived classes and interfaces.
3. Examples and remarks, where there are any.
4. One alphabetical table for each kind of member: constructors, fields, properties, methods, events.

Members that come from a base class are in the same table, marked *(Inherited from …)*. Most of a control's members come
from Avalonia, so each page has a **Show** row above the first table:

| Choice | Shows |
| --- | --- |
| All members | Everything, including what Avalonia declares |
| From Millwork | What the class and its Millwork base classes declare |
| This class only | What the class itself declares |

Turn off **Protected** to hide the members that only a subclass can use. Your choice is remembered on the next page.
