// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.Pdf.Graphics;

public sealed class PdfBrush {
    public PdfBrush(PdfColor color) {
        Color = color;
    }

    public PdfColor Color { get; }
}
