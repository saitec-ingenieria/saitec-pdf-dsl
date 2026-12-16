// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Saitec.Pdf.Serialization;

namespace Saitec.Pdf.Core;

internal static class PdfWriter {
    public static void Write(PdfDocument document, Stream stream) {
        var objects = new List<PdfDictionary>();
        var catalog = new PdfDictionary();
        var pages = new PdfDictionary();
        objects.Add(catalog);
        objects.Add(pages);

        PdfDictionary? font = null;
        foreach (var page in document.Pages) {
            if (!page.Canvas.HasText) {
                continue;
            }

            font = new PdfDictionary();
            font.SetName("Type", "Font");
            font.SetName("Subtype", "Type1");
            font.SetName("BaseFont", "Helvetica");
            font.SetName("Encoding", "WinAnsiEncoding");
            objects.Add(font);
            break;
        }

        var pageDictionaries = new List<PdfDictionary>();
        foreach (var page in document.Pages) {
            var pageDictionary = new PdfDictionary();
            var content = new PdfStream(page.Canvas.BuildContent(page.Size));
            objects.Add(pageDictionary);
            objects.Add(content);
            pageDictionaries.Add(pageDictionary);

            pageDictionary.SetName("Type", "Page");
            pageDictionary.SetReference("Parent", pages);
            pageDictionary.SetLiteral(
                "MediaBox",
                "[0 0 " + PdfNumbers.Format(page.Size.Width) + " " + PdfNumbers.Format(page.Size.Height) + "]");
            pageDictionary.SetReference("Contents", content);

            if (font != null && page.Canvas.HasText) {
                var fonts = new PdfDictionary();
                fonts.SetReference("F1", font);
                var resources = new PdfDictionary();
                resources.SetDictionary("Font", fonts);
                pageDictionary.SetDictionary("Resources", resources);
            }
        }

        pages.SetName("Type", "Pages");
        pages.SetReferences("Kids", pageDictionaries);
        pages.SetNumber("Count", pageDictionaries.Count);
        catalog.SetName("Type", "Catalog");
        catalog.SetReference("Pages", pages);

        for (var i = 0; i < objects.Count; i++) {
            objects[i].ObjectNumber = i + 1;
        }

        var output = new PdfOutput(stream);
        output.Write("%PDF-1.4\n");
        output.Write(new byte[] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A });

        var crossReference = new PdfCrossReference();
        foreach (var obj in objects) {
            crossReference.Add(output.Position);
            obj.Write(output, indirect: true);
        }

        var crossReferenceOffset = output.Position;
        crossReference.Write(output);
        output.Write("trailer\n<< /Size ");
        output.Write(crossReference.Size.ToString(CultureInfo.InvariantCulture));
        output.Write(" /Root ");
        output.Write(catalog.ObjectNumber.ToString(CultureInfo.InvariantCulture));
        output.Write(" 0 R >>\n");
        output.Write("startxref\n");
        output.Write(crossReferenceOffset.ToString(CultureInfo.InvariantCulture));
        output.Write("\n%%EOF\n");
    }
}
