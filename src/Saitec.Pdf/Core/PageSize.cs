// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.Pdf.Core;

public readonly struct PageSize {
    public PageSize(double width, double height) {
        Width = width;
        Height = height;
    }

    public double Width { get; }

    public double Height { get; }

    public static PageSize Letter { get; } = new(612, 792);

    public static PageSize A4 { get; } = new(595.28, 841.89);

    public static PageSize FromCentimeters(double widthCm, double heightCm) =>
        new(widthCm * 72d / 2.54d, heightCm * 72d / 2.54d);

    public PageSize Landscape() => new(Height, Width);
}
