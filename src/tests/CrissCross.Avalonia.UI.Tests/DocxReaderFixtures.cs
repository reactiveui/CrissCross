// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx reader tests share.</summary>
internal static class DocxReaderFixtures
{
    /// <summary>The properties of a cell with one border.</summary>
    internal const string LeftBorder = "<w:tcBorders><w:left w:val='dashed' w:sz='6' w:color='0000FF'/></w:tcBorders>";

    /// <summary>Reads a table with one cell.</summary>
    /// <param name="properties">The cell properties.</param>
    /// <returns>The HTML.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ReadCell(string properties) => Read($"<w:tbl><w:tr><w:tc><w:tcPr>{properties}</w:tcPr><w:p/></w:tc></w:tr></w:tbl>");

    /// <summary>Opens a Word document.</summary>
    /// <param name="package">The document.</param>
    /// <returns>The WordprocessingML of the body.</returns>
    internal static string ReadBody(byte[] package)
    {
        using var stream = new MemoryStream(package);
        using var document = WordprocessingDocument.Open(stream, false);
        return document.MainDocumentPart!.Document!.Body!.OuterXml;
    }

    /// <summary>Makes a Word document and reads it.</summary>
    /// <param name="body">The WordprocessingML of the body.</param>
    /// <returns>The HTML.</returns>
    internal static string Read(string body)
    {
        using var stream = new MemoryStream();
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var xml = $"<w:document xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'><w:body>{body}</w:body></w:document>";
            document.AddMainDocumentPart().Document = new(xml);
        }

        return DocxDocumentConverter.ToHtml(stream.ToArray());
    }
}
