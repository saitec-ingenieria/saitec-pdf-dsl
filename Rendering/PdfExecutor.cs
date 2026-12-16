// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.PdfDsl.Core;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Saitec.PdfDsl.Rendering;

public static class PdfExecutor {
    public static async Task<byte[]> ExecuteAsync(PdfDocumentPlan plan, string? outputFileName, CancellationToken ct) {
        var ctx = new PdfRenderContext(plan.Config);

        // run all commands
        foreach (var cmd in plan.Commands) {
            cmd.Execute(ctx);
        }

        // footers
        if (plan.Config is { AddFooter: true, FooterCommands.Count: > 0 }) {
            addFooters(ctx);
        }

        if (!string.IsNullOrWhiteSpace(outputFileName))
        {
            await ctx.Document.SaveAsync(outputFileName);
            return await File.ReadAllBytesAsync(outputFileName, ct);
        }

        using var ms = new MemoryStream();
        await ctx.Document.SaveAsync(ms);
        return ms.ToArray();
    }

    private static void addFooters(PdfRenderContext ctx) {
        var doc = ctx.Document;
        var totalPages = doc.PageCount;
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