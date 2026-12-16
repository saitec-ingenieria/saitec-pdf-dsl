// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Saitec.Pdf.Core;
using Saitec.Pdf.Graphics;

namespace Saitec.Pdf.Tests;

public class PdfDocumentTests {
    [Fact]
    public void Save_SampleDocument_WritesPdfWithTextLineAndRectangle() {
        var filePath = Path.Combine(Path.GetTempPath(), $"saitec-pdf-{Guid.NewGuid():n}.pdf");

        try {
            using (var document = new PdfDocument()) {
                var page = document.AddPage(PageSize.Letter);
                var canvas = page.Canvas;
                var font = document.Fonts.Add("Arial.ttf", 12);

                canvas.DrawText("SAITEC Ingeniería S.A.S.", font, 50, 50);
                canvas.DrawLine(50, 75, 550, 75, Colors.Black);
                canvas.DrawRectangle(50, 100, 500, 200);

                document.Save(filePath);
            }

            var text = Encoding.Latin1.GetString(File.ReadAllBytes(filePath));

            Assert.StartsWith("%PDF-1.4\n", text);
            Assert.Contains("%%EOF", text);
            Assert.Contains("/Type /Catalog", text);
            Assert.Contains("/BaseFont /Helvetica", text);
            Assert.Contains("/Encoding /WinAnsiEncoding", text);
            Assert.Contains("(SAITEC Ingenier\\355a S.A.S.) Tj", text);
            Assert.Contains("1 0 0 1 50 742 Tm", text);
            Assert.Contains("50 717 m", text);
            Assert.Contains("550 717 l", text);
            Assert.Contains("50 492 500 200 re", text);
            Assert.Contains("/Root 1 0 R", text);

            const string marker = "startxref\n";
            var markerAt = text.LastIndexOf(marker, StringComparison.Ordinal);
            Assert.True(markerAt >= 0);
            var numberStart = markerAt + marker.Length;
            var numberEnd = text.IndexOf('\n', numberStart);
            var xrefOffset = int.Parse(
                text.Substring(numberStart, numberEnd - numberStart),
                CultureInfo.InvariantCulture);
            Assert.Equal("xref\n", text.Substring(xrefOffset, 5));
        } finally {
            if (File.Exists(filePath)) {
                File.Delete(filePath);
            }
        }
    }
}
