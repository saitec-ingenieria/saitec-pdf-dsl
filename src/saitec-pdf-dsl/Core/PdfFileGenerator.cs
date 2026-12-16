// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using JetBrains.Annotations;
using Saitec.PdfDsl.Dsl;
using Saitec.PdfDsl.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Saitec.PdfDsl.Core;

public record PdfFileGeneratorOptions {
    public string? LogPath { get; set; }
    public string? RootImagesPath { get; set; }
    public string? OutputFileName { get; set; }
};

[PublicAPI]
public class PdfFileGenerator {
    private readonly PdfFileGeneratorOptions? _options;

    public PdfFileGenerator(PdfFileGeneratorOptions? options = null) {
        _options = options;
    }

    public PdfFileGenerator(string basePath) {
        _options = new PdfFileGeneratorOptions{
            OutputFileName = null,
            LogPath = Path.Combine(basePath, "tmp"),
            RootImagesPath = Path.Combine(basePath, "images")
        };
    }

    public string? GeneratePdf(List<string> contentList)
    {
        try
        {
            var plan = PdfDslParser.Parse(contentList, _options?.RootImagesPath, _options?.OutputFileName);
            return PdfExecutor.Execute(plan);
        }
        catch (Exception ex)
        {
            logPdfGenerationError(ex, contentList);
            return null;
        }
    }


    public async Task<byte[]?> GeneratePdfAsync(List<string> contentList, CancellationToken ct) {
        try {
            var plan = PdfDslParser.Parse(contentList, _options?.RootImagesPath, _options?.OutputFileName);
            return await PdfExecutor.ExecuteAsync(plan, ct);
        } catch (Exception ex) {
            logPdfGenerationError(ex, contentList);
            return null;
        }
    }

    private void logPdfGenerationError(Exception ex, IEnumerable<string> contentList) {
        if (string.IsNullOrWhiteSpace(_options?.LogPath)) {
            return;
        }

        var tmpDir = Path.Combine(_options?.LogPath ?? Path.GetTempPath(), "tmp");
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