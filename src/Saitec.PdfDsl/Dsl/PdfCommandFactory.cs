// Saitec.PdfDsl
// Copyright (c) 2025 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Saitec.PdfDsl.Commands.Common;
using Saitec.PdfDsl.Commands.Drawing;
using Saitec.PdfDsl.Commands.Page;
using Saitec.PdfDsl.Commands.Table;
using Saitec.PdfDsl.Commands.Text;
using Saitec.PdfDsl.Core;

namespace Saitec.PdfDsl.Dsl;

public delegate IPdfCommand PdfCommandCtor(string args, PdfJobConfig config);

public static class PdfCommandFactory {
    private static readonly Dictionary<string, PdfCommandCtor> Registry =
        new(StringComparer.OrdinalIgnoreCase) {
            // Page/Layout
            ["FONT"]              = (args, _) => new FontCommand(args),
            ["SETY"]              = (args, _) => new SetYCommand(args),
            ["ADDY"]              = (args, _) => new AddYCommand(args),
            ["PAGEEND"]           = (_, _) => new PageEndCommand(),
            ["LANDSCAPEPAGEEND"]  = (_, _) => new LandscapePageEndCommand(),

            // Text
            ["TXT"]       = (args, _) => new TxtCommand(args),
            ["RIGHTTXT"]  = (args, _) => new RightTxtCommand(args),
            ["CENTERTXT"] = (args, _) => new CenterTxtCommand(args),
            ["BLOCKTXT"]  = (args, _) => new BlockTxtCommand(args),

            // Drawing
            ["LINE"]   = (args, _) => new LineCommand(args),
            ["BOX"]    = (args, _) => new BoxCommand(args),
            ["SQUARE"] = (args, _) => new SquareCommand(args),
            ["IMG"]    = (args, _) => new ImageCommand(args),
            ["B64IMG"] = (args, _) => new B64ImgCommand(args),

            // Table
            ["TBL-START"]   = (args, _) => new TableStartCommand(args),
            ["TBL-SETUP"]   = (args, _) => new TableSetupCommand(args),
            ["TBL-CAPTION"] = (args, _) => new TableCaptionCommand(args),
            ["TBL-PADDING"] = (args, _) => new TablePaddingCommand(args),
            ["TBL-HEADER-START"] = (_, _) => new TableHeaderStartCommand(),
            ["TBL-HEADER-END"]   = (_, _) => new TableHeaderEndCommand(),
            ["CELL"]        = (args, _) => new TableCellCommand(args),
            ["CELL-STYLE"]  = (args, _) => new TableCellStyleCommand(args),
            ["CELL-SUB"]    = (args, _) => new TableCellSubCommand(args),
            ["TBL-END"]     = (_, _) => new TableEndCommand()
        };

    [PublicAPI]
    public static void Register(string token, PdfCommandCtor ctor) {
        if (string.IsNullOrWhiteSpace(token)) {
            throw new ArgumentException("Token cannot be null or empty.", nameof(token));
        }

        Registry[token] = ctor ?? throw new ArgumentNullException(nameof(ctor));
    }

    public static IPdfCommand? Create(string line, PdfJobConfig config) {
        if (string.IsNullOrWhiteSpace(line)) return null;

        var (token, args) = splitTokenAndArgs(line);
        if (token is null) return null;

        return Registry.TryGetValue(token, out var ctor)
            ? ctor(args, config)
            : null;
    }

    private static (string? token, string args) splitTokenAndArgs(string line) {
        var span = line.AsSpan().TrimStart();

        if (span.Length == 0) {
            return (null, string.Empty);
        }

        var i = 0;
        while (i < span.Length && (char.IsLetterOrDigit(span[i]) || span[i] == '-')) {
            i++;
        }

        if (i == 0) {
            return (null, string.Empty);
        }

        var token = span[..i].ToString();

        var argsSpan = i < span.Length
            ? span[i..].TrimStart([' ', '\t', ':'])
            : ReadOnlySpan<char>.Empty;

        var args = argsSpan.ToString();
        return (token, args);
    }
}