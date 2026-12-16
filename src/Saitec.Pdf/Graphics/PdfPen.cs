// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;

namespace Saitec.Pdf.Graphics;

public sealed class PdfPen {
    public PdfPen(PdfColor color, double width = 1) {
        if (width <= 0 || double.IsNaN(width)) {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        Color = color;
        Width = width;
    }

    public PdfColor Color { get; }

    public double Width { get; }
}
