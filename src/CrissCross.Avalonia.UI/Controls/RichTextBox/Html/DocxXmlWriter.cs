// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using System.Xml;
using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Writes the elements of one conversion as UTF-8. A document keeps the XML of thousands of small elements, and a writer of its own
/// for each one costs far more than the element.
/// </summary>
internal sealed class DocxXmlWriter : IDisposable
{
    /// <summary>The bytes of the element written last.</summary>
    private readonly MemoryStream _bytes = new();

    /// <summary>The writer, which takes one element after another because it writes fragments.</summary>
    private readonly XmlWriter _writer;

    /// <summary>Initializes a new instance of the <see cref="DocxXmlWriter"/> class.</summary>
    internal DocxXmlWriter() => _writer = XmlWriter.Create(
        _bytes,
        new XmlWriterSettings { ConformanceLevel = ConformanceLevel.Fragment, OmitXmlDeclaration = true, Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false) });

    /// <inheritdoc/>
    public void Dispose()
    {
        _writer.Dispose();
        _bytes.Dispose();
    }

    /// <summary>Writes an element without adding white space.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The XML, which the next element replaces.</returns>
    internal ReadOnlySpan<byte> Write(XElement element)
    {
        _bytes.SetLength(0);
        element.WriteTo(_writer);
        _writer.Flush();
        return _bytes.GetBuffer().AsSpan(0, (int)_bytes.Length);
    }

    /// <summary>Appends the XML of an element as base64.</summary>
    /// <param name="output">The destination.</param>
    /// <param name="element">The element.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void AppendBase64(StringBuilder output, XElement element) => HtmlTextEncoder.AppendBase64(output, Write(element));
}
