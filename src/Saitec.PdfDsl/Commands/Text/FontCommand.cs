// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Linq;
using Saitec.Pdf.Fonts;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Text;

public sealed class FontCommand : IPdfCommand {
    private readonly string[] _parts;
    private readonly string _key;

    public FontCommand(string line) {
        _parts = line
            .Split(',')
            .Select(x => x.Trim())
            .ToArray();
        _key = string.Join(",", _parts).ToLowerInvariant();
    }

    public void Execute(PdfRenderContext ctx) {
        Resolve(ctx, string.Join(",", _parts));
        ctx.CurrentFontKey = _key;
    }

    public static PdfFont Resolve(PdfRenderContext ctx, string spec) {
        var parts = (spec ?? string.Empty)
            .Split(',')
            .Select(x => x.Trim())
            .ToArray();
        var key = string.Join(",", parts).ToLowerInvariant();

        return ctx.GetOrCreateFont(key, () => {
            var style = PdfFontStyle.Regular;

            if (parts.Length > 2) {
                style = parts[2].ToLowerInvariant() switch {
                    "italic" => PdfFontStyle.Italic,
                    "bold" => PdfFontStyle.Bold,
                    "bold_italic" => PdfFontStyle.Bold | PdfFontStyle.Italic,
                    "bold_underline" => PdfFontStyle.Bold | PdfFontStyle.Underline,
                    _ => style
                };
            }

            var size = parts.Length > 1
                ? PdfRenderContext.TryParseDouble(parts[1], 11D)
                : 11D;
            var name = parts.Length > 0 && !string.IsNullOrWhiteSpace(parts[0])
                ? parts[0]
                : "Arial";

            return ctx.Document.Fonts.Add(name, size, style);
        });
    }
}