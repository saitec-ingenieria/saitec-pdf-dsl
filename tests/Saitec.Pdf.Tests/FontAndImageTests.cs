// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using Saitec.Pdf.Core;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Graphics;
using Saitec.Pdf.Images;

namespace Saitec.Pdf.Tests;

public class FontAndImageTests {
    [Fact]
    public void Add_ArialBold_UsesHelveticaBoldMetrics() {
        using var document = new PdfDocument();
        var font = document.Fonts.Add("Arial", 1000, PdfFontStyle.Bold);

        Assert.Equal("Helvetica-Bold", font.BaseFontName);
        Assert.Equal(722, font.MeasureWidth("A"), 0);
    }

    [Fact]
    public void DrawImage_Png_EmbedsDeviceRgbImage() {
        var png = CreateRgbPng(255, 0, 0);
        var image = new PngDecoder().Decode(new MemoryStream(png));

        using var document = new PdfDocument();
        var page = document.AddPage(PageSize.Letter);
        page.Canvas.DrawImage(image, 10, 20, 30, 40);

        using var output = new MemoryStream();
        document.Save(output);
        var text = Encoding.Latin1.GetString(output.ToArray());

        Assert.Contains("/Subtype /Image", text);
        Assert.Contains("/ColorSpace /DeviceRGB", text);
        Assert.Contains("30 0 0 40 10 732 cm", text);
    }

    [Fact]
    public void DrawRectangle_WithFill_EmitsFillAndStroke() {
        using var document = new PdfDocument();
        var page = document.AddPage(PageSize.Letter);
        page.Canvas.DrawRectangle(10, 10, 20, 30, Colors.Black, Colors.LightGray);

        using var output = new MemoryStream();
        document.Save(output);
        var text = Encoding.Latin1.GetString(output.ToArray());

        Assert.Contains("0.827 0.827 0.827 rg", text);
        Assert.Contains("10 752 20 30 re", text);
        Assert.Contains("B\n", text);
    }

    private static byte[] CreateRgbPng(byte red, byte green, byte blue) {
        var raw = new byte[] { 0, red, green, blue };
        var compressed = ZlibCompress(raw);
        using var png = new MemoryStream();
        png.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        WriteChunk(png, "IHDR", new byte[] { 0, 0, 0, 1, 0, 0, 0, 1, 8, 2, 0, 0, 0 });
        WriteChunk(png, "IDAT", compressed);
        WriteChunk(png, "IEND", Array.Empty<byte>());
        return png.ToArray();
    }

    private static byte[] ZlibCompress(byte[] data) {
        using var deflate = new MemoryStream();
        using (var compressor = new DeflateStream(deflate, CompressionLevel.Fastest, leaveOpen: true)) {
            compressor.Write(data, 0, data.Length);
        }

        var body = deflate.ToArray();
        var checksum = Adler32(data);
        var result = new byte[body.Length + 6];
        result[0] = 0x78;
        result[1] = 0x01;
        Buffer.BlockCopy(body, 0, result, 2, body.Length);
        result[^4] = (byte)(checksum >> 24);
        result[^3] = (byte)(checksum >> 16);
        result[^2] = (byte)(checksum >> 8);
        result[^1] = (byte)checksum;
        return result;
    }

    private static uint Adler32(byte[] data) {
        uint a = 1;
        uint b = 0;
        foreach (var value in data) {
            a = (a + value) % 65521;
            b = (b + a) % 65521;
        }

        return (b << 16) | a;
    }

    private static void WriteChunk(Stream stream, string type, byte[] data) {
        var length = new byte[] {
            (byte)(data.Length >> 24),
            (byte)(data.Length >> 16),
            (byte)(data.Length >> 8),
            (byte)data.Length
        };
        stream.Write(length);
        stream.Write(Encoding.ASCII.GetBytes(type));
        stream.Write(data);
        stream.Write(new byte[4]);
    }
}
