// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Preserves common word processor stylesheet formatting in standalone fragments.</summary>
internal static class HtmlDocumentNormalizer
{
    /// <summary>Name of the HTML style attribute.</summary>
    private const string StyleAttribute = "style";

    /// <summary>Class selector specificity.</summary>
    private const int ClassSpecificity = 10;

    /// <summary>Identifier selector specificity.</summary>
    private const int IdSpecificity = 100;

    /// <summary>The parts of a table, besides its cells.</summary>
    private static readonly string[] TablePartNames = ["tr", "tbody", "thead", "tfoot", "caption", "col", "colgroup"];

    /// <summary>Parses a document or a piece of one within the limits.</summary>
    /// <param name="html">The source document or fragment.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The body.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit.</exception>
    internal static HtmlNode ParseBody(string html, ControlResourceLimits limits)
    {
        HtmlNesting.Check(html, limits);
        var body = ParseAsBody(RemoveStrayCellEnds(html));

        // The parsed document is used as it is. Writing it out and reading it again can give a different document.
        if (HasDocumentRules(html))
        {
            ApplyDocumentRules(body.Owner!, limits);
        }

        return body;
    }

    /// <summary>Parses HTML that is already normalized.</summary>
    /// <param name="normalized">A document or a fragment.</param>
    /// <returns>The body.</returns>
    internal static HtmlNode ParseAsBody(string normalized)
    {
        // A parser drops white space before the body, so text that starts with a space needs the tag.
        var source = HtmlMarkup.IsDocument(normalized) ? normalized : $"<body>{normalized}";
        return HtmlDocumentParser.Parse(source).Body!;
    }

    /// <summary>Creates a standalone clipboard fragment within the limits.</summary>
    /// <param name="html">The source document or fragment.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The body content without a nested HTML document.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit.</exception>
    internal static string ToStandaloneFragment(string html, ControlResourceLimits limits)
    {
        var normalized = Normalize(html, normalizeWhitespace: true, limits);
        if (!normalized.Contains("<html", StringComparison.OrdinalIgnoreCase))
        {
            return normalized;
        }

        var document = HtmlDocumentParser.Parse(normalized);

        // A parsed HTML document always has a body or a frameset.
        return document.Body!.InnerHtml;
    }

    /// <summary>Inlines stylesheet rules and converts Word image elements.</summary>
    /// <param name="html">The original HTML document.</param>
    /// <param name="normalizeWhitespace">Whether imported source wrapping should be collapsed.</param>
    /// <returns>A document with supported formatting inlined.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Normalize(string html, bool normalizeWhitespace = false) => Normalize(html, normalizeWhitespace, ControlResourceLimits.Default);

    /// <summary>Inlines stylesheet rules and converts Word image elements within the limits.</summary>
    /// <param name="html">The original HTML document.</param>
    /// <param name="normalizeWhitespace">Whether imported source wrapping should be collapsed.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>A document with supported formatting inlined.</returns>
    /// <exception cref="InvalidDataException">The document is nested more deeply, or has larger stylesheets, than the editor accepts.</exception>
    internal static string Normalize(string html, bool normalizeWhitespace, ControlResourceLimits limits)
    {
        HtmlNesting.Check(html, limits);
        var needsWhitespace = normalizeWhitespace && (html.Contains('\n') || html.Contains('\r'));
        if (!needsWhitespace && !HasDocumentRules(html))
        {
            return html;
        }

        var document = HtmlDocumentParser.Parse(html);
        ApplyDocumentRules(document, limits);
        if (needsWhitespace)
        {
            HtmlSourceWhitespace.Normalize(document.Body!);
        }

        ReplacePlainTextElements(document);
        return document.DocumentElement!.OuterHtml;
    }

