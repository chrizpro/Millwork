---
title: Fixer
description: "A demo photo editor built with Millwork, with live color work, a test strip and a safelight theme."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Fixer

A darkroom for photos. The sliders change the pixels of the picture, not a sketch of it. You can open a photo of your own from the File menu. It stays on your computer.

<DemoFrame app="fixer" />

## Things to try

- Press Test strip. The lamp goes red, as in a real darkroom, and the photo is printed seven times. Press the band that looks right.
- Choose Before and after, and drag the line.
- Press a finish, then change it with the sliders. Undo goes back one step at a time.
- Open a photo of your own, then export it.

## How it got its look

With the lamp on, the room is the gray of a photographer's gray card, so it does not change how you see the colors of a photo. With
the lamp off, everything but the photo is red. Those are the light and the dark theme of the app, and nothing else. The lamp button
only says which one to use.

```xml
<ResourceDictionary>
    <ResourceDictionary.ThemeDictionaries>
        <ResourceDictionary x:Key="Light">
            <SolidColorBrush x:Key="MillworkBrushSurface" Color="#565756" />
            <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#F4BE2A" />
        </ResourceDictionary>
        <ResourceDictionary x:Key="Dark">
            <SolidColorBrush x:Key="MillworkBrushSurface" Color="#1D0403" />
            <SolidColorBrush x:Key="MillworkBrushPrimary" Color="#FF4028" />
        </ResourceDictionary>
    </ResourceDictionary.ThemeDictionaries>
</ResourceDictionary>
```

- **The sliders** are [Sliders](/components/slider) with `Origin="Center"`, so the line grows from the middle in both directions.
- **The film** is a horizontal [List](/components/list). The frame you chose has a ring of grease pencil around it, as on a contact sheet.
- **The panel on the right** is an [Accordion](/components/accordion) that lets more than one part be open.
- **The photo, the graph and the pencil** are drawn by the app.

<div class="demo-pair">
<DemoFrame app="fixer" picture="fixer-2" still />
</div>

The whole app is in [`showcase/Fixer`](https://github.com/chrizpro/Millwork/tree/main/showcase/Fixer). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
