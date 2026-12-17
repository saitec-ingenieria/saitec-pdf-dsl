// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Linq;
using Saitec.Pdf.Fonts;
using Saitec.PdfDsl.Primitives;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.TableModel;

public sealed class TableObject {
    public double Padding { get; set; } = 2;
    public double Spacing { get; set; } = 5;
    public double TopMargin { get; set; } = 5;
    public double BorderWidth { get; set; } = 1;
    public string? BorderColor { get; set; }
    public PdfFont? StyleFont { get; set; }
    public string? StyleForeground { get; set; }
    public string? StyleBackground { get; set; }

    public double X { get; set; }
    public double Y { get; set; }

    public double[] ColumnWidths { get; set; } = [];
    public double TotalHeight { get; private set; }

    public List<TableRow> HeaderRows { get; } = [];
    public List<TableRow> BodyRows { get; } = [];

    public bool RepeatHeader { get; set; }

    private TableRow? _currentRow;
    private TableCell? _lastCell;
    private bool _buildingHeaderSection;

    private List<TableRow> CurrentRowCollection => _buildingHeaderSection ? HeaderRows : BodyRows;

    public void BeginHeaderSection() {
        _buildingHeaderSection = true;
        _currentRow = null;
        RepeatHeader = true; // usually if you define a header, you want it repeated
    }

    public void EndHeaderSection() {
        _buildingHeaderSection = false;
        _currentRow = null;
    }
    
    public TableCell AddCell(string text, PdfFont font, TextAlign align = TextAlign.Default, int colSpan = 1) {
        if (ColumnWidths is null || ColumnWidths.Length == 0) {
            throw new InvalidOperationException("Table has no defined columns (ColumnWidths is empty).");
        }

        if (colSpan <= 0) {
            throw new ArgumentOutOfRangeException(nameof(colSpan), "ColSpan must be greater than zero.");
        }

        ensureCurrentRowHasCapacity(colSpan);

        var currentUsedColumns = _currentRow!.Cells.Sum(c => c.ColSpan);
        var remainingColumns = ColumnWidths.Length - currentUsedColumns;
        colSpan = Math.Min(colSpan, remainingColumns);

        var cell = new TableCell {
            Text = text,
            Align = align,
            Padding = Padding,
            ColSpan = colSpan,
            Width = ColumnWidths
                .Skip(currentUsedColumns)
                .Take(colSpan)
                .Sum(),
            Spacing = Spacing,
            Font = StyleFont ?? font,
            ForegroundColor = StyleForeground,
            BackgroundColor = StyleBackground
        };

        _currentRow.Cells.Add(cell);
        _lastCell = cell;
        return cell;
    }

    public void SetLastCellSecondary(string text, PdfFont font) {
        if (_lastCell == null) {
            return;
        }

        _lastCell.SecondaryText = text;
        _lastCell.SecondaryFont = font;
    }

    public void AddCaption(string text, PdfFont font) {
        var cell = AddCell(text, font, TextAlign.Center);
        cell.IsCaption = true;

        // Force next cell to start on a new row
        _currentRow = null;
    }

    public double Print(PdfPrintContext? ctx) {
        if (ctx is null || BodyRows.Count == 0) {
            return Y;
        }

        calculate(ctx);

        var y = Y;

        if (RepeatHeader && HeaderRows.Count > 0) {
            y = printRowCollection(HeaderRows, ctx, y);
        }

        foreach (var row in BodyRows) {
            if (!ctx.IsValidHeight(y + row.Height)) {
                y = TopMargin;
                y += ctx.AddPage();

                if (RepeatHeader && HeaderRows.Count > 0) {
                    y = printRowCollection(HeaderRows, ctx, y);
                }
            }

            y = printSingleRow(row, ctx, y);
        }

        return y;
    }

    private double printRowCollection(IEnumerable<TableRow> rows, PdfPrintContext ctx, double y) => 
        rows.Aggregate(y, (current, row) => printSingleRow(row, ctx, current));

    private double printSingleRow(TableRow row, PdfPrintContext ctx, double y) {
        var x = X;

        foreach (var cell in row.Cells) {
            cell.Print(x, y, ctx, BorderWidth, BorderColor);
            x += cell.Width;
        }

        return y + row.Height;
    }

    private void calculate(PdfPrintContext ctx) {
        foreach (var row in HeaderRows) {
            row.Calculate(ctx);
        }
        
        foreach (var row in BodyRows) {
            row.Calculate(ctx);
        }

        TotalHeight = HeaderRows.Concat(BodyRows).Sum(r => r.Height);

        // Make caption cell span the full table width (if it exists)
        var captionRow = BodyRows.FirstOrDefault(x => x.Cells.Any(y => y.IsCaption));
        var captionCell = captionRow?.Cells.FirstOrDefault(c => c.IsCaption);
        if (captionCell == null) {
            return;
        }
        captionCell.Width = ColumnWidths.Sum();
        captionCell.ColSpan = ColumnWidths.Length;
    }

    /// <summary>
    /// Ensures there is a current row with space for 'neededColumns' more columns,
    /// taking into account existing cell ColSpans.
    /// </summary>
    private void ensureCurrentRowHasCapacity(int neededColumns) {
        if (_currentRow == null) {
            _currentRow = new TableRow();
            CurrentRowCollection.Add(_currentRow);
            return;
        }

        var usedColumns = _currentRow.Cells.Sum(c => c.ColSpan);
        var remainingColumns = ColumnWidths.Length - usedColumns;

        if (remainingColumns >= neededColumns) {
            return;
        }
        
        _currentRow = new TableRow();
        CurrentRowCollection.Add(_currentRow);
    }
}