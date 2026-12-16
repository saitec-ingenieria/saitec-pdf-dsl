// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Graphics;
using Saitec.Pdf.Images;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Drawing;

public sealed class B64ImgCommand : IPdfCommand {
    private readonly string _rawX;
    private readonly string _rawY;
    private readonly string _rawWidth;
    private readonly string _rawHeight;
    private readonly string _imageFormat;
    private readonly byte[] _imageData;

    public B64ImgCommand(string dataPart) {
        // B64IMG:x,y,width,height,format,base64
        // format is PNG, JPG, or JPEG. The base64 value is everything after the fifth comma.
        var data = dataPart.Split(',', 6);

        if (data.Length < 6) {
            _rawX = "0";
            _rawY = "0";
            _rawWidth = "0";
            _rawHeight = "0";
            _imageFormat = "PNG";
            _imageData = [];
            return;
        }

        _rawX = data[0].Replace("{", " ").Trim();
        _rawY = data[1];
        _rawWidth = data[2];
        _rawHeight = data[3];
        _imageFormat = data[4].Trim();
        try {
            _imageData = Convert.FromBase64String(data[5].Trim());
        } catch (FormatException) {
            _imageData = [];
        }
    }

    public void Execute(PdfRenderContext ctx) {
        var posX = PdfRenderContext.TryParseDouble(_rawX);
        ctx.NextY(_rawY);
        var imgWidth = PdfRenderContext.TryParseDouble(_rawWidth);
        var imgHeight = PdfRenderContext.TryParseDouble(_rawHeight);

        var resize = ctx.Config.ImageResizeFactor <= 0
            ? 1.0f
            : ctx.Config.ImageResizeFactor;

        var drawX = posX * PdfRenderContext.FactorX;
        var drawY = ctx.Y;
        var drawWidth = imgWidth * PdfRenderContext.FactorX * resize;
        var drawHeight = imgHeight * PdfRenderContext.FactorY * resize;

        try {
            using var stream = new MemoryStream(_imageData);
            var image = _imageFormat.ToUpperInvariant() switch {
                "JPG" or "JPEG" => new JpegDecoder().Decode(stream),
                _ => new PngDecoder().Decode(stream)
            };
            ctx.Canvas.DrawImage(image, drawX, drawY, drawWidth, drawHeight);
        } catch (Exception ex) {
            DrawImageError(ctx, $"Error imagen {ex}", drawX, drawY);
        }
    }

    private static void DrawImageError(PdfRenderContext ctx, string message, double x, double y) {
        var font = ctx.Document.Fonts.Add("Arial", 8, PdfFontStyle.Italic);
        ctx.Canvas.DrawText(message, font, x, y, Colors.Red);
    }
}
