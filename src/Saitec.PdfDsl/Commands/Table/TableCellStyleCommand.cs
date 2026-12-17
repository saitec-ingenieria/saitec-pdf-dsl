// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Commands.Text;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableCellStyleCommand(string data) : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        var table = ctx.CurrentTable;
        if (table == null) {
            return;
        }

        var parts = data.Split(':', 2);
        var key = parts[0].Trim();
        var value = parts.Length > 1 ? parts[1].Trim() : string.Empty;
        if (value.Length == 0) {
            return;
        }

        if (key.Equals("FONT", StringComparison.OrdinalIgnoreCase)) {
            table.StyleFont = FontCommand.Resolve(ctx, value);
            return;
        }

        if (key.Equals("FONT-WEIGHT", StringComparison.OrdinalIgnoreCase)) {
            var source = table.StyleFont ?? ctx.CurrentFont;
            var size = source.Size.ToString("0.###", CultureInfo.InvariantCulture);
            table.StyleFont = FontCommand.Resolve(ctx, $"{source.FilePath},{size},{value}");
            return;
        }

        if (key.Equals("FG-COLOR", StringComparison.OrdinalIgnoreCase)) {
            table.StyleForeground = value;
            return;
        }

        if (key.Equals("BG-COLOR", StringComparison.OrdinalIgnoreCase)) {
            table.StyleBackground = value;
        }
    }
}
