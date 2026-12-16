// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.Pdf.Graphics;

namespace Saitec.Pdf.Core;

public sealed class PdfPage {
    internal PdfPage(PageSize size) {
        Size = size;
        Canvas = new PdfCanvas();
    }

    public PageSize Size { get; }

    public PdfCanvas Canvas { get; }
}
