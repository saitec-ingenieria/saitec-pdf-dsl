// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Linq;
using PdfSharp.Drawing;

using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Text;

public sealed class BlockTxtCommand : IPdfCommand {
    private readonly double _x;
    private readonly string _rawY;
    private readonly double _maxWidth;
    private readonly string _text;

    public BlockTxtCommand(string? dataPart) {
        // Original logic:
        // var data = row.Substring(9).Split(',');
        // var xPos = FactorX * tryParseD(data[0], 0);
        // y = nextY(y, data[1]);
        // var maxWidth = tryParseD(data[2], 0);
        // var words = string.Join(",", data.Skip(3)).Split(' ');

        var data = (dataPart ?? string.Empty)
            .Split(',');

        if (data.Length < 3) {
            _x = 0;
            _rawY = "0";
            _maxWidth = 0;
            _text = string.Empty;
            return;
        }

        _x = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data[0]);
        _rawY = data[1];
        _maxWidth = PdfRenderContext.TryParseDouble(data[2]);

        _text = data.Length > 3
            ? string.Join(",", data.Skip(3))
            : string.Empty;
    }

    public void Execute(PdfRenderContext ctx) {
        if (string.IsNullOrEmpty(_text) || _maxWidth <= 0) {
            return;
        }

        var font = ctx.CurrentFont;

        // Move Y according to the DSL ("10", "+5", etc.)
        ctx.NextY(_rawY);

        var words = _text
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var line = string.Empty;

        foreach (var word in words) {
            var tempLine = (line + word + " ").TrimStart();
            var width = ctx.Gfx.MeasureString(tempLine, font).Width;

            // Note: original code compared width with maxWidth directly, without FactorX.
            if (width > _maxWidth && !string.IsNullOrEmpty(line)) {
                ctx.Gfx.DrawString(line, font, XBrushes.Black, _x, ctx.Y);
                ctx.Y += font.Height;
                line = word + " ";
            } else {
                line = tempLine + " ";
            }
        }

        line = line.TrimEnd();
        if (!string.IsNullOrEmpty(line)) {
            ctx.Gfx.DrawString(line, font, XBrushes.Black, _x, ctx.Y);
        }
    }
}