// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;

namespace Saitec.Pdf.Fonts;

public static class TrueTypeReader {
    public static FontMetrics Read(string fontFilePath) {
        if (fontFilePath == null) {
            throw new ArgumentNullException(nameof(fontFilePath));
        }

        throw new NotImplementedException("TrueType font parsing is not implemented in this version.");
    }
}
