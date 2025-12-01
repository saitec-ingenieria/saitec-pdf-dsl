// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using PdfSharp.Drawing;

namespace Saitec.PdfDsl.Rendering;

public class StringMeasure(double width, double height) {
    public double Width { get; } = width;
    public double Height { get; } = height;

    public static StringMeasure From(XSize size) =>
        new(size.Width, size.Height);

    public static StringMeasure Measure(XGraphics gfx, string text, XFont font) {
        var size = gfx.MeasureString(text, font);
        return From(size);
    }
}