// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using Saitec.Pdf.Fonts;
using Saitec.PdfDsl.Primitives;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.TableModel;

public sealed class TableCell {
    public string? Text { get; set; }
    public List<string> Lines { get; } = [];

    public double Width { get; set; }
    public double Height { get; private set; }
    public double RowHeight { get; set; }
    public double Spacing { get; set; }
    public double Padding { get; set; }
    public TextAlign Align { get; set; }
    public PdfFont Font { get; set; } = null!;
    public string? BackgroundColor { get; set; }
    public int ColSpan { get; set; } = 1;
    public bool IsCaption { get; set; }

    public void Calculate(PdfPrintContext ctx) {
        Lines.Clear();

        var lineHeight = ctx.MeasureTextSize("A", Font).Height;
        var text = (Text ?? string.Empty).Trim();
        
        if (string.IsNullOrEmpty(text)) {
            Lines.Add(string.Empty);
        } else {
            var words = text
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0) {
                Lines.Add(string.Empty);
            } else {
                Lines.Add(words[0]);
                var index = 0;

                for (var i = 1; i < words.Length; i++) {
                    var candidate = $"{Lines[index]} {words[i]}";
                    var candidateWidth = ctx.MeasureTextSize(candidate, Font).Width;

                    // Available width: consider horizontal padding
                    var usableWidth = Math.Max(0, Width - 2 * Padding);

                    if (candidateWidth <= usableWidth) {
                        Lines[index] = candidate;
                    } else {
                        Lines.Add(words[i]);
                        index++;
                    }
                }
            }
        }

        // Total height: lines + top/bottom padding
        Height = (Spacing + lineHeight) * Lines.Count + 2 * Padding;
    }

    public void Print(double x, double yStart, PdfPrintContext ctx) {
        // Background / border
        if (!string.IsNullOrEmpty(BackgroundColor)) {
            ctx.DrawFilledRectangle(x, yStart, Width, RowHeight, BackgroundColor);
        } else {
            ctx.DrawRectangle(x, yStart, Width, RowHeight);
        }

        // Start point for text (with top padding)
        var y = yStart + Padding - Spacing / 2d;

        foreach (var line in Lines) {
            var measure = ctx.MeasureTextSize(line, Font);
            y += measure.Height + Spacing;

            var internalX = Align switch {
                TextAlign.End => x + Width - measure.Width - Padding,
                TextAlign.Center => x + (Width - measure.Width) / 2d,
                _ => x + Padding
            };

            ctx.DrawString(internalX, y, line, Font);
        }
    }
}