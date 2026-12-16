// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.Pdf.Core;

public abstract class PdfObject {
    internal int ObjectNumber { get; set; }

    internal int Generation { get; set; }
}
