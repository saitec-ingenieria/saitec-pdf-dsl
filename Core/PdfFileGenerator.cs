// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using Saitec.PdfDsl.Dsl;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Core;

[PublicAPI]
public class PdfFileGenerator {
    private readonly string _basePath;

    public PdfFileGenerator(string basePath) {
        _basePath = basePath;
        Directory.CreateDirectory(_basePath);
    }

    public string? GeneratePdf(List<string> contentList) {
        try {
            var plan = PdfDslParser.Parse(contentList, _basePath);
            return PdfExecutor.Execute(plan);
        } catch (Exception ex) {
            logPdfGenerationError(ex, contentList);
            return null;
        }
    }

    private void logPdfGenerationError(Exception ex, IEnumerable<string> contentList) {

        var tmpDir = Path.Combine(_basePath, "tmp");
        Directory.CreateDirectory(tmpDir); 
        var filePath = Path.Combine(tmpDir, $"ERROR_PDF_GENERATOR_{DateTime.Now:yyMMddHHmmssfff}_{Guid.NewGuid():n}.txt");
        try {
            File.WriteAllLines(filePath, 
                [
                    ex.Message,
                    ex.StackTrace ?? "",
                    "-----------------------------------------------",
                    string.Join("\n", contentList)
                ]);
        } catch { 
            // no hacer nada
        }
    }
}