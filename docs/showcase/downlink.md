---
title: Downlink
description: "A demo social network built with Millwork, with posts, polls, answers, profiles and a dark theme."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Downlink

A social network whose members are spacecraft. The photos are from NASA and the distances are real, rounded. No spacecraft wrote any of the posts, and NASA has not endorsed them.

<DemoFrame app="downlink" />

## Things to try

- Like a post. The heart fills, and shrinks under your finger while you press.
- Turn on the far side, at the bottom left. The whole app goes dark.
- Vote in a poll, or open the answers and write one. It takes as long as light would to get there.
- Open a photo, and go through the rest of them with the arrow keys.

## How it got its look

The buttons under a post are [Chips](/components/chip). A chip can already be on or off, and says so to a screen reader. This one has a
new template with room for an icon that fills when it is on.

```xml
<ControlTheme x:Key="Reaction" TargetType="mw:Chip" BasedOn="{StaticResource {x:Type mw:Chip}}">
    <Setter Property="IsSelectable" Value="True" />
    <Setter Property="BorderThickness" Value="0" />
    <Setter Property="Background" Value="Transparent" />
    <Style Selector="^:checked">
        <Setter Property="Foreground" Value="{DynamicResource MillworkBrushPrimaryText}" />
    </Style>
</ControlTheme>
```

- **The menu** is a [List](/components/list) on a wide screen and a [BottomNavigation](/components/bottom-navigation) on a phone. Both are bound to the same number.
- **Light and dark** are two sets of the same brushes. The app has no other code for its dark side.
- **The three dishes** that are listening now are [Sparklines](/components/sparkline) with bars.
- **The dotted line** under a post is drawn by the app. A pulse travels along it, and takes longer for a spacecraft that is farther away.

<div class="demo-pair">
<DemoFrame app="downlink" picture="downlink-2" still />
</div>

The whole app is in [`showcase/Downlink`](https://github.com/chrizpro/Millwork/tree/main/showcase/Downlink). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
