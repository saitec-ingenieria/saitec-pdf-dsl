// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace Saitec.Pdf.Images;

public sealed class PdfImage {
    internal PdfImage(int width, int height, string colorSpace, byte[] data, string? filter) {
        Width = width;
        Height = height;
        ColorSpace = colorSpace;
        Data = data;
        Filter = filter;
    }

    public int Width { get; }

    public int Height { get; }

    internal string ColorSpace { get; }

    internal byte[] Data { get; }

    internal string? Filter { get; }

    internal string ResourceName { get; set; } = "Im1";
}
