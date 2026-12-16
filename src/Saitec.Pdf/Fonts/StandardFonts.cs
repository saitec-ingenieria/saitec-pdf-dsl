// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using System.Linq;

namespace Saitec.Pdf.Fonts;

internal static class StandardFonts {
    internal static string ResolveBaseFont(string familyOrFile, PdfFontStyle style) {
        var family = Normalize(familyOrFile);
        var bold = style.HasFlag(PdfFontStyle.Bold);
        var italic = style.HasFlag(PdfFontStyle.Italic);

        if (family is "times" or "timesnewroman" or "timesroman") {
            if (bold && italic) return "Times-BoldItalic";
            if (bold) return "Times-Bold";
            if (italic) return "Times-Italic";
            return "Times-Roman";
        }

        if (family is "courier" or "couriernew") {
            if (bold && italic) return "Courier-BoldOblique";
            if (bold) return "Courier-Bold";
            if (italic) return "Courier-Oblique";
            return "Courier";
        }

        if (bold && italic) return "Helvetica-BoldOblique";
        if (bold) return "Helvetica-Bold";
        if (italic) return "Helvetica-Oblique";
        return "Helvetica";
    }

    internal static FontMetrics MetricsFor(string baseFontName) => baseFontName switch {
        "Helvetica-Bold" => StandardFontData.HelveticaBold,
        "Helvetica-Oblique" => StandardFontData.HelveticaOblique,
        "Helvetica-BoldOblique" => StandardFontData.HelveticaBoldOblique,
        "Times-Roman" => StandardFontData.TimesRoman,
        "Times-Bold" => StandardFontData.TimesBold,
        "Times-Italic" => StandardFontData.TimesItalic,
        "Times-BoldItalic" => StandardFontData.TimesBoldItalic,
        "Courier" => StandardFontData.Courier,
        "Courier-Bold" => StandardFontData.CourierBold,
        "Courier-Oblique" => StandardFontData.CourierOblique,
        "Courier-BoldOblique" => StandardFontData.CourierBoldOblique,
        _ => StandardFontData.Helvetica
    };

    private static string Normalize(string familyOrFile) {
        var name = Path.GetFileNameWithoutExtension(familyOrFile) ?? string.Empty;
        return new string(name.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
    }
}
