// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Saitec.Pdf.Images;

public sealed class PngDecoder {
    private static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    public PdfImage Decode(Stream stream) {
        if (stream == null) {
            throw new ArgumentNullException(nameof(stream));
        }

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var data = buffer.ToArray();
        if (data.Length < Signature.Length) {
            throw new InvalidDataException("The stream is not a PNG image.");
        }

        for (var i = 0; i < Signature.Length; i++) {
            if (data[i] != Signature[i]) {
                throw new InvalidDataException("The stream is not a PNG image.");
            }
        }

        var width = 0;
        var height = 0;
        var bitDepth = 0;
        var colorType = 0;
        byte[]? palette = null;
        using var idat = new MemoryStream();
        var pos = Signature.Length;
        while (pos + 8 <= data.Length) {
            var length = ReadInt32(data, pos);
            var type = Encoding.ASCII.GetString(data, pos + 4, 4);
            var start = pos + 8;
            if (length < 0 || start + length + 4 > data.Length) {
                throw new InvalidDataException("The PNG image is truncated.");
            }

            if (type == "IHDR") {
                width = ReadInt32(data, start);
                height = ReadInt32(data, start + 4);
                bitDepth = data[start + 8];
                colorType = data[start + 9];
                if (data[start + 12] != 0) {
                    throw new NotSupportedException("Interlaced PNG images are not supported.");
                }
            } else if (type == "PLTE") {
                palette = new byte[length];
                Buffer.BlockCopy(data, start, palette, 0, length);
            } else if (type == "IDAT") {
                idat.Write(data, start, length);
            } else if (type == "IEND") {
                break;
            }

            pos = start + length + 4;
        }

        if (width <= 0 || height <= 0 || bitDepth != 8) {
            throw new NotSupportedException("Only 8-bit PNG images are supported.");
        }

        var bytesPerPixel = colorType switch {
            0 => 1,
            2 => 3,
            3 => 1,
            4 => 2,
            6 => 4,
            _ => throw new NotSupportedException("This PNG color type is not supported.")
        };

        var compressed = idat.ToArray();
        if (compressed.Length < 6) {
            throw new InvalidDataException("The PNG image has no image data.");
        }

        using var deflateInput = new MemoryStream(compressed, 2, compressed.Length - 6);
        using var deflate = new DeflateStream(deflateInput, CompressionMode.Decompress);
        using var raw = new MemoryStream();
        deflate.CopyTo(raw);
        var pixels = Unfilter(raw.ToArray(), width, height, bytesPerPixel);
        var rgb = ToRgb(pixels, width, height, colorType, palette);
        return new PdfImage(width, height, "DeviceRGB", rgb, null);
    }

    private static byte[] Unfilter(byte[] filtered, int width, int height, int bytesPerPixel) {
        var stride = width * bytesPerPixel;
        var output = new byte[height * stride];
        var prior = new byte[stride];
        var row = new byte[stride];
        var source = 0;
        for (var y = 0; y < height; y++) {
            if (source >= filtered.Length) {
                throw new InvalidDataException("The PNG image data is truncated.");
            }

            var filter = filtered[source++];
            if (source + stride > filtered.Length) {
                throw new InvalidDataException("The PNG image data is truncated.");
            }

            for (var i = 0; i < stride; i++) {
                var rawByte = filtered[source++];
                var left = i >= bytesPerPixel ? row[i - bytesPerPixel] : 0;
                var up = prior[i];
                var upLeft = i >= bytesPerPixel ? prior[i - bytesPerPixel] : 0;
                var value = filter switch {
                    0 => rawByte,
                    1 => rawByte + left,
                    2 => rawByte + up,
                    3 => rawByte + ((left + up) / 2),
                    4 => rawByte + Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException("The PNG image uses an unknown filter.")
                };
                row[i] = (byte)(value & 0xFF);
            }

            Buffer.BlockCopy(row, 0, output, y * stride, stride);
            Buffer.BlockCopy(row, 0, prior, 0, stride);
        }

        return output;
    }

    private static byte[] ToRgb(byte[] pixels, int width, int height, int colorType, byte[]? palette) {
        var rgb = new byte[width * height * 3];
        var pixel = 0;
        var target = 0;
        var count = width * height;
        for (var i = 0; i < count; i++) {
            switch (colorType) {
                case 0:
                    rgb[target++] = pixels[pixel];
                    rgb[target++] = pixels[pixel];
                    rgb[target++] = pixels[pixel];
                    pixel++;
                    break;
                case 2:
                    rgb[target++] = pixels[pixel++];
                    rgb[target++] = pixels[pixel++];
                    rgb[target++] = pixels[pixel++];
                    break;
                case 3:
                    var index = pixels[pixel++] * 3;
                    if (palette == null || index + 2 >= palette.Length) {
                        rgb[target++] = 0;
                        rgb[target++] = 0;
                        rgb[target++] = 0;
                    } else {
                        rgb[target++] = palette[index];
                        rgb[target++] = palette[index + 1];
                        rgb[target++] = palette[index + 2];
                    }
                    break;
                case 4:
                    var gray = pixels[pixel++];
                    var grayAlpha = pixels[pixel++];
                    var blendedGray = Blend(gray, grayAlpha);
                    rgb[target++] = blendedGray;
                    rgb[target++] = blendedGray;
                    rgb[target++] = blendedGray;
                    break;
                default:
                    var red = pixels[pixel++];
                    var green = pixels[pixel++];
                    var blue = pixels[pixel++];
                    var alpha = pixels[pixel++];
                    rgb[target++] = Blend(red, alpha);
                    rgb[target++] = Blend(green, alpha);
                    rgb[target++] = Blend(blue, alpha);
                    break;
            }
        }

        return rgb;
    }

    private static byte Blend(byte color, byte alpha) =>
        (byte)((color * alpha + 255 * (255 - alpha) + 127) / 255);

    private static int Paeth(int left, int up, int upLeft) {
        var estimate = left + up - upLeft;
        var leftDistance = Math.Abs(estimate - left);
        var upDistance = Math.Abs(estimate - up);
        var upLeftDistance = Math.Abs(estimate - upLeft);
        if (leftDistance <= upDistance && leftDistance <= upLeftDistance) {
            return left;
        }

        return upDistance <= upLeftDistance ? up : upLeft;
    }

    private static int ReadInt32(byte[] data, int offset) =>
        (data[offset] << 24) | (data[offset + 1] << 16) | (data[offset + 2] << 8) | data[offset + 3];
}
