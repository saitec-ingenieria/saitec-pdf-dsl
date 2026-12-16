// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;

namespace Saitec.Pdf.Fonts;

public sealed class FontMetrics {
    public double MeasureWidth(string text, double fontSize) {
        if (text == null) {
            throw new ArgumentNullException(nameof(text));
        }

        if (fontSize <= 0 || double.IsNaN(fontSize)) {
            throw new ArgumentOutOfRangeException(nameof(fontSize));
        }

        throw new NotImplementedException("Font metrics are not implemented in this version.");
    }
}
