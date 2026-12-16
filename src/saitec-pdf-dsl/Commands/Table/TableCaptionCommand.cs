// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Rendering;

namespace Saitec.PdfDsl.Commands.Table;

public sealed class TableCaptionCommand(string caption) : IPdfCommand {
    public void Execute(PdfRenderContext ctx) {
        ctx.CurrentTable?.AddCaption(caption, ctx.CurrentFont);
    }
}