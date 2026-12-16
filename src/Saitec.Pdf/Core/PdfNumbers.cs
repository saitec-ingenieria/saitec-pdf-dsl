// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Globalization;

namespace Saitec.Pdf.Core;

internal static class PdfNumbers {
    public static string Format(double value) =>
        value.ToString("0.###", CultureInfo.InvariantCulture);
}
