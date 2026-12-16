# Saitec.Pdf

**Saitec.Pdf** is a small PDF writer for business documents: invoices, reports, customs declarations, and shipping labels. It builds a PDF 1.4 file from pages, text, lines, rectangles, and images. **Saitec.PdfDsl** uses this library to render its command language.

The library targets `netstandard2.1` and is licensed under MIT.

---

## Quick start

Coordinates start at the top-left of the page and grow downward. Units are PDF points (1/72 inch). `DrawText` uses `y` as the text baseline. `DrawRectangle` draws a black outline; pass a fill color when the rectangle should be painted.

```csharp
using Saitec.Pdf.Core;
using Saitec.Pdf.Graphics;

using var document = new PdfDocument();
var page = document.AddPage(PageSize.Letter);
var canvas = page.Canvas;
var font = document.Fonts.Add("Arial", 12);

canvas.DrawText("SAITEC Ingeniería S.A.S.", font, 50, 50);
canvas.DrawLine(50, 75, 550, 75, Colors.Black);
canvas.DrawRectangle(50, 100, 500, 200);
document.Save("invoice.pdf");
```

`Save` also accepts a `Stream`.

---

## Pages

| Size | Points |
| --- | --- |
| `PageSize.Letter` | 612 × 792 |
| `PageSize.A4` | 595.28 × 841.89 |
| `PageSize.FromCentimeters(widthCm, heightCm)` | centimeters × 72 / 2.54 |

`pageSize.Landscape()` swaps width and height.

---

## Text

`document.Fonts.Add` takes a family name or a file name, a size in points, and an optional `PdfFontStyle` (`Regular`, `Bold`, `Italic`, `Underline`, or a combination).

Family names map to the standard PDF fonts:

| Requested name | PDF font |
| --- | --- |
| Arial, Helvetica, or any other name | Helvetica |
| Times, Times New Roman | Times |
| Courier, Courier New | Courier |

Bold and italic select the matching standard face. Underline is drawn as a line under the text. Widths come from the standard font metrics, so `font.MeasureWidth(text)` and `font.Height` match the face that is written. A path such as `Arial.ttf` is treated as the family name; the TrueType file is not embedded yet.

Text is encoded as WinAnsi. Characters outside Latin-1 are written as `?`.

```csharp
var title = document.Fonts.Add("Arial", 14, PdfFontStyle.Bold | PdfFontStyle.Underline);
canvas.DrawText("Invoice 1042", title, 50, 40, Colors.Black);
var width = title.MeasureWidth("Invoice 1042");
```

---

## Colors

Named colors are `Colors.Black`, `White`, `LightGray`, `DarkGray`, `Yellow`, and `Red`. `Colors.TryParse` also accepts those names (`gray` is `LightGray`) and `RGB:r,g,b` or `RGB:r;g;b` with channels clamped to 0–255.

```csharp
canvas.DrawRectangle(50, 100, 500, 40, Colors.Black, Colors.LightGray);

if (Colors.TryParse("RGB:220,220,220", out var fill)) {
    canvas.DrawRectangle(50, 150, 500, 20, Colors.Black, fill);
}
```

`new PdfColor(r, g, b)` builds a color from byte channels.

---

## Images

JPEG is embedded with DCTDecode. PNG must be 8-bit and non-interlaced. Supported PNG color types are grayscale, RGB, indexed, grayscale with alpha, and RGB with alpha. Alpha is composited on white.

```csharp
using var logo = File.OpenRead("logo.png");
var image = new PngDecoder().Decode(logo);
canvas.DrawImage(image, 50, 40, image.Width, image.Height);
```

Use `JpegDecoder` the same way for `.jpg` and `.jpeg`.

---

## Out of scope

This version writes new documents. It does not read or edit an existing PDF, and it does not add signatures, encryption, forms, PDF/A, complex scripts, or HTML-to-PDF.

---

## License

MIT. Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia. See [LICENSE.txt](LICENSE.txt).
