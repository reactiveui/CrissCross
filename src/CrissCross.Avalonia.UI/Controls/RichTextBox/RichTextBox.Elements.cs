// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides document element insertion for <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>The maximum number of inserted table rows.</summary>
    private const int MaximumInsertedTableRows = 20;

    /// <summary>The maximum number of inserted table columns.</summary>
    private const int MaximumInsertedTableColumns = 10;

    /// <summary>HTML list element names.</summary>
    private const string BulletedListTag = "ul";

    /// <summary>The numbered list element name.</summary>
    private const string NumberedListTag = "ol";

    /// <summary>The inline style attribute name.</summary>
    private const string InlineStyleAttribute = "style";

    /// <summary>The paragraph element name.</summary>
    private const string ParagraphTag = "p";

    /// <summary>The list item element name.</summary>
    private const string ListItemTag = "li";

    /// <summary>The table cell element name.</summary>
    private const string TableCellTag = "td";

    /// <summary>The table header cell element name.</summary>
    private const string TableHeaderCellTag = "th";

    /// <summary>The native numbering instance retained by imported paragraphs.</summary>
    private const string NativeNumberingAttribute = "data-docx-num-id";

    /// <summary>The elements whose words a paragraph change applies to.</summary>
    private static readonly HtmlMatch[] ParagraphMatches =
        [new("p"), new("h1"), new("h2"), new("h3"), new("h4"), new("h5"), new("h6"), new("li"), new("td"), new("th")];

    /// <summary>The elements that cannot go inside a paragraph.</summary>
    private static readonly HtmlMatch[] BlockMatches =
    [
        new("p"), new("h1"), new("h2"), new("h3"), new("h4"), new("h5"), new("h6"), new("li"), new("ul"), new("ol"), new("table"), new("div"),
        new("blockquote"), new("pre"),
    ];

    /// <summary>Inserts a hyperlink using the selected text or address as its label.</summary>
    /// <param name="address">The absolute HTTP, HTTPS, or mail address.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InsertHyperlink(Uri address) => InsertHyperlink(address, null);

    /// <summary>Inserts a hyperlink, replacing the selected text.</summary>
    /// <param name="address">The absolute HTTP, HTTPS, or mail address.</param>
    /// <param name="text">The label; defaults to the selection or address.</param>
    /// <exception cref="ArgumentException">Thrown when <c>!IsSupportedHyperlink(address)</c>.</exception>
    public void InsertHyperlink(Uri address, string? text)
    {
        ArgumentExceptionHelper.ThrowIfNull(address);
        if (!IsSupportedHyperlink(address))
        {
            throw new ArgumentException("An absolute HTTP, HTTPS, or mail address is required.", nameof(address));
        }

        var label = text ?? (HasSelection ? SelectedText : address.AbsoluteUri);
        ReplaceSelectionWithHtml($"<a href=\"{WebUtility.HtmlEncode(address.AbsoluteUri)}\">{WebUtility.HtmlEncode(label)}</a>");
    }

    /// <summary>Inserts an editable table with the specified dimensions.</summary>
    /// <param name="rows">The number of rows, between one and twenty.</param>
    /// <param name="columns">The number of columns, between one and ten.</param>
    public void InsertTable(int rows, int columns)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(rows, 1);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(rows, MaximumInsertedTableRows);
        ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(columns, 1);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(columns, MaximumInsertedTableColumns);
        var html = new StringBuilder("<table style=\"border-collapse:collapse;width:100%\">");
        for (var row = 0; row < rows; row++)
        {
            _ = html.Append("<tr>");
            for (var column = 0; column < columns; column++)
            {
                _ = html.Append("<td style=\"border:1px solid #808080;padding:8px\">Cell</td>");
            }

            _ = html.Append("</tr>");
        }

        _ = html.Append("</table>");
        ReplaceSelectionWithHtml(html.ToString());
    }

    /// <summary>Inserts an explicit page break at the selection.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InsertPageBreak() => ReplaceSelectionWithHtml("<br style=\"break-before:page\" />");

    /// <summary>Sets the alignment of paragraphs intersecting the selection.</summary>
    /// <param name="alignment">The paragraph alignment.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
    public void SetSelectionParagraphAlignment(TextAlignment alignment)
    {
        var value = alignment switch
        {
            TextAlignment.Left => "left",
            TextAlignment.Center => "center",
            TextAlignment.Right => "right",
            TextAlignment.Justify => "justify",
            _ => throw new ArgumentOutOfRangeException(nameof(alignment)),
        };
        TransformSelectedParagraphs((document, paragraphs) =>
        {
            foreach (var paragraph in paragraphs)
            {
                var inlineStyle = paragraph.GetAttribute(InlineStyleAttribute) ?? string.Empty;
                paragraph.SetAttribute(InlineStyleAttribute, $"{inlineStyle};text-align:{value}");
            }
        });
    }

    /// <summary>Toggles bulleted lists for the selected paragraphs, retaining inline markup.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ToggleBulletedList() => ToggleSelectionList(BulletedListTag);

    /// <summary>Toggles numbered lists for the selected paragraphs, retaining inline markup.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ToggleNumberedList() => ToggleSelectionList(NumberedListTag);

    /// <summary>Finds complete paragraphs intersecting a selected source interval.</summary>
    /// <param name="document">The parsed source.</param>
    /// <param name="source">The original markup.</param>
    /// <param name="start">The source selection start.</param>
    /// <param name="end">The source selection end.</param>
    /// <returns>The selected paragraph elements.</returns>
    private static List<HtmlNode> GetSelectedParagraphs(HtmlNode document, string source, int start, int end)
    {
        var paragraphs = new List<HtmlNode>();
        HtmlNode? nearest = null;
        foreach (var paragraph in document.FindAll(ParagraphMatches))
        {
            if (FindParagraphSource(paragraph, source) is not var (opening, paragraphEnd))
            {
                continue;
            }

            if (nearest is null || opening <= start)
            {
                nearest = paragraph;
            }

            if (opening < end && paragraphEnd > start)
            {
                paragraphs.Add(paragraph);
            }
        }

        // A selection with no characters, as in an empty paragraph, belongs to the paragraph it follows.
        if (paragraphs.Count == 0 && nearest is not null)
        {
            paragraphs.Add(nearest);
        }

        return paragraphs;
    }

    /// <summary>Finds the part of the source a paragraph was read from.</summary>
    /// <param name="paragraph">The paragraph.</param>
    /// <param name="source">The original markup.</param>
    /// <returns>Where it opens and ends, or <see langword="null"/> when it is not a paragraph of its own in the source.</returns>
    private static SourceRange? FindParagraphSource(HtmlNode paragraph, string source)
    {
        // The paragraph the parser makes for a stray end tag can be placed before or past the source.
        var opening = paragraph.SourceIndex;
        if ((uint)opening >= (uint)source.Length || paragraph.FindFirst(ParagraphMatches) is not null)
        {
            return null;
        }

        var closing = source.IndexOf($"</{paragraph.LocalName}", opening, StringComparison.OrdinalIgnoreCase);
        var end = closing < 0 ? source.Length : source.IndexOf('>', closing) + 1;
        return new SourceRange(opening, paragraph.NextElementSibling is { SourceIndex: >= 0 and var next } ? Math.Min(end, next) : end);
    }

    /// <summary>Splits a list around one item so unrelated list items retain their structure.</summary>
    /// <param name="document">The owning document.</param>
    /// <param name="item">The selected item.</param>
    /// <param name="list">The containing list.</param>
    /// <param name="markupElementName">The requested list kind.</param>
    private static void TransformListItem(HtmlNode document, HtmlNode item, HtmlNode list, string markupElementName)
    {
        // A list is found below the body, so it has a parent element.
        var container = list.ParentElement!;
        var before = CopyParagraph(document, list, list.LocalName);
        before.InnerHtml = string.Empty;
        while (list.FirstChild is { } sibling && !ReferenceEquals(sibling, item))
        {
            _ = before.AppendChild(sibling);
        }

        InsertRemainingList(document, container, before, list);

        HtmlNode replacement;
        ResetNativeNumbering(item);
        if (list.LocalName == markupElementName)
        {
            replacement = CopyParagraph(document, GetListItemParagraph(item), ParagraphTag);
        }
        else
        {
            replacement = document.CreateElement(markupElementName);
            _ = replacement.AppendChild(CopyParagraph(document, item, ListItemTag));
        }

        _ = container.InsertBefore(replacement, list);
        item.Remove();
        if (list.Children.Count != 0)
        {
            return;
        }

        InsertRemainingList(document, container, list, list);
        list.Remove();
    }

    /// <summary>
    /// Puts the part of a split list back before what is left of it. Words written directly in a list, outside any item, go into a
    /// paragraph when no item goes with them, so that they are not lost with the empty list.
    /// </summary>
    /// <param name="document">The owning document.</param>
    /// <param name="container">The parent of the list.</param>
    /// <param name="part">The part of the list.</param>
    /// <param name="list">The list it goes before.</param>
    private static void InsertRemainingList(HtmlNode document, HtmlNode container, HtmlNode part, HtmlNode list)
    {
        if (part.Children.Count > 0)
        {
            if (!ReferenceEquals(part, list))
            {
                _ = container.InsertBefore(part, list);
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(part.TextContent))
        {
            return;
        }

        _ = container.InsertBefore(CopyParagraph(document, part, ParagraphTag), list);
    }

    /// <summary>Unwraps an imported list item's single paragraph without nesting paragraph elements.</summary>
    /// <param name="item">The list item.</param>
    /// <returns>The inner paragraph or the original inline list item.</returns>
    private static HtmlNode GetListItemParagraph(HtmlNode item) =>
        item.Children.Count == 1 && item.FirstElementChild is { LocalName: ParagraphTag } paragraph ? paragraph : item;

    /// <summary>Resets native numbering on a changed item and its imported paragraphs.</summary>
    /// <param name="item">The changed list item.</param>
    private static void ResetNativeNumbering(HtmlNode item)
    {
        ResetNativeParagraphNumbering(item);
        foreach (var paragraph in item.FindAll(new HtmlMatch(null, NativeNumberingAttribute)))
        {
            ResetNativeParagraphNumbering(paragraph);
        }
    }

    /// <summary>Marks an imported paragraph for a native numbering override.</summary>
    /// <param name="paragraph">The changed paragraph.</param>
    private static void ResetNativeParagraphNumbering(HtmlNode paragraph)
    {
        if (!paragraph.HasAttribute(NativeNumberingAttribute))
        {
            return;
        }

        paragraph.SetAttribute("data-docx-numbering-reset", "true");
        paragraph.RemoveAttribute(NativeNumberingAttribute);
        paragraph.RemoveAttribute("data-docx-level");
    }

    /// <summary>Copies a paragraph's attributes and children to a different block type.</summary>
    /// <param name="document">The owning document.</param>
    /// <param name="paragraph">The source paragraph.</param>
    /// <param name="markupElementName">The new block type.</param>
    /// <returns>The copied block.</returns>
    private static HtmlNode CopyParagraph(HtmlNode document, HtmlNode paragraph, string markupElementName)
    {
        var replacement = document.CreateElement(markupElementName);
        var attributes = paragraph.Attributes;
        for (var index = 0; index < attributes.Count; index++)
        {
            var attribute = attributes[index];
            replacement.SetAttribute(attribute.Name, attribute.Value);
        }

        if (paragraph.ParentElement is { LocalName: BulletedListTag or NumberedListTag } parent && parent.GetAttribute(InlineStyleAttribute) is { Length: > 0 } inheritedStyle)
        {
            replacement.SetAttribute(InlineStyleAttribute, $"{inheritedStyle};{replacement.GetAttribute(InlineStyleAttribute)}");
        }

        replacement.InnerHtml = paragraph.InnerHtml;
        return replacement;
    }

    /// <summary>Changes the list structure of one selected paragraph or table cell.</summary>
    /// <param name="document">The owning document.</param>
    /// <param name="paragraph">The selected paragraph.</param>
    /// <param name="markupElementName">The requested list kind.</param>
    private static void ApplyListToParagraph(HtmlNode document, HtmlNode paragraph, string markupElementName)
    {
        // A paragraph is found below the body, so it has a parent element. A list item around it has none when the
        // change to an earlier paragraph in the same item has already replaced that item.
        var parent = paragraph.ParentElement!;
        if (parent.LocalName == ListItemTag && parent.ParentElement is { LocalName: BulletedListTag or NumberedListTag } containingList)
        {
            TransformListItem(document, parent, containingList, markupElementName);
            return;
        }

        if (paragraph.LocalName is TableCellTag or TableHeaderCellTag)
        {
            var list = document.CreateElement(markupElementName);
            var item = document.CreateElement(ListItemTag);
            item.InnerHtml = paragraph.InnerHtml;
            paragraph.InnerHtml = string.Empty;
            _ = list.AppendChild(item);
            _ = paragraph.AppendChild(list);
        }
        else if (paragraph.LocalName == ListItemTag && parent.LocalName is BulletedListTag or NumberedListTag)
        {
            TransformListItem(document, paragraph, parent, markupElementName);
        }
        else
        {
            var list = document.CreateElement(markupElementName);
            var item = CopyParagraph(document, paragraph, ListItemTag);
            _ = list.AppendChild(item);
            _ = parent.ReplaceChild(list, paragraph);
        }
    }

    /// <summary>Transforms complete selected paragraphs in the source document.</summary>
    /// <param name="transform">The structural transformation.</param>
    private void TransformSelectedParagraphs(Action<HtmlNode, List<HtmlNode>> transform)
    {
        if (!CanApplyFormatting)
        {
            return;
        }

        var start = Math.Min(SelectionStart, SelectionEnd);
        var length = Math.Abs(SelectionEnd - SelectionStart);
        var projection = HtmlTextProjection.Create(Document.Text, Limits);
        var (sourceStart, sourceLength) = projection.GetSourceRange(start, length);
        var document = HtmlDocumentParser.Parse(Document.Text);

        // A parsed HTML document always has a body or a frameset.
        var body = document.Body!;

        var paragraphs = GetSelectedParagraphs(document, Document.Text, sourceStart, sourceStart + sourceLength);
        if (paragraphs.Count == 0)
        {
            // Only bare text and formatting can go into a new paragraph. A block inside one would be split by the next read.
            if (body.FindFirst(BlockMatches) is not null)
            {
                return;
            }

            var paragraph = document.CreateElement(ParagraphTag);
            paragraph.InnerHtml = body.InnerHtml;
            body.InnerHtml = string.Empty;
            _ = body.AppendChild(paragraph);
            paragraphs.Add(paragraph);
        }

        var before = CaptureHistory();
        transform(document, paragraphs);
        var markup = document.Head is { FirstElementChild: not null } ? document.DocumentElement!.OuterHtml : body.InnerHtml;
        SetHtmlCore(markup, resetUndo: false);
        Select(start, Math.Min(length, Document.Length - start));
        CommitHistory(before);
    }

    /// <summary>Changes or removes list structure around selected paragraphs.</summary>
    /// <param name="markupElementName">The requested list kind.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ToggleSelectionList(string markupElementName) => TransformSelectedParagraphs((document, paragraphs) =>
    {
        foreach (var paragraph in paragraphs)
        {
            ApplyListToParagraph(document, paragraph, markupElementName);
        }

        foreach (var list in document.FindAll(new HtmlMatch(markupElementName)))
        {
            // Only lists with nothing between them are one list, or words between two would move after their items.
            var node = list.PreviousSibling;
            while (node is { IsText: true } text && string.IsNullOrWhiteSpace(text.Data))
            {
                node = node.PreviousSibling;
            }

            if (node is not { IsElement: true } previous || previous.LocalName != markupElementName || previous.Attributes.Count != 0 || list.Attributes.Count != 0)
            {
                continue;
            }

            while (list.FirstChild is { } child)
            {
                _ = previous.AppendChild(child);
            }

            list.Remove();
        }
    });
}
