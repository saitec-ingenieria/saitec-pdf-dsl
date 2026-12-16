// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;

namespace Saitec.Pdf.Fonts;

public sealed class FontMetrics {
    private readonly short[] _widths;
    private readonly int _ascender;
    private readonly int _descender;
    private readonly int _underlinePosition;
    private readonly int _underlineThickness;

    internal FontMetrics(
        int ascender,
        int descender,
        int underlinePosition,
        int underlineThickness,
        short[] widths) {
        _ascender = ascender;
        _descender = descender;
        _underlinePosition = underlinePosition;
        _underlineThickness = underlineThickness;
        _widths = widths;
    }

    public double MeasureWidth(string text, double fontSize) {
        if (text == null) {
            throw new ArgumentNullException(nameof(text));
        }

        if (fontSize <= 0 || double.IsNaN(fontSize)) {
            throw new ArgumentOutOfRangeException(nameof(fontSize));
        }

        var units = 0;
        foreach (var ch in text) {
            units += _widths[WinAnsiEncoding.Map(ch)];
        }

        return units * fontSize / 1000d;
    }

    public double GetLineHeight(double fontSize) {
        if (fontSize <= 0 || double.IsNaN(fontSize)) {
            throw new ArgumentOutOfRangeException(nameof(fontSize));
        }

        return (_ascender - _descender) * fontSize / 1000d;
    }

    internal double UnderlineOffset(double fontSize) => -_underlinePosition * fontSize / 1000d;

    internal double UnderlineThickness(double fontSize) {
        var thickness = _underlineThickness * fontSize / 1000d;
        return thickness < 0.25d ? 0.25d : thickness;
    }
}
