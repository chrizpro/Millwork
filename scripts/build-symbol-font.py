"""Builds AvaloniaControls.Kit/Assets/KitSymbols.ttf, the arrows and marks the Kit's own templates use.

Most text fonts have no chevron, arrow or check mark. Desktop systems borrow them from another font, a browser
cannot and shows a box. Run this after changing a shape:  python scripts/build-symbol-font.py   (needs fonttools)
"""
import math
import pathlib
from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen

MIDDLE = 300  # Halfway between descent and ascent, so a line of one symbol is centered on it.
STROKE = 92


def circle(pen, x, y, r):
    # Eight quadratic arcs, clockwise.
    points = [(x + r * math.cos(-i * math.pi / 8) / (1 if i % 2 == 0 else math.cos(math.pi / 8)),
               y + r * math.sin(-i * math.pi / 8) / (1 if i % 2 == 0 else math.cos(math.pi / 8))) for i in range(16)]
    pen.moveTo(rounded(points[0]))
    for i in range(1, 16, 2):
        pen.qCurveTo(rounded(points[i]), rounded(points[(i + 1) % 16]))
    pen.closePath()


def rounded(point):
    return round(point[0]), round(point[1])


def polygon(pen, *points):
    area = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(points, points[1:] + points[:1]))
    points = points if area < 0 else points[::-1]
    pen.moveTo(rounded(points[0]))
    for point in points[1:]:
        pen.lineTo(rounded(point))
    pen.closePath()


def line(pen, *points, width=STROKE):
    """A round-ended stroke: a bar for each part and a dot on each corner. They overlap, all wound the same way."""
    half = width / 2
    for a, b in zip(points, points[1:]):
        length = math.dist(a, b)
        nx, ny = (b[1] - a[1]) / length * half, (a[0] - b[0]) / length * half
        polygon(pen, (a[0] + nx, a[1] + ny), (b[0] + nx, b[1] + ny), (b[0] - nx, b[1] - ny), (a[0] - nx, a[1] - ny))
    for x, y in points:
        circle(pen, x, y, half)


M = MIDDLE
SHAPES = {
    0x2039: (500, lambda p: line(p, (355, M + 220), (145, M), (355, M - 220))),                          # previous
    0x203A: (500, lambda p: line(p, (145, M + 220), (355, M), (145, M - 220))),                          # next
    0x00AB: (720, lambda p: (line(p, (320, M + 200), (130, M), (320, M - 200)), line(p, (590, M + 200), (400, M), (590, M - 200)))),  # first
    0x00BB: (720, lambda p: (line(p, (130, M + 200), (320, M), (130, M - 200)), line(p, (400, M + 200), (590, M), (400, M - 200)))),  # last
    0x2303: (640, lambda p: line(p, (100, M - 105), (320, M + 105), (540, M - 105))),                    # up
    0x2304: (640, lambda p: line(p, (100, M + 105), (320, M - 105), (540, M + 105))),                    # down
    0x2191: (640, lambda p: (line(p, (320, M - 300), (320, M + 300)), line(p, (110, M + 90), (320, M + 300), (530, M + 90)))),
    0x2193: (640, lambda p: (line(p, (320, M + 300), (320, M - 300)), line(p, (110, M - 90), (320, M - 300), (530, M - 90)))),
    0x2194: (960, lambda p: (line(p, (120, M), (840, M)), line(p, (300, M + 180), (120, M), (300, M - 180)), line(p, (660, M + 180), (840, M), (660, M - 180)))),
    0x2195: (960, lambda p: (line(p, (480, M - 360), (480, M + 360)), line(p, (300, M + 180), (480, M + 360), (660, M + 180)), line(p, (300, M - 180), (480, M - 360), (660, M - 180)))),
    0x2713: (820, lambda p: line(p, (130, M - 10), (330, M - 210), (690, M + 210), width=100)),          # done
    0x23F8: (760, lambda p: (line(p, (250, M - 220), (250, M + 220), width=130), line(p, (510, M - 220), (510, M + 220), width=130))),
    0x25B6: (760, lambda p: (polygon(p, (220, M + 260), (620, M), (220, M - 260)), line(p, (220, M + 260), (620, M), (220, M - 260), (220, M + 260), width=70))),
    0x2026: (820, lambda p: [circle(p, x, M, 70) for x in (180, 410, 640)]),                              # busy
    0x25CF: (640, lambda p: circle(p, 320, M, 240)),
}

glyphs, metrics, cmap = {}, {}, {}
for name, code in [(".notdef", None), ("space", 0x20)]:
    glyphs[name], metrics[name] = TTGlyphPen(None).glyph(), (500, 0)
    if code:
        cmap[code] = name
for code, (advance, draw) in SHAPES.items():
    pen, name = TTGlyphPen(None), f"uni{code:04X}"
    draw(pen)
    glyphs[name], metrics[name], cmap[code] = pen.glyph(), (advance, 0), name

font = FontBuilder(1000, isTTF=True)
font.setupGlyphOrder(list(glyphs))
font.setupCharacterMap(cmap)
font.setupGlyf(glyphs)
font.setupHorizontalMetrics({name: (advance, font.font["glyf"][name].xMin if hasattr(font.font["glyf"][name], "xMin") else 0) for name, (advance, _) in metrics.items()})
font.setupHorizontalHeader(ascent=800, descent=-200)
font.setupNameTable({"familyName": "Kit Symbols", "styleName": "Regular"})
font.setupOS2(sTypoAscender=800, sTypoDescender=-200, sTypoLineGap=0, usWinAscent=800, usWinDescent=200)
font.setupPost()
font.font["head"].created = font.font["head"].modified = 3_849_984_000  # The same file every time.
font.font.recalcTimestamp = False
target = pathlib.Path(__file__).parent.parent / "AvaloniaControls.Kit" / "Assets" / "KitSymbols.ttf"
target.parent.mkdir(exist_ok=True)
font.save(target)
print(target, target.stat().st_size, "bytes")