    /// <summary>
    /// Removes the end tags of cells that close nothing. The parser would move the text that follows one of them in front of the
    /// text already in the cell, where the HTML standard only ignores the tag.
    /// </summary>
    /// <param name="html">The source.</param>
    /// <returns>The source without those tags.</returns>
    internal static string RemoveStrayCellEnds(string html)
    {
        if (!html.Contains("</td", StringComparison.OrdinalIgnoreCase) && !html.Contains("</th", StringComparison.OrdinalIgnoreCase))
        {
            return html;
        }

        // The cell or caption that is open in each table, outermost table first.
        var tables = new List<string?>();

        // Made only for a source that has a tag to remove, which few do.
        StringBuilder? kept = null;
        var copied = 0;

        // The parser says which parts of the source are text, where what looks like a tag is not one.
        var parsed = HtmlDrawnTextMap.ReadParse(html, ParseAsBody);
        var index = 0;
        while (index < html.Length)
        {
            if (!HtmlMarkup.IsMarkup(html, index))
            {
                index++;
                continue;
            }

            var next = HtmlDrawnTextMap.GetNextMarkup(html, index, parsed);
            if (IsStrayCellEnd(tables, HtmlMarkup.GetName(html.AsSpan(index)), html[index + 1] == '/'))
            {
                // An empty comment keeps what is on each side of the tag apart, so a bracket before it cannot join a name after it.
                kept ??= new(html.Length);
                _ = kept.Append(html, copied, index - copied).Append("<!---->");
                copied = next;
            }

            index = next;
        }

        return kept is null ? html : kept.Append(html, copied, html.Length - copied).ToString();
    }

