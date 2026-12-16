// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Globalization;

namespace Saitec.Pdf.Graphics;

public static class Colors {
    public static PdfColor Black => new(0, 0, 0);

    public static PdfColor White => new(255, 255, 255);

    public static PdfColor LightGray => new(211, 211, 211);

    public static PdfColor DarkGray => new(169, 169, 169);

    public static PdfColor Yellow => new(255, 255, 0);

    public static PdfColor Red => new(255, 0, 0);

    public static bool TryParse(string? name, out PdfColor color) {
        color = default;
        if (string.IsNullOrWhiteSpace(name)) {
            return false;
        }

        if (name.StartsWith("RGB:", StringComparison.OrdinalIgnoreCase)) {
            var parts = name[4..].Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 3
                && int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var r)
                && int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var g)
                && int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var b)) {
                color = new PdfColor((byte)Math.Clamp(r, 0, 255), (byte)Math.Clamp(g, 0, 255), (byte)Math.Clamp(b, 0, 255));
                return true;
            }

            return false;
        }

        switch (name.Trim().ToLowerInvariant()) {
            case "black":
                color = Black;
                return true;
            case "white":
                color = White;
                return true;
            case "gray":
            case "lightgray":
                color = LightGray;
                return true;
            case "darkgray":
                color = DarkGray;
                return true;
            case "yellow":
                color = Yellow;
                return true;
            case "red":
                color = Red;
                return true;
            default:
                return false;
        }
    }
}
