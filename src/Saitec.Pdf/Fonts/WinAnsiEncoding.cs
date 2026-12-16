// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Text;

namespace Saitec.Pdf.Fonts;

internal static class WinAnsiEncoding {
    public static string Escape(string text) {
        var builder = new StringBuilder(text.Length);
        foreach (var ch in text) {
            var mapped = Map(ch);
            if (mapped == (byte)'(' || mapped == (byte)')' || mapped == (byte)'\\') {
                builder.Append('\\').Append((char)mapped);
                continue;
            }

            if (mapped < 32 || mapped > 126) {
                builder.Append('\\');
                builder.Append(ConvertToOctal(mapped));
                continue;
            }

            builder.Append((char)mapped);
        }

        return builder.ToString();
    }

    internal static byte Map(char ch) {
        if (ch == '\u20AC') {
            return 128;
        }

        if (ch <= 0x7F || (ch >= 0xA0 && ch <= 0xFF)) {
            return (byte)ch;
        }

        return (byte)'?';
    }

    private static string ConvertToOctal(byte value) {
        return System.Convert.ToString(value, 8).PadLeft(3, '0');
    }
}
