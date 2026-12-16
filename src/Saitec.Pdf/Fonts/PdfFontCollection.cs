// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

namespace Saitec.Pdf.Fonts;

public sealed class PdfFontCollection {
    private readonly List<PdfFont> _fonts = new();

    public PdfFont Add(string fontFilePath, double size) {
        if (string.IsNullOrWhiteSpace(fontFilePath)) {
            throw new ArgumentException("Font file path is required.", nameof(fontFilePath));
        }

        if (size <= 0 || double.IsNaN(size)) {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        // The file is stored for a later TrueType reader. Text is drawn with Helvetica for now.
        var font = new PdfFont(fontFilePath, size);
        _fonts.Add(font);
        return font;
    }
}
