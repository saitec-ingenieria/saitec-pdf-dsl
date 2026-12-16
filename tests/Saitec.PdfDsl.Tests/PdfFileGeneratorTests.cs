// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PdfSharp;
using PdfSharp.Fonts;
using Saitec.PdfDsl.Core;

namespace Saitec.PdfDsl.Tests;

public class PdfFileGeneratorTests {
    static PdfFileGeneratorTests() {
        // PDFsharp 6.5 throws unless an AGPL or commercial license is loaded first.
        PdfSharpLicense.SetAgplLicense();
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
    }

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
            "TBL-END"
        };

        var pdfBytes = await generator.GeneratePdfAsync(dslLines, CancellationToken.None);

        Assert.NotNull(pdfBytes);
        Assert.True(pdfBytes!.Length >= 4);
        Assert.Equal((byte)'%', pdfBytes[0]);
        Assert.Equal((byte)'P', pdfBytes[1]);
        Assert.Equal((byte)'D', pdfBytes[2]);
        Assert.Equal((byte)'F', pdfBytes[3]);
    }
}
