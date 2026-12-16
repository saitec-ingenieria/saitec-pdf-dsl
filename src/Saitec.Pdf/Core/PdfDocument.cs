// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using Saitec.Pdf.Fonts;

namespace Saitec.Pdf.Core;

public sealed class PdfDocument : IDisposable {
    private readonly List<PdfPage> _pages = new();
    private bool _disposed;

    public PdfFontCollection Fonts { get; } = new();

    public int PageCount => _pages.Count;

    public PdfPage AddPage(PageSize size) {
        ThrowIfDisposed();
        if (size.Width <= 0 || size.Height <= 0 || double.IsNaN(size.Width) || double.IsNaN(size.Height)) {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        var page = new PdfPage(size);
        _pages.Add(page);
        return page;
    }

    public void Save(string path) {
        if (path == null) {
            throw new ArgumentNullException(nameof(path));
        }

        ThrowIfDisposed();
        using var stream = File.Create(path);
        Save(stream);
    }

    public void Save(Stream stream) {
        if (stream == null) {
            throw new ArgumentNullException(nameof(stream));
        }

        ThrowIfDisposed();
        PdfWriter.Write(this, stream);
    }

    public void Dispose() {
        _disposed = true;
    }

    internal IReadOnlyList<PdfPage> Pages => _pages;

    private void ThrowIfDisposed() {
        if (_disposed) {
            throw new ObjectDisposedException(nameof(PdfDocument));
        }
    }
}
