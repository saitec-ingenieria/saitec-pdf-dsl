// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Images;
using Saitec.Pdf.Serialization;

namespace Saitec.Pdf.Core;

internal static class PdfWriter {
    public static void Write(PdfDocument document, Stream stream) {
        var objects = new List<PdfDictionary>();
        var catalog = new PdfDictionary();
        var pages = new PdfDictionary();
        objects.Add(catalog);
        objects.Add(pages);

        var allFonts = new List<PdfFont>();
        var allImages = new List<PdfImage>();
        foreach (var page in document.Pages) {
            page.Canvas.Collect(allFonts, allImages);
        }

        var fontDictionaries = new Dictionary<string, PdfDictionary>();
        var fontNames = new Dictionary<string, string>();
        foreach (var font in allFonts) {
            if (fontNames.ContainsKey(font.BaseFontName)) {
                font.ResourceName = fontNames[font.BaseFontName];
                continue;
            }

            var resourceName = "F" + (fontNames.Count + 1);
            fontNames.Add(font.BaseFontName, resourceName);
            font.ResourceName = resourceName;

            var fontDictionary = new PdfDictionary();
            fontDictionary.SetName("Type", "Font");
            fontDictionary.SetName("Subtype", "Type1");
            fontDictionary.SetName("BaseFont", font.BaseFontName);
            fontDictionary.SetName("Encoding", "WinAnsiEncoding");
            fontDictionaries.Add(font.BaseFontName, fontDictionary);
            objects.Add(fontDictionary);
        }

        var imageDictionaries = new Dictionary<PdfImage, PdfStream>();
        var seenImages = new HashSet<PdfImage>();
        foreach (var image in allImages) {
            if (!seenImages.Add(image)) {
                continue;
            }

            image.ResourceName = "Im" + seenImages.Count;
            var imageStream = new PdfStream(image.Data);
            imageStream.SetName("Type", "XObject");
            imageStream.SetName("Subtype", "Image");
            imageStream.SetNumber("Width", image.Width);
            imageStream.SetNumber("Height", image.Height);
            imageStream.SetName("ColorSpace", image.ColorSpace);
            imageStream.SetNumber("BitsPerComponent", 8);
            if (!string.IsNullOrEmpty(image.Filter)) {
                imageStream.SetName("Filter", image.Filter);
            }

            imageDictionaries.Add(image, imageStream);
            objects.Add(imageStream);
        }

        var pageDictionaries = new List<PdfDictionary>();
        foreach (var page in document.Pages) {
            var pageFonts = new List<PdfFont>();
            var pageImages = new List<PdfImage>();
            page.Canvas.Collect(pageFonts, pageImages);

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

            PdfDictionary? resources = null;
            if (pageFonts.Count > 0) {
                var fonts = new PdfDictionary();
                var added = new HashSet<string>();
                foreach (var font in pageFonts) {
                    if (!added.Add(font.ResourceName)) {
                        continue;
                    }

                    fonts.SetReference(font.ResourceName, fontDictionaries[font.BaseFontName]);
                }

                resources = new PdfDictionary();
                resources.SetDictionary("Font", fonts);
            }

            if (pageImages.Count > 0) {
                var xObjects = new PdfDictionary();
                var added = new HashSet<PdfImage>();
                foreach (var image in pageImages) {
                    if (!added.Add(image)) {
                        continue;
                    }

                    xObjects.SetReference(image.ResourceName, imageDictionaries[image]);
                }

                resources ??= new PdfDictionary();
                resources.SetDictionary("XObject", xObjects);
            }

            if (resources != null) {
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
