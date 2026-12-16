// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;

namespace Saitec.Pdf.Fonts;

[Flags]
public enum PdfFontStyle {
    Regular = 0,
    Bold = 1,
    Italic = 2,
    Underline = 4
}
