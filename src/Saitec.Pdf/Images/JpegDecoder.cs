// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.IO;

namespace Saitec.Pdf.Images;

public sealed class JpegDecoder {
    public PdfImage Decode(Stream stream) {
        if (stream == null) {
            throw new ArgumentNullException(nameof(stream));
        }

        throw new NotImplementedException("JPEG decoding is not implemented in this version.");
    }
}
