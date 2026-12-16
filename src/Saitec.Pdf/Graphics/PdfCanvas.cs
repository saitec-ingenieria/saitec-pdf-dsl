// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Text;
using Saitec.Pdf.Core;
using Saitec.Pdf.Fonts;

namespace Saitec.Pdf.Graphics;

public sealed class PdfCanvas {
    private readonly List<CanvasCommand> _commands = new();

    internal PdfCanvas() {
    }

    internal bool HasText { get; private set; }

    public void DrawText(string text, PdfFont font, double x, double y) {
        if (text == null) {
            throw new ArgumentNullException(nameof(text));
        }

        if (font == null) {
            throw new ArgumentNullException(nameof(font));
        }

        HasText = true;
        _commands.Add(new TextCommand(text, font, x, y));
    }

    public void DrawLine(double x1, double y1, double x2, double y2, PdfColor color) {
        _commands.Add(new LineCommand(x1, y1, x2, y2, color));
    }

    public void DrawRectangle(double x, double y, double width, double height) {
        _commands.Add(new RectangleCommand(x, y, width, height));
    }

    internal byte[] BuildContent(PageSize pageSize) {
        var builder = new StringBuilder();
        foreach (var command in _commands) {
            command.Write(builder, pageSize);
        }

        return Encoding.ASCII.GetBytes(builder.ToString());
    }

    private abstract class CanvasCommand {
        public abstract void Write(StringBuilder builder, PageSize pageSize);
    }

    private sealed class TextCommand : CanvasCommand {
        private readonly string _text;
        private readonly PdfFont _font;
        private readonly double _x;
        private readonly double _y;

        public TextCommand(string text, PdfFont font, double x, double y) {
            _text = text;
            _font = font;
            _x = x;
            _y = y;
        }

        public override void Write(StringBuilder builder, PageSize pageSize) {
            // User space is top-left with y growing downward. The y value is the baseline.
            var pdfY = pageSize.Height - _y;
            builder.Append("BT\n");
            builder.Append("/F1 ").Append(PdfNumbers.Format(_font.Size)).Append(" Tf\n");
            builder.Append("1 0 0 1 ")
                .Append(PdfNumbers.Format(_x))
                .Append(' ')
                .Append(PdfNumbers.Format(pdfY))
                .Append(" Tm\n");
            builder.Append('(').Append(WinAnsiEncoding.Escape(_text)).Append(") Tj\n");
            builder.Append("ET\n");
        }
    }

    private sealed class LineCommand : CanvasCommand {
        private readonly double _x1;
        private readonly double _y1;
        private readonly double _x2;
        private readonly double _y2;
        private readonly PdfColor _color;

        public LineCommand(double x1, double y1, double x2, double y2, PdfColor color) {
            _x1 = x1;
            _y1 = y1;
            _x2 = x2;
            _y2 = y2;
            _color = color;
        }

        public override void Write(StringBuilder builder, PageSize pageSize) {
            builder.Append(_color.ToStrokeOperator()).Append('\n');
            builder.Append("1 w\n");
            builder.Append(PdfNumbers.Format(_x1)).Append(' ').Append(PdfNumbers.Format(pageSize.Height - _y1)).Append(" m\n");
            builder.Append(PdfNumbers.Format(_x2)).Append(' ').Append(PdfNumbers.Format(pageSize.Height - _y2)).Append(" l\n");
            builder.Append("S\n");
        }
    }

    private sealed class RectangleCommand : CanvasCommand {
        private readonly double _x;
        private readonly double _y;
        private readonly double _width;
        private readonly double _height;

        public RectangleCommand(double x, double y, double width, double height) {
            _x = x;
            _y = y;
            _width = width;
            _height = height;
        }

        public override void Write(StringBuilder builder, PageSize pageSize) {
            // y is the top edge. PDF's re operator uses the lower-left corner.
            var pdfY = pageSize.Height - (_y + _height);
            builder.Append(Colors.Black.ToStrokeOperator()).Append('\n');
            builder.Append("1 w\n");
            builder.Append(PdfNumbers.Format(_x)).Append(' ')
                .Append(PdfNumbers.Format(pdfY)).Append(' ')
                .Append(PdfNumbers.Format(_width)).Append(' ')
                .Append(PdfNumbers.Format(_height)).Append(" re\n");
            builder.Append("S\n");
        }
    }
}
