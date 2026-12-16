// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

using Saitec.PdfDsl.Core;
using Saitec.PdfDsl.TableModel;

namespace Saitec.PdfDsl.Rendering;

public sealed class PdfRenderContext {
    public const double FactorX = 0.74;
    public const double FactorY = 0.74;

    public PdfRenderContext(PdfJobConfig config) {
        Config = config;
        Document = new PdfDocument {
            Info = { Title = "Generado por SAITEC-PDF-GENERATOR" }
        };

        Fonts = new Dictionary<string, XFont>(StringComparer.OrdinalIgnoreCase);
        GraphicsPerPage = [];
        //FooterTemplate = config.FooterTemplate;

        // default font
        const string defaultKey = "arial,11,bold";
        Fonts[defaultKey] = new XFont("Arial", 11, XFontStyleEx.Regular);
        CurrentFontKey = defaultKey;

        CreatePage(); // first page
    }

    public PdfJobConfig Config { get; }
    public PdfDocument Document { get; }
    public PdfPage CurrentPage { get; private set; } = null!;
    public XGraphics Gfx { get; private set; } = null!;
    public List<XGraphics> GraphicsPerPage { get; }
    public Dictionary<string, XFont> Fonts { get; }
    public string CurrentFontKey { get; set; }
    public double Y { get; set; }
    public int CurrentPageIndex { get; private set; }
    public int TotalPages { get; internal set; }
    
    public TableObject? CurrentTable { get; set; }

    //public List<string> FooterTemplate { get; }

    public XFont CurrentFont => Fonts[CurrentFontKey];

    public XFont GetOrCreateFont(string key, Func<XFont> factory) {
        if (Fonts.TryGetValue(key, out var font)) {
            return font;
        }
        font = factory();
        Fonts[key] = font;
        return font;
    }

    public void SwitchToPage(int pageIndex) {
        if (pageIndex < 0 || pageIndex >= Document.PageCount) {
            throw new ArgumentOutOfRangeException(nameof(pageIndex));
        }

        CurrentPageIndex = pageIndex;
        CurrentPage = Document.Pages[pageIndex];
        Gfx = GraphicsPerPage[pageIndex];

        // You can decide initial Y for footer here;
        // often you start from 0 and footer commands use BOTTOM-x tokens.
        Y = 0;
    }

    public PdfPage CreatePage(bool? forceLandscape = null) {
        var page = Document.AddPage();

        if (Config is { PageWidthCm: > 0, PageHeightCm: > 0 }) {
            page.Width = XUnit.FromCentimeter(Config.PageWidthCm);
            page.Height = XUnit.FromCentimeter(Config.PageHeightCm);
        } else {
            page.Size = PdfSharp.PageSize.Letter;
        }

        if (forceLandscape ?? Config.IsLandscape) {
            page.Orientation = PdfSharp.PageOrientation.Landscape;
        }

        CurrentPage = page;
        Gfx = XGraphics.FromPdfPage(page);
        GraphicsPerPage.Add(Gfx);
        Y = 0; // reset Y for new page

        return page;
    }

    public bool IsValidHeight(double y) =>
        Gfx.PageSize.Height - Config.MarginBottom > y;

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

    public XBrush ResolveBrush(string? name, XBrush @default) {
        if (string.IsNullOrWhiteSpace(name)) {
            return @default;
        }

        if (name.StartsWith("RGB:", StringComparison.OrdinalIgnoreCase)) {
            var rgbPart = name[4..];
            var components = rgbPart
                .Split(';', StringSplitOptions.RemoveEmptyEntries);

            if (components.Length != 3
                || !int.TryParse(components[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var r)
                || !int.TryParse(components[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var g)
                || !int.TryParse(components[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var b)) {
                return @default;
            }
            
            // Clamp 0–255 just in case
            r = Math.Clamp(r, 0, 255);
            g = Math.Clamp(g, 0, 255);
            b = Math.Clamp(b, 0, 255);

            var color = XColor.FromArgb(r, g, b);
            return new XSolidBrush(color);
        }
        
        var prop = typeof(XBrushes)
            .GetProperties()
            .FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

        return prop?.GetValue(null) as XBrush ?? @default;
    }

    public XPen ResolvePen(string? name, XPen @default) {
        if (string.IsNullOrWhiteSpace(name)) return @default;

        var prop = typeof(XPens)
            .GetProperties()
            .FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));

        return prop?.GetValue(null) as XPen ?? @default;
    }
}