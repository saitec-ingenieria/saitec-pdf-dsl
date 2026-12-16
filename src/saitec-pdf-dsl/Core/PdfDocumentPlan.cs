// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using Saitec.PdfDsl.Commands.Common;

namespace Saitec.PdfDsl.Core;

/// <summary>
/// What the parser produces: config + commands to execute.
/// </summary>
public sealed class PdfDocumentPlan {
    public PdfJobConfig Config { get; set; } = new();
    public List<IPdfCommand> Commands { get; } = [];
}