    /// <summary>Follows one tag through the tables, and determines whether it ends a cell when no such cell is open.</summary>
    /// <param name="tables">The cell or caption open in each table, outermost table first.</param>
    /// <param name="name">The tag name, in any case.</param>
    /// <param name="isEnd">Whether it is an end tag.</param>
    /// <returns><see langword="true"/> for a stray end tag of a cell inside a table.</returns>
    internal static bool IsStrayCellEnd(List<string?> tables, ReadOnlySpan<char> name, bool isEnd)
    {
        if (name.Equals("table", StringComparison.OrdinalIgnoreCase))
        {
            FollowTable(tables, isEnd);
            return false;
        }

        if (tables.Count == 0)
        {
            return false;
        }

        if (name.Equals("td", StringComparison.OrdinalIgnoreCase))
        {
            return FollowCell(tables, "td", isEnd);
        }

        if (name.Equals("th", StringComparison.OrdinalIgnoreCase))
        {
            return FollowCell(tables, "th", isEnd);
        }

        // Any other part of a table closes the cell that is open.
        foreach (var part in TablePartNames)
        {
            if (!name.Equals(part, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            tables[^1] = !isEnd && part == "caption" ? part : null;
            break;
        }

        return false;
    }

    /// <summary>Follows the start or end tag of a cell.</summary>
    /// <param name="tables">The cell or caption open in each table.</param>
    /// <param name="name">The tag name.</param>
    /// <param name="isEnd">Whether it is an end tag.</param>
    /// <returns><see langword="true"/> for the end of a cell that is not open.</returns>
    private static bool FollowCell(List<string?> tables, string name, bool isEnd)
    {
        if (isEnd && tables[^1] != name)
        {
            return true;
        }

        tables[^1] = isEnd ? null : name;
        return false;
    }

    /// <summary>Follows the start or end tag of a table. Only a cell or a caption can hold a table, and anywhere else a new one ends it.</summary>
    /// <param name="tables">The cell or caption open in each table.</param>
    /// <param name="isEnd">Whether it is an end tag.</param>
    private static void FollowTable(List<string?> tables, bool isEnd)
    {
        if (tables.Count > 0 && (isEnd || tables[^1] is null))
        {
            tables.RemoveAt(tables.Count - 1);
        }

        if (!isEnd)
        {
            tables.Add(null);
        }
    }

    /// <summary>Determines whether a document may hold stylesheets or Word images.</summary>
    /// <param name="html">The document.</param>
    /// <returns><see langword="true"/> when it may.</returns>
    private static bool HasDocumentRules(string html) =>
        html.Contains("<style", StringComparison.OrdinalIgnoreCase) || html.Contains("v:imagedata", StringComparison.OrdinalIgnoreCase);

    /// <summary>Inlines the stylesheet rules of a parsed document and converts its Word images.</summary>
    /// <param name="document">The document.</param>
    /// <param name="limits">The limits.</param>
    /// <exception cref="InvalidDataException">The stylesheets are larger than the editor accepts.</exception>
    private static void ApplyDocumentRules(HtmlNode document, ControlResourceLimits limits)
    {
        var rules = ReadStylesheets(document, limits);
        rules.Sort(static (left, right) => left.Specificity != right.Specificity
            ? left.Specificity.CompareTo(right.Specificity)
            : left.Order.CompareTo(right.Order));
        long inlined = 0;
        foreach (var element in document.FindAll(new HtmlMatch(null)))
        {
            inlined += InlineStyles(element, rules);
            if (inlined > limits.MaximumInlinedStyleCharacters)
            {
                throw new InvalidDataException("The document stylesheets add more formatting than the editor accepts.");
            }

            ConvertWordImage(document, element);
        }
    }

    /// <summary>Reads supported rules from the document stylesheets.</summary>
    /// <param name="document">The HTML document.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The stylesheet rules in source order.</returns>
    /// <exception cref="InvalidDataException">The stylesheets are larger than the editor accepts.</exception>
    private static List<StyleRule> ReadStylesheets(HtmlNode document, ControlResourceLimits limits)
    {
        var rules = new List<StyleRule>();
        long length = 0;
        foreach (var sheet in document.FindAll(new HtmlMatch("style")))
        {
            var text = sheet.TextContent;
            length += text.Length;
            if (length > limits.MaximumStylesheetCharacters)
            {
                throw new InvalidDataException("The document stylesheets are larger than the editor accepts.");
            }

            ReadRules(text, rules, limits.MaximumStylesheetRules);
        }

        return rules;
    }

    /// <summary>Reads simple CSS rules from a stylesheet.</summary>
    /// <param name="text">The stylesheet text.</param>
    /// <param name="rules">The destination rules.</param>
    /// <param name="maximumRules">The most rules that are accepted.</param>
    private static void ReadRules(string text, List<StyleRule> rules, int maximumRules)
    {
        var position = 0;
        while (position < text.Length)
        {
            var open = text.IndexOf('{', position);
            var close = open < 0 ? -1 : text.IndexOf('}', open);
            if (close < 0)
            {
                return;
            }

            var selectors = text[position..open].Replace("<!--", string.Empty, StringComparison.Ordinal).Trim();
            AddSelectors(selectors, ReadDeclarations(text[(open + 1)..close]), rules, maximumRules);
            position = close + 1;
        }
    }

    /// <summary>Splits a declaration block into its properties. A property that is repeated keeps its last value.</summary>
    /// <param name="block">The declaration block.</param>
    /// <returns>The properties, in the order their last values are written.</returns>
    private static List<CssDeclaration> ReadDeclarations(string block)
    {
        var declarations = new List<CssDeclaration>();
        foreach (var declaration in block.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = declaration.IndexOf(':', StringComparison.Ordinal);
            if (colon > 0)
            {
                declarations.Add(new(declaration[..colon].TrimEnd(), declaration[(colon + 1)..].TrimStart()));
            }
        }

        return KeepLast(declarations);
    }

    /// <summary>Keeps one value for each property, the last one.</summary>
    /// <param name="declarations">The declarations.</param>
    /// <returns>The kept declarations, in their order.</returns>
    private static List<CssDeclaration> KeepLast(List<CssDeclaration> declarations)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var kept = new List<CssDeclaration>();
        for (var index = declarations.Count - 1; index >= 0; index--)
        {
            if (seen.Add(declarations[index].Name))
            {
                kept.Add(declarations[index]);
            }
        }

        kept.Reverse();
        return kept;
    }

    /// <summary>Adds valid simple selectors for one declaration block.</summary>
    /// <param name="selectors">The comma separated selectors.</param>
    /// <param name="declarations">The declarations.</param>
    /// <param name="rules">The destination rules.</param>
    /// <param name="maximumRules">The most rules that are accepted.</param>
    /// <exception cref="InvalidDataException">There are more rules than the editor accepts.</exception>
    private static void AddSelectors(string selectors, List<CssDeclaration> declarations, List<StyleRule> rules, int maximumRules)
    {
        foreach (var selector in selectors.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (!IsSimpleSelector(selector) || CssCompoundSelector.Parse(selector) is not { } parsed)
            {
                continue;
            }

            if (rules.Count >= maximumRules)
            {
                throw new InvalidDataException("The document stylesheets have more rules than the editor accepts.");
            }

            var specificity = selector.Contains('.', StringComparison.Ordinal) ? ClassSpecificity : 1;
            if (selector.Contains('#', StringComparison.Ordinal))
            {
                specificity = IdSpecificity;
            }

            rules.Add(new(parsed, declarations, specificity, rules.Count));
        }
    }

    /// <summary>Inlines stylesheet declarations before the element's inline declarations.</summary>
    /// <param name="element">The destination element.</param>
    /// <param name="rules">The sorted rules.</param>
    /// <returns>The number of characters the stylesheets added.</returns>
    private static int InlineStyles(HtmlNode element, List<StyleRule> rules)
    {
        var declarations = new List<CssDeclaration>();
        foreach (var rule in rules)
        {
            if (rule.Selector.Matches(element))
            {
                declarations.AddRange(rule.Declarations);
            }
        }

        if (declarations.Count == 0)
        {
            return 0;
        }

        var style = new StringBuilder();
        foreach (var (name, value) in KeepLast(declarations))
        {
            _ = style.Append(name).Append(':').Append(value).Append(';');
        }

        var added = style.Length;
        _ = style.Append(element.GetAttribute(StyleAttribute));
        element.SetAttribute(StyleAttribute, style.ToString());
        return added;
    }

    /// <summary>Converts Word VML image references into standard inline images.</summary>
    /// <param name="document">The owner document.</param>
    /// <param name="element">The candidate Word image.</param>
    private static void ConvertWordImage(HtmlNode document, HtmlNode element)
    {
        if (!element.TagName.Equals("V:IMAGEDATA", StringComparison.OrdinalIgnoreCase)
            || element.GetAttribute("src") is not { } source
            || string.IsNullOrWhiteSpace(source)
            || element.Parent is not { } parent)
        {
            return;
        }

        var image = document.CreateElement("img");
        image.SetAttribute("src", source);

        // The image is found by a query below the root element, so its parent is an element.
        image.SetAttribute(StyleAttribute, element.ParentElement!.GetAttribute(StyleAttribute) ?? string.Empty);
        _ = parent.InsertBefore(image, element);

        // An HTML parser does not close this element at its slash, so whatever follows it is inside it and must be kept.
        while (element.FirstChild is { } child)
        {
            _ = parent.InsertBefore(child, element);
        }

        element.Remove();
    }

    /// <summary>
    /// Puts the text of each plaintext element in a span. A plaintext element is written with its text escaped, but is read without
    /// reading references, so the escapes would be drawn.
    /// </summary>
    /// <param name="document">The document that is about to be written.</param>
    private static void ReplacePlainTextElements(HtmlNode document)
    {
        foreach (var element in document.FindAll(new HtmlMatch("plaintext")))
        {
            // Inside a drawing or formula it is an element like any other, which can hold elements of its own.
            if (!element.IsHtmlElement)
            {
                continue;
            }

            var span = document.CreateElement("span");
            span.SetAttribute(StyleAttribute, element.GetAttribute(StyleAttribute) ?? string.Empty);
            span.TextContent = element.TextContent;
            _ = element.Parent!.ReplaceChild(span, element);
        }
    }

    /// <summary>Tests whether a selector belongs to the supported subset.</summary>
    /// <param name="selector">The selector.</param>
    /// <returns>Whether the selector is supported.</returns>
    private static bool IsSimpleSelector(string selector)
    {
        foreach (var character in selector)
        {
            if (!char.IsLetterOrDigit(character) && character is not ('.' or '#' or '-' or '_' or '*'))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>One stylesheet rule for one selector.</summary>
    /// <param name="Selector">The selector.</param>
    /// <param name="Declarations">The properties it sets.</param>
    /// <param name="Specificity">The specificity of the selector.</param>
    /// <param name="Order">The position in the stylesheets.</param>
    private readonly record struct StyleRule(CssCompoundSelector Selector, List<CssDeclaration> Declarations, int Specificity, int Order);
}
