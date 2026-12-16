// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Commands.Text;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableCellSubCommand : IPdfCommand {
    private readonly string _fontSpec;
    private readonly string _text;

    public TableCellSubCommand(string? data) {
        // data is everything after "CELL-SUB:"
        // Format:
        //   CELL-SUB:{name},{size},{style};{text}
        //
        // Size and style are optional, matching FONT.
        // Split only on the first ';' so the text can contain ';'.

        data ??= string.Empty;
        var parts = data.Split(';', 2);
        _fontSpec = parts[0];
        _text = parts.Length > 1 ? parts[1] : string.Empty;
    }

    public void Execute(PdfRenderContext ctx) {
        var table = ctx.CurrentTable;
        if (table == null) {
            return;
        }

        var font = FontCommand.Resolve(ctx, _fontSpec);
        table.SetLastCellSecondary(_text, font);
    }
}
