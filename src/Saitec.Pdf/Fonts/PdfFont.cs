// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.Pdf.Fonts;

public sealed class PdfFont {
    internal PdfFont(string source, double size, PdfFontStyle style) {
        FilePath = source;
        Size = size;
        Style = style;
        BaseFontName = StandardFonts.ResolveBaseFont(source, style);
        Metrics = StandardFonts.MetricsFor(BaseFontName);
        Height = Metrics.GetLineHeight(size);
    }

    public string FilePath { get; }

    public double Size { get; }

    public PdfFontStyle Style { get; }

    public string BaseFontName { get; }

    public FontMetrics Metrics { get; }

    public double Height { get; }

    internal string ResourceName { get; set; } = "F1";

    public double MeasureWidth(string text) => Metrics.MeasureWidth(text, Size);
}
