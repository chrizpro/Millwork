---
title: Backbeat
description: "A demo drum machine built with Millwork, with restyled chips for keys, custom knobs and real sound."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Backbeat

A drum machine with eight drums and sixteen steps. It has no recordings in it. Every sound is made by the browser while you listen, so the knobs change the sound itself. Turn your sound on.

<DemoFrame app="backbeat" />

## Things to try

- Press play, or the space bar.
- Drag across the keys to paint a beat. Press the dice for one that nobody has heard before.
- Press the name of a drum to hear it, then set how hard each of its steps is hit.
- Turn Tune and Decay on the snare. Mute one drum, or listen to only one.

## How it got its look

The keys are [Chips](/components/chip). A chip can be on or off, takes the keyboard and has a name for a screen reader, which is all a
key on a drum machine needs. A theme of its own gives it a cap, a lamp and an edge.

```xml
<ControlTheme x:Key="Key" TargetType="mw:Chip">
    <Setter Property="Template">
        <ControlTemplate>
            <Border Name="Face" Height="38" CornerRadius="5" Background="{TemplateBinding Background}">
                <Border Name="Lamp" Width="12" Height="4" CornerRadius="2" VerticalAlignment="Bottom" Margin="0,0,0,6" Background="#40000000" />
            </Border>
        </ControlTemplate>
    </Setter>
    <Style Selector="^:not(:checked) /template/ Border#Face">
        <Setter Property="Background" Value="#CFCDC5" />
    </Style>
    <Style Selector="^:checked /template/ Border#Lamp">
        <Setter Property="Background" Value="#FFF8E0" />
    </Style>
</ControlTheme>
```

- **The knobs** are [Knobs](/components/knob) with another face. The face is a class that inherits `DialGauge` and draws a black cap; turning, scrolling and the arrow keys still belong to the knob.
- **M and S** are the same chip again, small and square.
- **How hard** is sixteen upright [Sliders](/components/slider), and the meters are a segmented [Progress](/components/progress).
- **The menus** are [menus](/components/context-menu) under plain buttons in the title bar.

<div class="demo-pair">
<DemoFrame app="backbeat" picture="backbeat-2" still />
</div>

The whole app is in [`showcase/Backbeat`](https://github.com/chrizpro/Millwork/tree/main/showcase/Backbeat). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
