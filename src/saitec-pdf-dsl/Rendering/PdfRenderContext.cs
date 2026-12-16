// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using Saitec.Pdf.Core;
using Saitec.Pdf.Fonts;
using Saitec.Pdf.Graphics;
using Saitec.PdfDsl.Core;
using Saitec.PdfDsl.TableModel;

namespace Saitec.PdfDsl.Rendering;

public sealed class PdfRenderContext {
    public const double FactorX = 0.74;
    public const double FactorY = 0.74;

    private readonly List<PdfPage> _pages = new();

    public PdfRenderContext(PdfJobConfig config) {
        Config = config;
        Document = new PdfDocument();
        Fonts = new Dictionary<string, PdfFont>(StringComparer.OrdinalIgnoreCase);

        const string defaultKey = "arial,11,bold";
        Fonts[defaultKey] = Document.Fonts.Add("Arial", 11, PdfFontStyle.Regular);
        CurrentFontKey = defaultKey;

        CreatePage();
    }

    public PdfJobConfig Config { get; }
    public PdfDocument Document { get; }
    public PdfPage CurrentPage { get; private set; } = null!;
    public PdfCanvas Canvas { get; private set; } = null!;
    public Dictionary<string, PdfFont> Fonts { get; }
    public string CurrentFontKey { get; set; }
    public double Y { get; set; }
    public int CurrentPageIndex { get; private set; }
    public int TotalPages { get; internal set; }

    public TableObject? CurrentTable { get; set; }

    public PdfFont CurrentFont => Fonts[CurrentFontKey];

    public PdfFont GetOrCreateFont(string key, Func<PdfFont> factory) {
        if (Fonts.TryGetValue(key, out var font)) {
            return font;
        }

        font = factory();
        Fonts[key] = font;
        return font;
    }

    public void SwitchToPage(int pageIndex) {
        if (pageIndex < 0 || pageIndex >= _pages.Count) {
            throw new ArgumentOutOfRangeException(nameof(pageIndex));
        }

        CurrentPageIndex = pageIndex;
        CurrentPage = _pages[pageIndex];
        Canvas = CurrentPage.Canvas;
        Y = 0;
    }

    public PdfPage CreatePage(bool? forceLandscape = null) {
        var size = Config is { PageWidthCm: > 0, PageHeightCm: > 0 }
            ? PageSize.FromCentimeters(Config.PageWidthCm, Config.PageHeightCm)
            : PageSize.Letter;

        if (forceLandscape ?? Config.IsLandscape) {
            size = size.Landscape();
        }

        var page = Document.AddPage(size);
        _pages.Add(page);
        CurrentPage = page;
        Canvas = page.Canvas;
        Y = 0;
        return page;
    }

    public bool IsValidHeight(double y) =>
        CurrentPage.Size.Height - Config.MarginBottom > y;

    public static double TryParseDouble(string s, double def = 0) =>
        double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : def;

    public double NextY(string? strY) {
        strY = (strY ?? string.Empty).Trim();
        if (strY.StartsWith("+", StringComparison.Ordinal)) {
            Y += FactorY * TryParseDouble(strY[1..]);
            return Y;
        }

        Y = FactorY * TryParseDouble(strY);
        return Y;
    }

    public PdfColor ResolveBrush(string? name, PdfColor fallback) {
        if (string.IsNullOrWhiteSpace(name)) {
            return fallback;
        }

        return Colors.TryParse(name, out var color) ? color : fallback;
    }

    public PdfColor ResolvePen(string? name, PdfColor fallback) {
        if (string.IsNullOrWhiteSpace(name)) {
            return fallback;
        }

        return Colors.TryParse(name, out var color) ? color : fallback;
    }
}
