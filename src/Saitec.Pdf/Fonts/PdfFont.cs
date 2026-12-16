// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.Pdf.Fonts;

public sealed class PdfFont {
    internal PdfFont(string filePath, double size) {
        FilePath = filePath;
        Size = size;
    }

    public string FilePath { get; }

    public double Size { get; }
}
