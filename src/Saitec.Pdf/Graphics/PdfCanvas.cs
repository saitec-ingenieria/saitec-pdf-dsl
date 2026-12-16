// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Text;
using Saitec.Pdf.Core;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Images;

namespace Saitec.Pdf.Graphics;

public sealed class PdfCanvas {
    private readonly List<CanvasCommand> _commands = new();

    internal PdfCanvas() {
    }

    internal bool HasText { get; private set; }

    public void DrawText(string text, PdfFont font, double x, double y) =>
        DrawText(text, font, x, y, Colors.Black);

    public void DrawText(string text, PdfFont font, double x, double y, PdfColor color) {
        if (text == null) {
            throw new ArgumentNullException(nameof(text));
        }

        if (font == null) {
            throw new ArgumentNullException(nameof(font));
        }

        HasText = true;
        _commands.Add(new TextCommand(text, font, x, y, color));
    }

    public void DrawLine(double x1, double y1, double x2, double y2, PdfColor color) {
        _commands.Add(new LineCommand(x1, y1, x2, y2, color));
    }

    public void DrawRectangle(double x, double y, double width, double height) {
        _commands.Add(new RectangleCommand(x, y, width, height, Colors.Black, null));
    }

    public void DrawRectangle(double x, double y, double width, double height, PdfColor stroke, PdfColor fill) {
        _commands.Add(new RectangleCommand(x, y, width, height, stroke, fill));
    }

    public void DrawImage(PdfImage image, double x, double y, double width, double height) {
        if (image == null) {
            throw new ArgumentNullException(nameof(image));
        }

        _commands.Add(new ImageCommand(image, x, y, width, height));
    }

    internal void Collect(List<PdfFont> fonts, List<PdfImage> images) {
        foreach (var command in _commands) {
            command.Collect(fonts, images);
        }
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

        public virtual void Collect(List<PdfFont> fonts, List<PdfImage> images) {
        }
    }

    private sealed class TextCommand : CanvasCommand {
        private readonly string _text;
        private readonly PdfFont _font;
        private readonly double _x;
        private readonly double _y;
        private readonly PdfColor _color;

        public TextCommand(string text, PdfFont font, double x, double y, PdfColor color) {
            _text = text;
            _font = font;
            _x = x;
            _y = y;
            _color = color;
        }

        public override void Collect(List<PdfFont> fonts, List<PdfImage> images) => fonts.Add(_font);

        public override void Write(StringBuilder builder, PageSize pageSize) {
            // User space is top-left with y growing downward. The y value is the baseline.
            var pdfY = pageSize.Height - _y;
            builder.Append("q\n");
            builder.Append(_color.ToFillOperator()).Append('\n');
            builder.Append("BT\n");
            builder.Append('/').Append(_font.ResourceName).Append(' ')
                .Append(PdfNumbers.Format(_font.Size)).Append(" Tf\n");
            builder.Append("1 0 0 1 ")
                .Append(PdfNumbers.Format(_x))
                .Append(' ')
                .Append(PdfNumbers.Format(pdfY))
                .Append(" Tm\n");
            builder.Append('(').Append(WinAnsiEncoding.Escape(_text)).Append(") Tj\n");
            builder.Append("ET\n");

            if (_font.Style.HasFlag(PdfFontStyle.Underline) && _text.Length > 0) {
                var width = _font.MeasureWidth(_text);
                var underlineY = pageSize.Height - (_y + _font.Metrics.UnderlineOffset(_font.Size));
                builder.Append(_color.ToStrokeOperator()).Append('\n');
                builder.Append(PdfNumbers.Format(_font.Metrics.UnderlineThickness(_font.Size))).Append(" w\n");
                builder.Append(PdfNumbers.Format(_x)).Append(' ').Append(PdfNumbers.Format(underlineY)).Append(" m\n");
                builder.Append(PdfNumbers.Format(_x + width)).Append(' ').Append(PdfNumbers.Format(underlineY)).Append(" l\n");
                builder.Append("S\n");
            }

            builder.Append("Q\n");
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
        private readonly PdfColor _stroke;
        private readonly PdfColor? _fill;

        public RectangleCommand(double x, double y, double width, double height, PdfColor stroke, PdfColor? fill) {
            _x = x;
            _y = y;
            _width = width;
            _height = height;
            _stroke = stroke;
            _fill = fill;
        }

        public override void Write(StringBuilder builder, PageSize pageSize) {
            // y is the top edge. PDF's re operator uses the lower-left corner.
            var pdfY = pageSize.Height - (_y + _height);
            if (_fill.HasValue) {
                builder.Append(_fill.Value.ToFillOperator()).Append('\n');
            }

            builder.Append(_stroke.ToStrokeOperator()).Append('\n');
            builder.Append("1 w\n");
            builder.Append(PdfNumbers.Format(_x)).Append(' ')
                .Append(PdfNumbers.Format(pdfY)).Append(' ')
                .Append(PdfNumbers.Format(_width)).Append(' ')
                .Append(PdfNumbers.Format(_height)).Append(" re\n");
            builder.Append(_fill.HasValue ? "B\n" : "S\n");
        }
    }

    private sealed class ImageCommand : CanvasCommand {
        private readonly PdfImage _image;
        private readonly double _x;
        private readonly double _y;
        private readonly double _width;
        private readonly double _height;

        public ImageCommand(PdfImage image, double x, double y, double width, double height) {
            _image = image;
            _x = x;
            _y = y;
            _width = width;
            _height = height;
        }

        public override void Collect(List<PdfFont> fonts, List<PdfImage> images) => images.Add(_image);

        public override void Write(StringBuilder builder, PageSize pageSize) {
            var pdfY = pageSize.Height - (_y + _height);
            builder.Append("q\n");
            builder.Append(PdfNumbers.Format(_width)).Append(" 0 0 ")
                .Append(PdfNumbers.Format(_height)).Append(' ')
                .Append(PdfNumbers.Format(_x)).Append(' ')
                .Append(PdfNumbers.Format(pdfY)).Append(" cm\n");
            builder.Append('/').Append(_image.ResourceName).Append(" Do\n");
            builder.Append("Q\n");
        }
    }
}
