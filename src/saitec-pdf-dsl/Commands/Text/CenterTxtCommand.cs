// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Linq;
using PdfSharp.Drawing;

using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Text;

public sealed class CenterTxtCommand : IPdfCommand {
    private readonly double _x;
    private readonly string _rawY;
    private readonly string _text;

    public CenterTxtCommand(string dataPart) {
        var data = dataPart.Split(',');
        if (data.Length < 2) {
            _x = 0;
            _rawY = "0";
            _text = string.Empty;
            return;
        }

        _x = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data[0]);
        _rawY = data[1];
        _text = string.Join(",", data.Skip(2));
    }

    public void Execute(PdfRenderContext ctx) {
        var text = _text
            .Replace("#PAGE-NUMBER#", (ctx.CurrentPageIndex + 1).ToString(CultureInfo.InvariantCulture))
            .Replace("#TOTAL-PAGES#", ctx.TotalPages.ToString(CultureInfo.InvariantCulture));

        var font = ctx.CurrentFont;
        ctx.NextY(_rawY);
        var size = ctx.Gfx.MeasureString(text, font);
        ctx.Y += size.Height;

        var xPos = Math.Max(0, _x - size.Width / 2);
        ctx.Gfx.DrawString(text, font, XBrushes.Black, xPos, ctx.Y);
    }
}