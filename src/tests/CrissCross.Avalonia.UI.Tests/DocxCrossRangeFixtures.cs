// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx cross range tests share.</summary>
internal static class DocxCrossRangeFixtures
{
    /// <summary>The WordprocessingML namespace.</summary>
    internal static readonly XNamespace Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>Reads the required native document story.</summary>
    /// <param name="package">The exported package.</param>
    /// <returns>The document XML.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>package.MainDocumentPart?.Document?.OuterXml</c> is <see langword="null"/>.</exception>
    internal static string NativeXml(WordprocessingDocument package) =>
        package.MainDocumentPart?.Document?.OuterXml ?? throw new InvalidDataException("Missing document story.");

    /// <summary>Moves native range boundaries into crossing paragraph positions.</summary>
    /// <returns>The modified Word package.</returns>
    internal static byte[] CreateCrossingFixture()
    {
        var bytes = DocxDocumentConverter.ToDocx("<p><span data-bookmark='target'>First</span></p>"
            + "<p><mark data-comment-id='review' data-author='Reviewer' title='Check'>Second</mark></p><p>Third</p>");
        using var stream = new MemoryStream();
        stream.Write(bytes);
        stream.Position = 0;
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            var entry = zip.GetEntry("word/document.xml")!;
            XDocument xml;
            using (var input = entry.Open())
            {
                xml = XDocument.Load(input);
            }

            var paragraphs = new List<XElement>(xml.Descendants(Word + "p"));
            var bookmarkEnd = paragraphs[0].Element(Word + "bookmarkEnd")!;
            bookmarkEnd.Remove();
            paragraphs[1].Add(bookmarkEnd);
            var commentEnd = paragraphs[1].Element(Word + "commentRangeEnd")!;
            commentEnd.Remove();
            paragraphs[2].Add(commentEnd);
            entry.Delete();
            using var output = zip.CreateEntry("word/document.xml").Open();
            xml.Save(output);
        }

        return stream.ToArray();
    }

    /// <summary>Counts one native annotation boundary kind.</summary>
    /// <param name="document">The native document.</param>
    /// <param name="name">The boundary name.</param>
    /// <returns>The number of boundaries.</returns>
    internal static int CountMarkers(XDocument document, string name)
    {
        var count = 0;
        foreach (var marker in document.Descendants(Word + name))
        {
            count++;
        }

        return count;
    }
}
