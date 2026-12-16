// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Linq;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.TableModel;

public sealed class TableRow {
    public List<TableCell> Cells { get; } = [];
    public double Height { get; private set; }

    public void Calculate(PdfPrintContext ctx) {
        foreach (var cell in Cells) {
            cell.Calculate(ctx);
        }

        Height = Cells.Count == 0 ? 0 : Cells.Max(x => x.Height);
        foreach (var cell in Cells) {
            cell.RowHeight = Height;
        }
    }
}