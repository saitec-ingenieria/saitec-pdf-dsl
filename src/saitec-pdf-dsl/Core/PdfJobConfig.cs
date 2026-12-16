// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using Saitec.PdfDsl.Commands.Common;

namespace Saitec.PdfDsl.Core;

public sealed class PdfJobConfig {
    public bool IsLandscape { get; set; }
    public int PageWidthCm { get; set; }       // 0 = default
    public int PageHeightCm { get; set; }      // 0 = default
    public int MarginTop { get; set; }
    public int MarginBottom { get; set; }
    public float ImageResizeFactor { get; set; } = 1.0f;
    public bool AddFooter { get; set; }
    public List<IPdfCommand> FooterCommands { get; } = [];

    [Obsolete("A eliminar en una próxima versión.   Se debe usar método asíncrono en memoria")]
    public string? FileName { get; set; }
}