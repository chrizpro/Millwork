---
title: Provenance
description: "A demo shop built with Millwork: search, filters, product pages, a basket and a checkout."
sidebar: false
aside: false
pageClass: demo-page
prev: false
next: false
---

# Provenance

A department store whose whole stock comes from museums. The objects and their dates are real. The prices, the reviews and the sale are not.

<DemoFrame app="provenance" />

## Things to try

- Point at a lamp. The photo moves closer and the price tag swings on its string.
- Search for “teapot”, or open Lighting and drag both ends of the price.
- Put something in the basket and check out. The delivery date, the gift note and the address all check what you type.
- Make the window narrow. The filters move into a sheet, and the shop still works with one hand.

## How it got its look

Every product is a [Card](/components/card) without its card: no border, no background, a photo in `Media`. A style does that, so the
card still handles the press, the keyboard and the focus ring.

```xml
<Style Selector="mw|Card.tile">
    <Setter Property="Variant" Value="Outlined" />
    <Setter Property="BorderThickness" Value="0" />
    <Setter Property="Background" Value="Transparent" />
</Style>
```

The rest of the shop comes from a few tokens and small styles.

- **The colors** are three brushes: one for what you can press, one for what is on sale, one for stars. They replace the theme's own.
- **The add button** is outlined, and turns solid when you point at its circle. That is one style that changes `Variant`.
- **The stars** are a read-only [Rating](/components/rating) with a `Precision` of 0.1, so 4.3 looks like 4.3.
- **The payment** ends in a [SlideToConfirm](/components/slide-to-confirm), because buying a lamp for $4,890 should not be one tap.
- **The columns** are a `ResponsiveGrid`: four products beside each other on a wide screen and two on a phone. [Pages that fit a phone](/guide/responsive-pages) explains it.
- **The price tag** is the one control the shop draws itself, in about a hundred lines.

<div class="demo-pair">
<DemoFrame app="provenance" picture="provenance-2" still />
</div>

The whole app is in [`showcase/Provenance`](https://github.com/chrizpro/Millwork/tree/main/showcase/Provenance). It uses the `Millwork` package as any other app would.

[All seven apps](/showcase/)
