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
        ctx.GetOrCreateFont(_key, () => {
            var style = PdfFontStyle.Regular;

            if (_parts.Length > 2)
            {
                style = _parts[2].ToLowerInvariant() switch
                {
                    "italic" => PdfFontStyle.Italic,
                    "bold" => PdfFontStyle.Bold,
                    "bold_italic" => PdfFontStyle.Bold | PdfFontStyle.Italic,
                    "bold_underline" => PdfFontStyle.Bold | PdfFontStyle.Underline,
                    _ => style
                };
            }

            var size = _parts.Length > 1
                ? PdfRenderContext.TryParseDouble(_parts[1], 11D)
                : 11D;
            var name = _parts.Length > 0 && !string.IsNullOrWhiteSpace(_parts[0])
                ? _parts[0]
                : "Arial";

            return ctx.Document.Fonts.Add(name, size, style);
        });

        ctx.CurrentFontKey = _key;
    }
}