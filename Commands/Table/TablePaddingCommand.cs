// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Linq;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TablePaddingCommand(string data) : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        // If there is no active table, nothing to do
        if (ctx.CurrentTable == null) {
            return;
        }

        // Original behavior:
        // var paddingData = row.Substring(12).Split(';');
        // tbl?.Padding = (int)tryParseD(paddingData[0], 0);

        var parts = data
            .Split(';')
            .Select(x => x.Trim())
            .ToArray();

        if (parts.Length == 0 || string.IsNullOrEmpty(parts[0])) {
            return;
        }

        var padding = PdfRenderContext.TryParseDouble(parts[0]);
        ctx.CurrentTable.Padding = padding;
    }
}