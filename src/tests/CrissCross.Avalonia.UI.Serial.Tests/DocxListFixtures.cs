// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>The setup the docx list tests share.</summary>
internal static class DocxListFixtures
{
    /// <summary>The part of the package that holds the text.</summary>
    internal const string DocumentPart = "word/document.xml";

    /// <summary>The marker of a list with bullets.</summary>
    internal const string Bullet = "disc";

    /// <summary>The namespace of a Word document.</summary>
    internal static readonly XNamespace Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>Generates lists up to three deep.</summary>
    internal static readonly Gen<List> Lists = Gen.Recursive<List>(static (depth, self) =>
    {
        const int deepest = 2;
        const int mostItems = 3;
        const int lastStart = 30;
        var text = Gen.String[Gen.Char['a', 'z'], 1, mostItems];
        var item = depth >= deepest
            ? text.Select(static words => new Item(words, null))
            : Gen.Select(text, self.Null(), static (words, nested) => new Item(words, nested));
        var marker = Gen.OneOf("decimal", Bullet, "upper-roman", "lower-roman", "upper-alpha", "lower-alpha");
        return Gen.Select(marker, Gen.Int[1, lastStart], item.Array[1, mostItems], static (style, start, items) => new List(style, start, items));
    });

    /// <summary>Makes a paragraph of a list an ordinary one, and moves others one level in.</summary>
    /// <param name="package">The Word document.</param>
    /// <param name="ordinary">The index of the paragraph that leaves the list.</param>
    /// <param name="nested">The indexes of the paragraphs to move in.</param>
    /// <returns>The changed document.</returns>
    internal static byte[] RemoveNumber(byte[] package, int ordinary, params int[] nested)
    {
        using var stream = new MemoryStream();
        stream.Write(package);
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true))
        {
            var entry = zip.GetEntry(DocumentPart)!;
            XDocument document;
            using (var input = entry.Open())
            {
                document = XDocument.Load(input);
            }

            XElement[] numbers = [.. document.Descendants(Word + "numPr")];
            foreach (var index in nested)
            {
                numbers[index].Element(Word + "ilvl")!.SetAttributeValue(Word + "val", 1);
            }

            numbers[ordinary].Remove();
            entry.Delete();
            using var output = zip.CreateEntry(DocumentPart).Open();
            document.Save(output);
        }

        return stream.ToArray();
    }

    /// <summary>Opens a Word document and finds its first list.</summary>
    /// <param name="package">The Word document.</param>
    /// <returns>The list.</returns>
    internal static HtmlNode Open(byte[] package) => Parse(DocxDocumentConverter.ToHtml(package)).QuerySelector("ol, ul")!;

    /// <summary>Parses HTML.</summary>
    /// <param name="html">The HTML.</param>
    /// <returns>The document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static HtmlNode Parse(string html) => HtmlDocumentParser.Parse(html);

    /// <summary>Writes a list as HTML.</summary>
    /// <param name="list">The list.</param>
    /// <returns>The HTML.</returns>
    internal static string Write(List list)
    {
        var tag = list.Marker == Bullet ? "ul" : "ol";
        var html = new StringBuilder($"<{tag} start=\"{list.Start}\" style=\"list-style-type:{list.Marker}\">");
        foreach (var item in list.Items)
        {
            _ = html.Append("<li>").Append(item.Text).Append(item.Nested is null ? string.Empty : Write(item.Nested)).Append("</li>");
        }

        return html.Append($"</{tag}>").ToString();
    }

    /// <summary>Describes a list by its markers, first numbers and text.</summary>
    /// <param name="list">The list.</param>
    /// <returns>The description.</returns>
    internal static string Describe(List list)
    {
        var items = new List<string>();
        foreach (var item in list.Items)
        {
            items.Add(item.Nested is null ? item.Text : $"{item.Text} {Describe(item.Nested)}");
        }

        return Describe(list.Marker, list.Start.ToString(System.Globalization.CultureInfo.InvariantCulture), items);
    }

    /// <summary>Describes a list in an HTML document in the same way.</summary>
    /// <param name="list">The list.</param>
    /// <returns>The description.</returns>
    internal static string Describe(HtmlNode list)
    {
        var items = new List<string>();
        foreach (var item in list.Children)
        {
            var nested = item.QuerySelector("ol, ul");
            var description = nested is null ? string.Empty : $" {Describe(nested)}";
            nested?.Remove();
            items.Add(item.TextContent.Trim() + description);
        }

        return Describe(list.GetAttribute("style")!.Split(':')[1], list.GetAttribute("start"), items);
    }

    /// <summary>Joins the parts of a description. Bullets have no numbers.</summary>
    /// <param name="marker">The marker.</param>
    /// <param name="start">The first number.</param>
    /// <param name="items">The items.</param>
    /// <returns>The description.</returns>
    internal static string Describe(string marker, string? start, List<string> items) =>
        $"{marker}{(marker == Bullet ? string.Empty : $" {start}")}[{string.Join(',', items)}]";

    /// <summary>A list.</summary>
    /// <param name="Marker">The CSS name of its marker.</param>
    /// <param name="Start">Its first number.</param>
    /// <param name="Items">Its items.</param>
    internal sealed record List(string Marker, int Start, Item[] Items);

    /// <summary>An item of a list.</summary>
    /// <param name="Text">Its text.</param>
    /// <param name="Nested">The list inside it.</param>
    internal sealed record Item(string Text, List? Nested);
}
