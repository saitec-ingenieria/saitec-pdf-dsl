// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

namespace Saitec.Pdf.Fonts;

public sealed class PdfFontCollection {
    private readonly List<PdfFont> _fonts = new();

    public PdfFont Add(string familyOrFile, double size) =>
        Add(familyOrFile, size, PdfFontStyle.Regular);

    public PdfFont Add(string familyOrFile, double size, PdfFontStyle style) {
        if (string.IsNullOrWhiteSpace(familyOrFile)) {
            throw new ArgumentException("Font family or file path is required.", nameof(familyOrFile));
        }

        if (size <= 0 || double.IsNaN(size)) {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        var font = new PdfFont(familyOrFile, size, style);
        _fonts.Add(font);
        return font;
    }
}
