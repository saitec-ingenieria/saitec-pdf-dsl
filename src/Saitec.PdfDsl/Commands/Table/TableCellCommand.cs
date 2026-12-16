// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Globalization;
using System.Linq;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Primitives;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableCellCommand : IPdfCommand {
    private readonly string? _settings;
    private readonly string _text;

    public TableCellCommand(string? data) {
        // data is everything after "CELL:"
        // Formats:
        //   CELL:{SETTINGS};{CELL-TEXT}
        //   CELL:{CELL-TEXT}
        //
        // We split only on the FIRST ';' so text can contain ';'

        data ??= string.Empty;

        var parts = data.Split(';', 2);

        if (parts.Length == 1) {
            // No settings, everything is text
            _settings = null;
            _text = parts[0];
        } else {
            // parts[0] = SETTINGS (maybe empty)
            // parts[1] = CELL-TEXT
            _settings = string.IsNullOrWhiteSpace(parts[0]) ? null : parts[0];
            _text = parts[1];
        }
    }

    public void Execute(PdfRenderContext ctx) {
        var table = ctx.CurrentTable;
        if (table == null) {
            // No active table: nothing to do
            return;
        }

        // Defaults
        var align = TextAlign.Default;
        var colSpan = 1;
        string? bgColor = null;

        // Parse SETTINGS: ALIGN:SPAN:BG-COLOR
        if (!string.IsNullOrWhiteSpace(_settings)) {
            var settingsParts = _settings
                .Split(':')
                .Select(p => p.Trim())
                .ToArray();

            if (settingsParts.Length >= 1 && !string.IsNullOrEmpty(settingsParts[0])) {
                align = parseAlign(settingsParts[0]);
            }

            if (settingsParts.Length >= 2 &&
                int.TryParse(settingsParts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var span) &&
                span > 0) {
                colSpan = span;
            }

            if (settingsParts.Length >= 3 && !string.IsNullOrEmpty(settingsParts[2])) {
                bgColor = string.Join(":", settingsParts.Skip(2));
            }
        }

        // Create the cell using your table object
        var cell = table.AddCell(_text, ctx.CurrentFont, align, colSpan);

        if (!string.IsNullOrWhiteSpace(bgColor)) {
            cell.BackgroundColor = bgColor;
        }
    }

    private static TextAlign parseAlign(string? token) {
        token = (token ?? string.Empty).Trim().ToUpperInvariant();

        // Support your Spanish tokens and some common English ones
        return token switch {
            "DER" or "RIGHT" or "END" => TextAlign.End,
            "MID" or "CENTER" or "CENTRE" => TextAlign.Center,
            //"IZQ" or "LEFT" or "START" => TextAlign.Start,
            _ => TextAlign.Default
        };
    }
}