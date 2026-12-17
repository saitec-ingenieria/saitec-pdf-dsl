// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Saitec.PdfDsl.Core;

namespace Saitec.PdfDsl.Tests;

public class PdfFileGeneratorTests {
    [Fact]
    public async Task GeneratePdfAsync_WithoutOptions_ReturnsBasicPdf() {
        var generator = new PdfFileGenerator();

        var dslLines = new List<string> {
            "SETTING:PAGESIZE:21,29.7",
            "TXT 10,10,Hello from Saitec.PdfDsl",
            "LINE 10,20,200,20",
            "TBL-START:10,30,2,2;40,80,40",
            "TBL-HEADER-START",
            "CELL:START:1:RGB:220,220,220;ID",
            "CELL:START:2:RGB:220,220,220;Description",
            "TBL-HEADER-END",
            "CELL:1",
            "CELL:Item A",
            "CELL:10",
            "TBL-END",
            "LINE 20,800,[y],[y]"
        };

        var pdfBytes = await generator.GeneratePdfAsync(dslLines, CancellationToken.None);

        var filePath = Path.Combine(Path.GetTempPath(), $"saitec-pdf-{Guid.NewGuid():n}.pdf");
        await File.WriteAllBytesAsync(filePath, pdfBytes ?? []);

        Assert.NotNull(pdfBytes);
        Assert.True(pdfBytes!.Length >= 4);
        Assert.Equal((byte)'%', pdfBytes[0]);
        Assert.Equal((byte)'P', pdfBytes[1]);
        Assert.Equal((byte)'D', pdfBytes[2]);
        Assert.Equal((byte)'F', pdfBytes[3]);
    }

    [Fact]
    public async Task GeneratePdfAsync_CellSub_IncludesMainAndSecondaryText() {
        var generator = new PdfFileGenerator();
        var dslLines = new List<string> {
            "TBL-START:10,30,2,2;200,40",
            "CELL:Camisa azul",
            "CELL-SUB:Arial,8,italic;REF-1042",
            "CELL:2",
            "TBL-END"
        };

        var pdfBytes = await generator.GeneratePdfAsync(dslLines, CancellationToken.None);
        var filePath = Path.Combine(Path.GetTempPath(), $"saitec-pdf-{Guid.NewGuid():n}.pdf");
        await File.WriteAllBytesAsync(filePath, pdfBytes ?? []);

        Assert.NotNull(pdfBytes);
        var text = Encoding.Latin1.GetString(pdfBytes!);
        Assert.Contains("(Camisa azul) Tj", text);
        Assert.Contains("(REF-1042) Tj", text);
        Assert.Contains("/BaseFont /Helvetica-Oblique", text);
    }

    [Fact]
    public async Task GeneratePdfAsync_If_KeepsTrueBodyAndDropsFalseBody() {
        var generator = new PdfFileGenerator();
        var dslLines = new List<string> {
            "IF:TRUE",
            "TXT:10,10,Shown line",
            "IF:FALSE",
            "TXT:10,20,Nested hidden",
            "IF-END",
            "TXT:10,30,Still shown",
            "IF-END",
            "if:false",
            "TXT:10,40,Hidden line",
            "if-end",
            "TXT:10,50,After block"
        };

        var pdfBytes = await generator.GeneratePdfAsync(dslLines, CancellationToken.None);

        Assert.NotNull(pdfBytes);
        var text = Encoding.Latin1.GetString(pdfBytes!);
        Assert.Contains("(Shown line) Tj", text);
        Assert.Contains("(Still shown) Tj", text);
        Assert.Contains("(After block) Tj", text);
        Assert.DoesNotContain("Nested hidden", text);
        Assert.DoesNotContain("Hidden line", text);
    }

    [Fact]
    public async Task GeneratePdfAsync_B64Img_EmbedsPng() {
        const string pngBase64 =
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==";
        var generator = new PdfFileGenerator();
        var dslLines = new List<string> {
            $"B64IMG:10,20,30,40,PNG,{pngBase64}"
        };

        var pdfBytes = await generator.GeneratePdfAsync(dslLines, CancellationToken.None);

        Assert.NotNull(pdfBytes);
        var text = Encoding.Latin1.GetString(pdfBytes!);
        Assert.Contains("/Subtype /Image", text);
        Assert.Contains("/ColorSpace /DeviceRGB", text);
        Assert.DoesNotContain("Error imagen", text);
    }

    [Fact]
    public async Task GeneratePdfAsync_TableStyle_AppliesBorderAndCellStyle() {
        var generator = new PdfFileGenerator();
        var dslLines = new List<string> {
            "TBL-START:10,30,2,2;200,40",
            "TBL-SETUP:BORDER-WIDTH:2",
            "TBL-SETUP:BORDER-COLOR:Red",
            "CELL-STYLE:FONT:Arial,11,bold",
            "CELL-STYLE:FG-COLOR:Red",
            "CELL-STYLE:BG-COLOR:RGB:220,220,220",
            "CELL:Styled",
            "TBL-END"
        };

        var pdfBytes = await generator.GeneratePdfAsync(dslLines, CancellationToken.None);

        Assert.NotNull(pdfBytes);
        var text = Encoding.Latin1.GetString(pdfBytes!);
        Assert.Contains("(Styled) Tj", text);
        Assert.Contains("2 w\n", text);
        Assert.Contains("1 0 0 RG\n", text);
        Assert.Contains("1 0 0 rg\n", text);
        Assert.Contains("0.863 0.863 0.863 rg\n", text);
        Assert.Contains("/BaseFont /Helvetica-Bold", text);
    }
}
