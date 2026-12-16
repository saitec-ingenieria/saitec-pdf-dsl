// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Saitec.PdfDsl.Core;

namespace Saitec.PdfDsl.Dsl;

public static class PdfDslParser {
    public static PdfDocumentPlan Parse(IEnumerable<string>? rawLines, string? rootImagesPath, string? outputFileName) {
        if (rawLines == null) throw new ArgumentNullException(nameof(rawLines));

        var config = new PdfJobConfig { FileName = outputFileName };
        var plan = new PdfDocumentPlan { Config = config };

        // First: replace generic vars
        var text = replaceContentGenericVars(string.Join("\n", rawLines), rootImagesPath);
        var lines = text
            .Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(trimmed => !string.IsNullOrEmpty(trimmed));

        foreach (var trimmed in lines)
        {
            // SETTINGS
            if (trimmed.StartsWith("SETTING:", StringComparison.OrdinalIgnoreCase)) {
                parseSetting(trimmed, config);
                continue;
            }

            if (trimmed.Equals("FOOTER:YES", StringComparison.OrdinalIgnoreCase)) {
                config.AddFooter = true;
                continue;
            }

            if (trimmed.StartsWith("FOOTER-TEMPLATE:", StringComparison.OrdinalIgnoreCase)) {
                // Everything after "FOOTER-TEMPLATE:" is a normal DSL line
                var footerDsl = trimmed[16..].Trim();

                var footerCmd = PdfCommandFactory.Create(footerDsl, config);
                if (footerCmd != null) {
                    config.FooterCommands.Add(footerCmd);
                    config.AddFooter = true;
                }

                continue;
            }

            // DSL commands → IPdfCommand
            var cmd = PdfCommandFactory.Create(trimmed, config);
            if (cmd != null) {
                plan.Commands.Add(cmd);
            }
        }

        return plan;
    }

    private static void parseSetting(string line, PdfJobConfig config) {
        var settings = line[8..].Split([':'], 2);
        if (settings.Length == 0) return;

        var key = settings[0];
        var value = settings.Length > 1 ? settings[1] : string.Empty;

        switch (key) {
            case "FILENAME":
            case "PrintFileName":
                config.FileName = value;
                break;

            case "LANDSCAPE":
                config.IsLandscape = true;
                break;

            case "PAGESIZE": {
                var ps = value
                    .Split(',')
                    .Select(x => x.Trim())
                    .ToArray();
                if (ps.Length == 2) {
                    if (int.TryParse(ps[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var w))
                        config.PageWidthCm = w;
                    if (int.TryParse(ps[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var h))
                        config.PageHeightCm = h;
                }
                break;
            }

            case "MARGIN-TOP":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var mt))
                    config.MarginTop = mt;
                break;

            case "MARGIN-BOTTOM":
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var mb))
                    config.MarginBottom = mb;
                break;

            case "PDF-IMG-RESIZE":
                config.ImageResizeFactor = float.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var f)
                    ? f
                    : 1.0f;
                break;
        }
    }

    private static string replaceContentGenericVars(string? content, string? rootImagesPath) {
        var ret = content ?? string.Empty;
        ret = ret.Replace("[FECHA_ACTUAL]", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        ret = ret.Replace("[RUTA_BASE]", rootImagesPath ?? string.Empty);
        return ret;
    }
}