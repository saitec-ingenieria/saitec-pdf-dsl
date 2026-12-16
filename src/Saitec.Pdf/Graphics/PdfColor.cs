// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Globalization;

namespace Saitec.Pdf.Graphics;

public readonly struct PdfColor {
    public PdfColor(byte r, byte g, byte b) {
        R = r;
        G = g;
        B = b;
    }

    public byte R { get; }

    public byte G { get; }

    public byte B { get; }

    internal string ToStrokeOperator() =>
        string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} RG", Channel(R), Channel(G), Channel(B));

    internal string ToFillOperator() =>
        string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} rg", Channel(R), Channel(G), Channel(B));

    private static string Channel(byte value) =>
        (value / 255d).ToString("0.###", CultureInfo.InvariantCulture);
}
