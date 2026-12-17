// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Graphics;
using Saitec.PdfDsl.Primitives;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.TableModel;

public sealed class TableCell {
    public string? Text { get; set; }
    public string? SecondaryText { get; set; }
    public List<string> Lines { get; } = [];
    public List<string> SecondaryLines { get; } = [];

    public double Width { get; set; }
    public double Height { get; private set; }
    public double RowHeight { get; set; }
    public double Spacing { get; set; }
    public double Padding { get; set; }
    public TextAlign Align { get; set; }
    public PdfFont Font { get; set; } = null!;
    public PdfFont? SecondaryFont { get; set; }
    public string? ForegroundColor { get; set; }
    public string? BackgroundColor { get; set; }
    public int ColSpan { get; set; } = 1;
    public bool IsCaption { get; set; }

    public void Calculate(PdfPrintContext ctx) {
        Lines.Clear();
        SecondaryLines.Clear();

        wrap(ctx, Text, Font, Lines, keepEmptyLine: true);
        var height = blockHeight(ctx, Lines, Font) + 2 * Padding;

        if (SecondaryFont != null) {
            wrap(ctx, SecondaryText, SecondaryFont, SecondaryLines, keepEmptyLine: false);
            height += blockHeight(ctx, SecondaryLines, SecondaryFont);
        }

        Height = height;
    }

    public void Print(double x, double yStart, PdfPrintContext ctx, double borderWidth, string? borderColor) {
        ctx.DrawCellBorder(x, yStart, Width, RowHeight, BackgroundColor, borderColor, borderWidth);

        var textColor = Colors.TryParse(ForegroundColor, out var parsed) ? parsed : Colors.Black;
        var y = yStart + Padding - Spacing / 2d;
        drawLines(x, ref y, ctx, Lines, Font, textColor);

        if (SecondaryFont != null) {
            drawLines(x, ref y, ctx, SecondaryLines, SecondaryFont, textColor);
        }
    }

    private void wrap(PdfPrintContext ctx, string? text, PdfFont font, List<string> lines, bool keepEmptyLine) {
        var value = (text ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(value)) {
            if (keepEmptyLine) {
                lines.Add(string.Empty);
            }

            return;
        }

        var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) {
            if (keepEmptyLine) {
                lines.Add(string.Empty);
            }

            return;
        }

        lines.Add(words[0]);
        var index = 0;
        var usableWidth = Math.Max(0, Width - 2 * Padding);

        for (var i = 1; i < words.Length; i++) {
            var candidate = $"{lines[index]} {words[i]}";
            var candidateWidth = ctx.MeasureTextSize(candidate, font).Width;

            if (candidateWidth <= usableWidth) {
                lines[index] = candidate;
            } else {
                lines.Add(words[i]);
                index++;
            }
        }
    }

    private double blockHeight(PdfPrintContext ctx, IReadOnlyList<string> lines, PdfFont font) {
        if (lines.Count == 0) {
            return 0;
        }

        var lineHeight = ctx.MeasureTextSize("A", font).Height;
        return (Spacing + lineHeight) * lines.Count;
    }

    private void drawLines(double x, ref double y, PdfPrintContext ctx, IReadOnlyList<string> lines, PdfFont font, PdfColor color) {
        foreach (var line in lines) {
            var measure = ctx.MeasureTextSize(line, font);
            y += measure.Height + Spacing;

            var internalX = Align switch {
                TextAlign.End => x + Width - measure.Width - Padding,
                TextAlign.Center => x + (Width - measure.Width) / 2d,
                _ => x + Padding
            };

            ctx.DrawString(internalX, y, line, font, color);
        }
    }
}