// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.IO;

namespace Saitec.Pdf.Images;

public sealed class JpegDecoder {
    public PdfImage Decode(Stream stream) {
        if (stream == null) {
            throw new ArgumentNullException(nameof(stream));
        }

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var data = buffer.ToArray();
        if (data.Length < 4 || data[0] != 0xFF || data[1] != 0xD8) {
            throw new InvalidDataException("The stream is not a JPEG image.");
        }

        var index = 2;
        while (index + 3 < data.Length) {
            if (data[index] != 0xFF) {
                index++;
                continue;
            }

            while (index < data.Length && data[index] == 0xFF) {
                index++;
            }

            if (index >= data.Length) {
                break;
            }

            var marker = data[index++];
            if (marker == 0xD9 || marker == 0xDA) {
                break;
            }

            if (marker == 0x01 || (marker >= 0xD0 && marker <= 0xD8)) {
                continue;
            }

            if (index + 1 >= data.Length) {
                break;
            }

            var length = (data[index] << 8) | data[index + 1];
            if ((marker == 0xC0 || marker == 0xC1 || marker == 0xC2) && index + 7 < data.Length) {
                var height = (data[index + 3] << 8) | data[index + 4];
                var width = (data[index + 5] << 8) | data[index + 6];
                var components = data[index + 7];
                var colorSpace = components switch {
                    1 => "DeviceGray",
                    4 => "DeviceCMYK",
                    _ => "DeviceRGB"
                };
                return new PdfImage(width, height, colorSpace, data, "DCTDecode");
            }

            index += length;
        }

        throw new InvalidDataException("The JPEG image has no frame header.");
    }
}
