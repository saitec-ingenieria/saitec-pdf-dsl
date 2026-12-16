// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Globalization;

namespace Saitec.Pdf.Serialization;

public sealed class PdfCrossReference {
    private readonly List<long> _offsets = new();

    public int Size => _offsets.Count + 1;

    internal void Add(long offset) => _offsets.Add(offset);

    internal void Write(PdfOutput output) {
        output.Write("xref\n");
        output.Write("0 ");
        output.Write(Size.ToString(CultureInfo.InvariantCulture));
        output.Write("\n");
        output.Write("0000000000 65535 f \n");
        foreach (var offset in _offsets) {
            output.Write(offset.ToString("D10", CultureInfo.InvariantCulture));
            output.Write(" 00000 n \n");
        }
    }
}
