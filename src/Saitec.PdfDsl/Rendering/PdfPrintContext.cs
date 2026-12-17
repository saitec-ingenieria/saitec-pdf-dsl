// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Graphics;

namespace Saitec.PdfDsl.Rendering;

public class PdfPrintContext(
    PdfCanvas canvas,
    PdfFont font,
    Func<(PdfCanvas canvas, double marginTop)> addPage,
    Func<double, bool> isValidY) {
    public PdfCanvas Canvas { get; set; } = canvas;

    public double AddPage() {
        var (nextCanvas, marginTop) = addPage.Invoke();
        Canvas = nextCanvas;
        return marginTop;
    }

    public void DrawRectangle(double x, double y, double width, double height) {
        Canvas.DrawRectangle(x, y, width, height);
    }

    public void DrawFilledRectangle(double x, double y, double width, double height, string colorName) {
        var fill = Colors.TryParse(colorName, out var color) ? color : Colors.White;
        Canvas.DrawRectangle(x, y, width, height, Colors.Black, fill);
    }

    public void DrawCellBorder(
        double x,
        double y,
        double width,
        double height,
        string? fillName,
        string? strokeName,
        double strokeWidth) {
        PdfColor? fill = null;
        if (!string.IsNullOrWhiteSpace(fillName)) {
            fill = Colors.TryParse(fillName, out var parsedFill) ? parsedFill : Colors.White;
        }

        var stroke = Colors.TryParse(strokeName, out var parsedStroke) ? parsedStroke : Colors.Black;
        Canvas.DrawRectangle(x, y, width, height, stroke, fill, strokeWidth);
    }

    public bool IsValidHeight(double altura) => isValidY(altura);

    public void DrawString(double x, double y, string txt, PdfFont? textFont) =>
        DrawString(x, y, txt, textFont, Colors.Black);

    public void DrawString(double x, double y, string txt, PdfFont? textFont, PdfColor color) {
        Canvas.DrawText(txt, textFont ?? font, x, y, color);
    }

    public StringMeasure MeasureTextSize(string text, PdfFont? textFont) {
        var used = textFont ?? font;
        return new StringMeasure(used.MeasureWidth(text), used.Height);
    }
}
