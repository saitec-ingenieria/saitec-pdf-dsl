// Saitec.Pdf
// Copyright (c) 2026 Saitec Ingeniería S.A.S., Colombia
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Saitec.Pdf.Core;

namespace Saitec.Pdf.Serialization;

public class PdfDictionary : PdfObject {
    private readonly List<Entry> _entries = new();

    internal void SetName(string key, string name) =>
        _entries.Add(new Entry(key, new NameValue(name)));

    internal void SetReference(string key, PdfObject target) =>
        _entries.Add(new Entry(key, new ReferenceValue(target)));

    internal void SetNumber(string key, int number) =>
        _entries.Add(new Entry(key, new LiteralValue(number.ToString(CultureInfo.InvariantCulture))));

    internal void SetLiteral(string key, string literal) =>
        _entries.Add(new Entry(key, new LiteralValue(literal)));

    internal void SetDictionary(string key, PdfDictionary dictionary) =>
        _entries.Add(new Entry(key, new DictionaryValue(dictionary)));

    internal void SetReferences(string key, IReadOnlyList<PdfDictionary> objects) =>
        _entries.Add(new Entry(key, new ReferenceArrayValue(objects)));

    internal void Write(PdfOutput output, bool indirect) {
        if (indirect) {
            output.Write(ObjectNumber.ToString(CultureInfo.InvariantCulture));
            output.Write(' ');
            output.Write(Generation.ToString(CultureInfo.InvariantCulture));
            output.Write(" obj\n");
        }

        output.Write("<<");
        foreach (var entry in _entries) {
            output.Write(" /");
            output.Write(entry.Key);
            output.Write(' ');
            entry.Value.Write(output);
        }

        output.Write(" >>");

        if (this is PdfStream stream) {
            output.Write("\nstream\n");
            output.Write(stream.Data);
            output.Write("\nendstream");
        }

        if (indirect) {
            output.Write("\nendobj\n");
        }
    }

    private readonly struct Entry {
        public Entry(string key, PdfValue value) {
            Key = key;
            Value = value;
        }

        public string Key { get; }

        public PdfValue Value { get; }
    }

    private abstract class PdfValue {
        public abstract void Write(PdfOutput output);
    }

    private sealed class NameValue : PdfValue {
        private readonly string _name;

        public NameValue(string name) {
            _name = name;
        }

        public override void Write(PdfOutput output) {
            output.Write('/');
            output.Write(_name);
        }
    }

    private sealed class LiteralValue : PdfValue {
        private readonly string _literal;

        public LiteralValue(string literal) {
            _literal = literal;
        }

        public override void Write(PdfOutput output) => output.Write(_literal);
    }

    private sealed class ReferenceValue : PdfValue {
        private readonly PdfObject _target;

        public ReferenceValue(PdfObject target) {
            _target = target;
        }

        public override void Write(PdfOutput output) {
            output.Write(_target.ObjectNumber.ToString(CultureInfo.InvariantCulture));
            output.Write(" 0 R");
        }
    }

    private sealed class DictionaryValue : PdfValue {
        private readonly PdfDictionary _dictionary;

        public DictionaryValue(PdfDictionary dictionary) {
            _dictionary = dictionary;
        }

        public override void Write(PdfOutput output) => _dictionary.Write(output, indirect: false);
    }

    private sealed class ReferenceArrayValue : PdfValue {
        private readonly IReadOnlyList<PdfDictionary> _objects;

        public ReferenceArrayValue(IReadOnlyList<PdfDictionary> objects) {
            _objects = objects;
        }

        public override void Write(PdfOutput output) {
            output.Write('[');
            for (var i = 0; i < _objects.Count; i++) {
                if (i > 0) {
                    output.Write(' ');
                }

                output.Write(_objects[i].ObjectNumber.ToString(CultureInfo.InvariantCulture));
                output.Write(" 0 R");
            }

            output.Write(']');
        }
    }
}

internal sealed class PdfOutput {
    private readonly Stream _stream;

    public PdfOutput(Stream stream) {
        _stream = stream;
    }

    public long Position { get; private set; }

    public void Write(string text) {
        var bytes = Encoding.ASCII.GetBytes(text);
        Write(bytes);
    }

    public void Write(char value) => Write(value.ToString());

    public void Write(byte[] bytes) {
        _stream.Write(bytes, 0, bytes.Length);
        Position += bytes.Length;
    }
}
