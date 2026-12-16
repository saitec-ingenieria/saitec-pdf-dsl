// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.PdfDsl.Rendering;

public class StringMeasure(double width, double height) {
    public double Width { get; } = width;
    public double Height { get; } = height;
}
