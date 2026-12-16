// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.Pdf.Graphics;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Drawing;

public sealed class BoxCommand : IPdfCommand {
    private readonly double _xi;
    private readonly string _rawY;
    private readonly double _w;
    private readonly double _h;
    private readonly string? _penName;
    private readonly string? _brushName;

    public BoxCommand(string dataPart) {
        var data = dataPart.Split(',');

        if (data.Length < 4) {
            _xi = _w = _h = 0;
            _rawY = "0";
            return;
        }

        _xi = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data[0]);
        _rawY = data[1];
        _w = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data[2]);
        _h = PdfRenderContext.TryParseDouble(data[3]);

        _penName = data.Length > 4 ? data[4].Trim() : null;
        _brushName = data.Length > 5 ? data[5].Trim() : null;
    }

    public void Execute(PdfRenderContext ctx) {
        var yi = ctx.NextY(_rawY);

        var pen = ctx.ResolvePen(_penName, Colors.Black);
        var brush = ctx.ResolveBrush(_brushName, Colors.LightGray);

        ctx.Canvas.DrawRectangle(_xi, yi, _w, _h, pen, brush);
    }
}