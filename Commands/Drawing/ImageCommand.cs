// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using PdfSharp.Drawing;

using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Drawing;

public sealed class ImageCommand : IPdfCommand {
    private readonly string _path;
    private readonly string _rawX;
    private readonly string _rawY;
    private readonly string _rawWidth;
    private readonly string _rawHeight;

    public ImageCommand(string dataPart) {
        // Expected format (like your original code):
        // IMG path,x,y,width,height
        //
        // Example:
        // IMG c:\temp\logo.png,10,+5,50,20

        var data = dataPart.Split(',');

        if (data.Length < 5) {
            // Graceful fallback if malformed
            _path = string.Empty;
            _rawX = "0";
            _rawY = "0";
            _rawWidth = "0";
            _rawHeight = "0";
            return;
        }

        _path = data[0].Trim();
        _rawX = data[1].Replace("{", " ").Trim(); // keep your original cleaning
        _rawY = data[2];
        _rawWidth = data[3];
        _rawHeight = data[4];
    }

    public void Execute(PdfRenderContext ctx) {
        if (string.IsNullOrWhiteSpace(_path)) {
            return;
        }

        // Parse numeric values
        var posX = PdfRenderContext.TryParseDouble(_rawX);
        ctx.NextY(_rawY); // updates ctx.Y according to DSL ("10" / "+5" etc.)
        var imgWidth = PdfRenderContext.TryParseDouble(_rawWidth);
        var imgHeight = PdfRenderContext.TryParseDouble(_rawHeight);

        // Apply factors + global resize factor from config
        var resize = ctx.Config.ImageResizeFactor <= 0
            ? 1.0f
            : ctx.Config.ImageResizeFactor;

        var drawX = posX * PdfRenderContext.FactorX;
        var drawY = ctx.Y; // same as your original (cast to int, but double is OK here)
        var drawWidth = imgWidth * PdfRenderContext.FactorX * resize;
        var drawHeight = imgHeight * PdfRenderContext.FactorY * resize;

        if (!File.Exists(_path)) {
            // Log or handle missing image file
            ctx.Gfx.DrawString($"Image not found: {_path}", new XFont("Arial", 8, XFontStyleEx.Italic), XBrushes.Red,
                drawX, drawY);
            return;
        }

        try {
            using var xImage = XImage.FromFile(_path);
            ctx.Gfx.DrawImage(
                xImage,
                drawX,
                drawY,
                drawWidth,
                drawHeight
            );
        } catch(Exception ex) {
            ctx.Gfx.DrawString($"Error imagen {_path} {ex}", new XFont("Arial", 8, XFontStyleEx.Italic), XBrushes.Red, drawX, drawY);
        }
    }
}