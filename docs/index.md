---
layout: home
title: Components for every screen
---

## Whole apps, not only parts

These two are made of the same controls. They run in the browser, and so do [five more](/showcase/).

<div class="demo-duo">
<a href="./showcase/provenance" aria-label="Provenance, a shop"><DemoFrame app="provenance" still /></a>
<a href="./showcase/fixer" aria-label="Fixer, a photo editor"><DemoFrame app="fixer" still /></a>
</div>

## One control, several ways in

The API does not force every application into either code-behind or MVVM. Bind state when it belongs
to a view model, call a method when the view needs to do something now, and replace a template when
the default visual structure is not yours.

Browse form fields, navigation, feedback, and data display in the [component catalog](/components/).
Add specialized features with [Extensions](/extensions/): RichTextEditor, Graphs, and Validations.

Turn those controls into application features with [Recipes](/recipes/): validated settings,
MVVM dialogs, loading and recovery states, custom item templates, behavior overrides, reusable
control themes, and touch-friendly layouts.

Each component page lists the members of that control. To write your UI in code, or to build controls of your own from Millwork's classes, use the [C# API](/csharp/).

<div class="millwork-api-path" role="list" aria-label="The five parts of a Millwork control API">
  <div class="millwork-api-path__item" role="listitem"><strong>Properties</strong><span>describe state</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Methods</strong><span>perform actions</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Events</strong><span>report lifecycle</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Templates</strong><span>compose appearance</span></div>
  <div class="millwork-api-path__item" role="listitem"><strong>Hooks</strong><span>specialize behavior</span></div>
</div>

See [How the API is organized](/guide/api-design), and [Extending controls](/guide/extending-controls).

## Every figure is a real frame

The images in these pages are not mockups. They are rendered by the test suite from the actual
controls, in both theme variants, on every build — so a figure cannot show something the library no
longer does.

The playgrounds go further: they are the Avalonia application itself, compiled to WebAssembly and
embedded in the page. What you click is the library — and switching the device picker to Phone
reloads the same build with the mobile code path forced, rather than showing you a picture of it.

```xml
<mw:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago" IsExpandable="True">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />

    <mw:Card.Actions>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <mw:Button Content="Dismiss" Variant="Text" Size="Small" />
            <mw:Button Content="Open" Size="Small" />
        </StackPanel>
    </mw:Card.Actions>
</mw:Card>
```

## See inside your running app

When a style is ignored or a button stays gray, you should not have to guess. The [Inspector](/inspector/) opens beside
your desktop app and shows every control, what set each value, the view model behind it, and what happened when you
clicked. It works with any Avalonia app, with or without Millwork.

<Figure src="/snapshots/inspector-timeline-light.png" dark="/snapshots/inspector-timeline-dark.png"
        alt="The Inspector after ticking a check box: the timeline shows the press, the view model changing and the button becoming enabled" />

[Add it to your app](/inspector/), or read how it finds [the usual problems](/inspector/problems).

## Latest from the blog

<LatestPosts :count="3" />

More in the [blog](/blog/), and what each version contains in the [release notes](/releases/).
