// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Preserves native numbering definitions and supported marker styles.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>The default native numbering format.</summary>
    private const string DecimalNumberFormat = "decimal";

    /// <summary>The native format of a list with bullets.</summary>
    private const string BulletFormat = "bullet";

    /// <summary>The abstract numbering definition element.</summary>
    private const string AbstractNumberElement = "abstractNum";

    /// <summary>The initial numbering value element.</summary>
    private const string StartElement = "start";

    /// <summary>Marks imported paragraphs whose native list membership was changed.</summary>
    private const string NumberingResetAttribute = "data-docx-numbering-reset";

    /// <summary>Checks whether imported paragraph numbering must be disabled.</summary>
    /// <param name="paragraph">The source paragraph.</param>
    /// <returns>Whether native numbering must be reset.</returns>
    private static bool HasNumberingReset(HtmlNode? paragraph) =>
        paragraph?.GetAttribute(NumberingResetAttribute) == "true" || paragraph?.ParentElement?.GetAttribute(NumberingResetAttribute) == "true";

    /// <summary>Reads the effective numbering level, including instance overrides.</summary>
    /// <param name="parts">The package parts.</param>
    /// <param name="path">The story path.</param>
    /// <param name="rels">The story relationships.</param>
    /// <param name="id">The numbering instance.</param>
    /// <param name="level">The native level.</param>
    /// <returns>The effective format and first number.</returns>
    private static DocxListLevel ReadListLevel(
        Dictionary<string, byte[]> parts,
        string path,
        Dictionary<string, PackageRelationship> rels,
        string id,
        int level)
    {
        var root = ReadNumberingRoot(parts, path, rels);
        return root is null ? new(DecimalNumberFormat, "1") : ReadEffectiveListLevel((DocxPackage)parts, root, id, level);
    }

    /// <summary>Loads the numbering part referenced by the story.</summary>
    /// <param name="parts">The package parts.</param>
    /// <param name="path">The story path.</param>
    /// <param name="rels">The story relationships.</param>
    /// <returns>The numbering root when the part is available.</returns>
    private static XElement? ReadNumberingRoot(
        Dictionary<string, byte[]> parts,
        string path,
        Dictionary<string, PackageRelationship> rels)
    {
        var relationship = FindReaderRelationship(rels, "/numbering");
        return relationship?.External == false ? ((DocxPackage)parts).Root(ResolvePart(path, relationship.Value.Target)) : null;
    }

    /// <summary>Resolves a numbering instance and level to its effective properties.</summary>
    /// <param name="package">The package, which indexes the definitions.</param>
    /// <param name="root">The numbering root.</param>
    /// <param name="id">The numbering instance identifier.</param>
    /// <param name="level">The native level.</param>
    /// <returns>The effective format and first number.</returns>
    private static DocxListLevel ReadEffectiveListLevel(DocxPackage package, XElement root, string id, int level)
    {
        var number = package.Find(root, Word + "num", ReaderNumberId, id);
        var abstractId = Value(number?.Element(Word + ReaderAbstractNumberId));
        var definition = package.Find(root, Word + AbstractNumberElement, ReaderAbstractNumberId, abstractId);
        var index = level.ToString(CultureInfo.InvariantCulture);
        var original = package.Find(definition, Word + "lvl", ReaderListLevel, index);
        var replacement = package.Find(number, Word + "lvlOverride", ReaderListLevel, index);
        var effective = replacement?.Element(Word + "lvl") ?? original;
        return new(
            Value(effective?.Element(Word + "numFmt")) ?? DecimalNumberFormat,
            Value(replacement?.Element(Word + "startOverride")) ?? Value(effective?.Element(Word + StartElement)) ?? "1");
    }

    /// <summary>Writes a list opening with effective numbering properties.</summary>
    /// <param name="output">The HTML output.</param>
    /// <param name="tag">The list element name.</param>
    /// <param name="numbering">The effective numbering properties.</param>
    /// <param name="earlier">The number of items before an interruption of the list.</param>
    private static void AppendListOpening(StringBuilder output, string tag, DocxListLevel numbering, int earlier)
    {
        _ = output.Append('<').Append(tag);
        if (tag == "ol")
        {
            var start = int.TryParse(numbering.Start, NumberStyles.Integer, CultureInfo.InvariantCulture, out var first)
                ? ((long)first + earlier).ToString(CultureInfo.InvariantCulture)
                : numbering.Start;
            Attribute(output, StartElement, start);
        }

        Attribute(output, "style", $"list-style-type:{NumberingCss(numbering.Format)}");
        _ = output.Append('>');
    }

    /// <summary>Maps Word formats to CSS marker styles.</summary>
    /// <param name="format">The Word format.</param>
    /// <returns>The marker style.</returns>
    private static string NumberingCss(string format) => format switch
    {
        "upperRoman" => "upper-roman",
        "lowerRoman" => "lower-roman",
        "upperLetter" => "upper-alpha",
        "lowerLetter" => "lower-alpha",
        BulletFormat => "disc",
        _ => DecimalNumberFormat,
    };

    /// <summary>Groups numbered paragraphs into nested HTML lists.</summary>
    /// <param name="output">The HTML destination.</param>
    private sealed class ListOutput(StringBuilder output)
    {
        /// <summary>The open lists, from the outside in.</summary>
        private readonly List<DocxOpenList> _open = [];

        /// <summary>The number of items so far at each level, by numbering instance. A paragraph between two items does not end the count.</summary>
        private readonly Dictionary<string, List<int>> _counts = [with(StringComparer.Ordinal)];

        /// <summary>Closes lists to the requested depth.</summary>
        /// <param name="depth">The number of lists to keep open.</param>
        internal void Close(int depth)
        {
            while (_open.Count > depth)
            {
                _ = output.Append("</li></").Append(_open[^1].Tag).Append('>');
                _open.RemoveAt(_open.Count - 1);
            }
        }

        /// <summary>Opens a list item, and the list around it when it is not open yet.</summary>
        /// <param name="parts">The package parts.</param>
        /// <param name="path">The story path.</param>
        /// <param name="rels">The story relationships.</param>
        /// <param name="id">The numbering instance.</param>
        /// <param name="nativeLevel">The level in the Word document.</param>
        internal void OpenItem(Dictionary<string, byte[]> parts, string path, Dictionary<string, PackageRelationship> rels, string id, int nativeLevel)
        {
            var level = Math.Min(nativeLevel, _open.Count);
            Close(level + 1);
            if (_open.Count > level && _open[level].Id != id)
            {
                Close(level);
            }

            var earlier = Count(id, level);
            if (_open.Count > level)
            {
                _ = output.Append("</li>");
            }
            else
            {
                var numbering = ReadListLevel(parts, path, rels, id, level);
                var tag = numbering.Format == BulletFormat ? "ul" : "ol";
                AppendListOpening(output, tag, numbering, earlier);
                _open.Add(new(id, tag));
            }

            _ = output.Append("<li>");
        }

        /// <summary>Counts an item, which starts the levels below it again.</summary>
        /// <param name="id">The numbering instance.</param>
        /// <param name="level">The level of the item.</param>
        /// <returns>The number of earlier items at this level.</returns>
        private int Count(string id, int level)
        {
            ref var levels = ref CollectionsMarshal.GetValueRefOrAddDefault(_counts, id, out _);
            levels ??= [];
            while (levels.Count <= level)
            {
                levels.Add(0);
            }

            levels.RemoveRange(level + 1, levels.Count - level - 1);
            return levels[level]++;
        }
    }

    /// <summary>Writes numbering while retaining imported native definitions.</summary>
    private sealed partial class PackageWriter
    {
        /// <summary>Applies explicit paragraph numbering or suppresses inherited native numbering.</summary>
        /// <param name="element">The HTML paragraph.</param>
        /// <param name="properties">The native paragraph properties.</param>
        private static void ApplyParagraphNumbering(HtmlNode element, XElement properties)
        {
            if (HasNumberingReset(element))
            {
                SetNumber(properties, "0", "0");
                return;
            }

            if (element.GetAttribute("data-docx-num-id") is not { } number)
            {
                return;
            }

            SetNumber(properties, number, element.GetAttribute("data-docx-level") ?? "0");
        }

        /// <summary>Maps HTML list styles to Word numbering formats.</summary>
        /// <param name="list">The source list.</param>
        /// <returns>The native numbering format.</returns>
        private static string ListFormat(HtmlNode list)
        {
            var style = InlineStyles.Of(list).GetValueOrDefault("list-style-type");
            return style switch
            {
                "upper-roman" => "upperRoman",
                "lower-roman" => "lowerRoman",
                "upper-alpha" or "upper-latin" => "upperLetter",
                "lower-alpha" or "lower-latin" => "lowerLetter",
                "disc" or "circle" or "square" => BulletFormat,
                _ => list.LocalName == "ul" ? BulletFormat : DecimalNumberFormat,
            };
        }

        /// <summary>Reuses an imported identifier or allocates the requested marker style.</summary>
        /// <param name="list">The source list.</param>
        /// <returns>The numbering instance identifier.</returns>
        private string ListNumbering(HtmlNode list)
        {
            foreach (var item in list.Children)
            {
                if (item.LocalName == "li" && PreservedNumbering(FirstParagraph(item)) is { } preserved)
                {
                    return preserved;
                }
            }

            var number = CreateNumbering(list.LocalName == "ul", list.GetAttribute("start"));
            var instance = FindReaderElement(_state.Numbering, Word + "num", WriterNumberId, number);
            var abstractId = Value(instance!.Element(Word + WriterAbstractNumberId));
            var definition = FindReaderElement(_state.Numbering, Word + AbstractNumberElement, WriterAbstractNumberId, abstractId);
            var format = ListFormat(list);
            if (definition is not null)
            {
                foreach (var level in definition.Elements(Word + "lvl"))
                {
                    Set(level, "numFmt", format);
                }
            }

            return number;
        }

        /// <summary>Writes one list item and any nested lists.</summary>
        /// <param name="item">The source list item.</param>
        /// <param name="target">The Word parent.</param>
        /// <param name="level">The nesting level.</param>
        /// <param name="number">The list numbering identifier.</param>
        private void WriteListItem(HtmlNode item, XElement target, int level, string number)
        {
            var sourceParagraph = FirstParagraph(item);
            var paragraph = WriteParagraph(sourceParagraph ?? item);
            var properties = paragraph.Element(Word + "pPr");
            if (properties is null)
            {
                properties = new(Word + "pPr");
                paragraph.AddFirst(properties);
            }

            SetNumber(
                properties,
                PreservedNumbering(sourceParagraph) ?? number,
                sourceParagraph?.GetAttribute("data-docx-level") ?? level.ToString(CultureInfo.InvariantCulture));
            target.Add(paragraph);
            foreach (var nested in item.Children)
            {
                if (nested.LocalName is "ol" or "ul")
                {
                    WriteList(nested, target, level + 1);
                }
            }
        }

        /// <summary>Finds a paragraph's existing native numbering instance.</summary>
        /// <param name="paragraph">The imported paragraph.</param>
        /// <returns>The native identifier when its definition exists.</returns>
        private string? PreservedNumbering(HtmlNode? paragraph)
        {
            if (HasNumberingReset(paragraph))
            {
                return null;
            }

            var id = paragraph?.GetAttribute("data-docx-num-id");
            var relationship = NumberingRelationship();
            if (id is null || id == "0" || relationship?.External != false)
            {
                return null;
            }

            var root = _state.Numbering ?? ReadNumberingRoot(_parts, _path, _rels);
            var number = FindReaderElement(root, Word + "num", WriterNumberId, id);
            var abstractId = Value(number?.Element(Word + WriterAbstractNumberId));
            return FindReaderElement(root, Word + AbstractNumberElement, WriterAbstractNumberId, abstractId) is not null ? id : null;
        }
    }
}
