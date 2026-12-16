// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.Pdf.Graphics;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Drawing;

public sealed class LineCommand : IPdfCommand {
    private readonly double _xi;
    private readonly double _xf;
    private readonly string _y1Token;
    private readonly string _y2Token;

    public LineCommand(string dataPart) {
        var data = dataPart.Split(',');
        if (data.Length < 4) {
            _xi = _xf = 0;
            _y1Token = "0";
            _y2Token = "0";
            return;
        }

        _xi = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data[0]);
        _xf = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data[1]);
        _y1Token = data[2];
        _y2Token = data[3];
    }

    public void Execute(PdfRenderContext ctx) {
        var yi = ctx.NextY(_y1Token);
        var yf = ctx.NextY(_y2Token);

        ctx.Canvas.DrawLine(_xi, yi, _xf, yf, Colors.Black);
    }
}