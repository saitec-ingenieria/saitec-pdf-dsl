// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Linq;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;
using Saitec.PdfDsl.TableModel;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableStartCommand(string data) : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        var tbl = new TableObject();
        var tblData = data.Split(';');
        if (tblData.Length < 2) {
            ctx.CurrentTable = tbl;
            return;
        }

        var data1 = tblData[0].Split(',');
        if (data1.Length >= 4) {
            tbl.X = PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(data1[0]);
            ctx.NextY(data1[1]);
            tbl.Y = ctx.Y;
            tbl.Spacing = PdfRenderContext.FactorY * PdfRenderContext.TryParseDouble(data1[2]);
            tbl.TopMargin = PdfRenderContext.FactorY * PdfRenderContext.TryParseDouble(data1[3]);
        }

        tbl.ColumnWidths = tblData[1]
            .Split(',')
            .Select(x => PdfRenderContext.FactorX * PdfRenderContext.TryParseDouble(x.Trim()))
            .ToArray();

        ctx.CurrentTable = tbl;
        ctx.CurrentTable.RepeatHeader = true;
    }
}

public sealed class TableHeaderStartCommand : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        ctx.CurrentTable?.BeginHeaderSection();
    }
}

public sealed class TableHeaderEndCommand : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        ctx.CurrentTable?.EndHeaderSection();
    }
}