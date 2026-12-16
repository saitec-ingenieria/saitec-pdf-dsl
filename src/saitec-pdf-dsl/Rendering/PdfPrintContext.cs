// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Saitec.PdfDsl.Rendering;

public class PdfPrintContext(
    PdfPage currentPage,
    XGraphics currentGraphics,
    XFont fnt,
    Func<(PdfPage, XGraphics, double)> addPage,
    Func<double, bool> isValidY) {
    public XGraphics CurrentGraphics { get; set; } = currentGraphics;
    public PdfPage CurrentPage { get; set; } = currentPage;

    public double AddPage() {
        var (pdfPage, xGraphics, marginTop) = addPage.Invoke();
        CurrentPage = pdfPage;
        CurrentGraphics = xGraphics;
        return marginTop;
    }

    public void DrawRectangle(double x, double y, double width, double height) {
        CurrentGraphics.DrawRectangle(XPens.Black, x, y, width, height);
    }

    public void DrawFilledRectangle(double x, double y, double width, double height, string colorName) {
        var brush = colorName.ToLowerInvariant() switch {
            "gray" or "lightgray" => XBrushes.LightGray,
            "darkgray" => XBrushes.DarkGray,
            "black" => XBrushes.Black,
            "white" => XBrushes.White,
            "yellow" => XBrushes.Yellow,
            _ => XBrushes.White
        };
        CurrentGraphics.DrawRectangle(XPens.Black, brush, x, y, width, height);
    }

    public bool IsValidHeight(double altura) {
        return isValidY(altura);
    }

    public void DrawString(double x, double y, string txt, XFont? font) {
        CurrentGraphics.DrawString(txt, font ?? fnt, XBrushes.Black, x, y);
    }

    public StringMeasure MeasureTextSize(string text, XFont? font) {
        return StringMeasure.Measure(CurrentGraphics, text, font ?? fnt);
    }
}