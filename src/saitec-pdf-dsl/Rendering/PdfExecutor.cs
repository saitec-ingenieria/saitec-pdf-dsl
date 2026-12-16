// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.PdfDsl.Core;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Saitec.PdfDsl.Rendering;

public static class PdfExecutor {
    public static string Execute(PdfDocumentPlan plan)
    {
        var ctx = new PdfRenderContext(plan.Config);

        // run all commands
        foreach (var cmd in plan.Commands)
        {
            cmd.Execute(ctx);
        }

        // footers
        if (plan.Config is { AddFooter: true, FooterCommands.Count: > 0 })
        {
            addFooters(ctx);
        }

        // file name
        var fileName = plan.Config.FileName;
        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = Path.Combine(AppContext.BaseDirectory, $"file_{DateTime.Now:yyMMddHHmmssfff}_{Guid.NewGuid():n}.pdf");
        }

        try
        {
            ctx.Document.Save(fileName);
        }
        catch
        {
            var alt = fileName.Replace(".pdf", $"{Guid.NewGuid():n}_.pdf", StringComparison.OrdinalIgnoreCase);
            ctx.Document.Save(alt);
            fileName = alt;
        }
        finally
        {
            ctx.Document.Dispose();
        }

        return fileName;
    }

    public static async Task<byte[]> ExecuteAsync(PdfDocumentPlan plan, CancellationToken ct)
    {
        var ctx = new PdfRenderContext(plan.Config);

        // run all commands
        foreach (var cmd in plan.Commands)
        {
            cmd.Execute(ctx);
        }

        // footers
        if (plan.Config is { AddFooter: true, FooterCommands.Count: > 0 })
        {
            addFooters(ctx);
        }

        ct.ThrowIfCancellationRequested();
        var fileName = plan.Config.FileName ?? "";
        try {
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                ctx.Document.Save(fileName);
                return await File.ReadAllBytesAsync(fileName, ct);
            }

            using var ms = new MemoryStream();
            ctx.Document.Save(ms);
            return ms.ToArray();
        } finally {
            ctx.Document.Dispose();
        }
    }

    private static void addFooters(PdfRenderContext ctx) {
        var totalPages = ctx.Document.PageCount;
        //var templates = ctx.FooterTemplate;
        var footerCommands = ctx.Config.FooterCommands;

        if (totalPages == 0 || footerCommands.Count == 0) {
            return;
        }

        ctx.TotalPages = totalPages;

        for (var i = 0; i < totalPages; i++) {
            ctx.SwitchToPage(i);

            foreach (var cmd in footerCommands) {
                cmd.Execute(ctx);
            }
        }
    }
}