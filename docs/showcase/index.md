---
title: Showcase
description: "Seven demo apps built with Millwork. Three look like websites, two like phone apps and two like desktop apps."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Seven apps that do not look alike

All of them are made of the same Millwork controls, and all of them run in this page. Some look like a website, some like a phone and
some like a desktop app. Each page says how the app got its look.

<DemoWall />

## About these apps

They are demos. Nothing is sold, sent or saved, and what you do is gone when you close the page.

The same code runs in the browser and on the desktop. The frames around the apps are part of this site. To run one on your computer,
clone the repository and start `showcase/Gallery.Desktop` with the name of an app:

```sh
pwsh scripts/pack-local.ps1 -SkipVerification
dotnet run --project showcase/Gallery.Desktop -- Fixer
```

Backbeat makes its sounds with the browser, so it is silent on the desktop.

A style that was hard to write is a bug to us. Making these apps led to a number of fixes in the library, and they are all in
the [changelog](/releases/changelog).
