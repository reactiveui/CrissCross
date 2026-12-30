// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks Word documents against the document model.</summary>
public sealed partial class DocxDocumentConverterPropertyTests
{
    /// <summary>The number of documents each property is given.</summary>
    private const int ModelSamples = 150;

    /// <summary>Checks the Word file holds the model's characters and styles, read without the converter, and loads back to them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedDocument_HoldsTheModelAndLoadsBack()
    {
        DocumentModel.Paragraphs.Sample(
            static html =>
            {
                var expected = DocumentModel.Characters(html);
                var package = DocxDocumentConverter.ToDocx(html);
                return ReadWord(package) == expected && DocumentModel.Characters(DocxDocumentConverter.ToHtml(package)) == expected;
            },
            iter: ModelSamples);

        await Assert.That(ReadWord(DocxDocumentConverter.ToDocx("<p><b>a</b></p>"))).IsEqualTo(DocumentModel.Characters("<p><b>a</b></p>"));
    }

    /// <summary>Checks any HTML is saved and loaded, or refused with a documented exception.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyHtml_IsSavedOrRefused() => await Assert.That(static () => HtmlDocuments.Any.Sample(
        static html =>
        {
            try
            {
                _ = DocxDocumentConverter.ToHtml(DocxDocumentConverter.ToDocx(html));
            }
            catch (Exception error) when (error is InvalidDataException or NotSupportedException or FormatException)
            {
                // Refused.
            }
        },
        iter: ModelSamples)).ThrowsNothing();

    /// <summary>Reads the characters and styles of a Word file from its XML.</summary>
    /// <param name="package">The file.</param>
    /// <returns>One entry for each character.</returns>
    private static string ReadWord(byte[] package)
    {
        XNamespace word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        using var zip = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read);
        using var part = zip.GetEntry("word/document.xml")!.Open();
        var result = new StringBuilder();
        foreach (var run in XDocument.Load(part).Descendants(word + "r"))
        {
            var style = ReadStyle(run.Element(word + "rPr"), word);
            foreach (var text in run.Elements(word + "t"))
            {
                foreach (var character in text.Value)
                {
                    DocumentModel.Add(result, character, style);
                }
            }
        }

        return result.ToString();
    }

    /// <summary>Determines whether a run property is turned on.</summary>
    /// <param name="properties">The run properties.</param>
    /// <param name="word">The Word namespace.</param>
    /// <param name="name">The property.</param>
    /// <returns>Whether it is.</returns>
    private static bool IsOn(XElement? properties, XNamespace word, string name) =>
        properties?.Element(word + name) is not null && Value(properties, word, name) is not ("0" or "false" or "none");

    /// <summary>Reads the style of one run.</summary>
    /// <param name="properties">The run properties.</param>
    /// <param name="word">The Word namespace.</param>
    /// <returns>The description of the style.</returns>
    private static string ReadStyle(XElement? properties, XNamespace word)
    {
        var size = Value(properties, word, "sz");
        var color = Value(properties, word, "color");
        return DocumentModel.Style(
            IsOn(properties, word, "b"),
            IsOn(properties, word, "i"),
            IsOn(properties, word, "u"),
            IsOn(properties, word, "strike"),
            size is null ? 0 : int.Parse(size, CultureInfo.InvariantCulture),
            color is null ? null : uint.Parse(color, NumberStyles.HexNumber, CultureInfo.InvariantCulture));
    }

    /// <summary>Reads the value of a run property.</summary>
    /// <param name="properties">The run properties.</param>
    /// <param name="word">The Word namespace.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value, or <see langword="null"/> when there is none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string? Value(XElement? properties, XNamespace word, string name) => properties?.Element(word + name)?.Attribute(word + "val")?.Value;
}
