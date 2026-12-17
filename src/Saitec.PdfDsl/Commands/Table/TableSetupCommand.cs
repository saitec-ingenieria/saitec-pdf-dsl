// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableSetupCommand(string data) : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        var table = ctx.CurrentTable;
        if (table == null) {
            return;
        }

        var parts = data.Split(':', 2);
        var key = parts[0].Trim();
        var value = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        if (key.Equals("BORDER-WIDTH", StringComparison.OrdinalIgnoreCase)) {
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var width) && width >= 0) {
                table.BorderWidth = width;
            }

            return;
        }

        if (key.Equals("BORDER-COLOR", StringComparison.OrdinalIgnoreCase) && value.Length > 0) {
            table.BorderColor = value;
        }
    }
}
