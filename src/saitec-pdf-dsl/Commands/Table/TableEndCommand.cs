// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableEndCommand : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        if (ctx.CurrentTable == null) return;

        var table = ctx.CurrentTable;
        var printCtx = new PdfPrintContext(
            ctx.CurrentPage,
            ctx.Gfx,
            ctx.CurrentFont,
            () => {
                var page = ctx.CreatePage();
                return (page, ctx.Gfx, ctx.Config.MarginTop);
            },
            ctx.IsValidHeight
        );

        ctx.Y = table.Print(printCtx);
        ctx.CurrentTable = null;
    }
}