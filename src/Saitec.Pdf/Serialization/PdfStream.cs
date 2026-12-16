// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;

namespace Saitec.Pdf.Serialization;

public sealed class PdfStream : PdfDictionary {
    public PdfStream(byte[] data) {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        SetNumber("Length", data.Length);
    }

    public byte[] Data { get; }
}
