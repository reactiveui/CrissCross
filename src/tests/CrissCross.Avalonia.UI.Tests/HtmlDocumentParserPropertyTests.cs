// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlDocumentParser"/>.</summary>
public sealed class HtmlDocumentParserPropertyTests
{
    /// <summary>The attribute that text is kept in.</summary>
    private const string Title = "title";

    /// <summary>The levels a table and text add.</summary>
    private const int Extra = 2;

    /// <summary>The fewest elements that can be open.</summary>
    private const int FewestOpen = 3;

    /// <summary>The deepest limit of a sample.</summary>
    private const int DeepestLimit = 12;

    /// <summary>The most characters of a sample.</summary>
    private const int MostBytes = 200;

    /// <summary>The elements that content is read inside.</summary>
    private static readonly string[] Contexts =
        ["div", "td", "tr", "table", "tbody", "caption", "colgroup", "select", "textarea", "title", "style", "script", "plaintext", "template", "head", "body", "html", "frameset", "form"];

    /// <summary>The words that nest elements in documents of the next test.</summary>
    private static readonly string[] Nesting = ["div", "span", "b", "i", "p", "a", "li", "table", "td", "template", "svg", "g", "math", "select", "button", "object", "ruby"];

    /// <summary>Checks no characters make the parser fail, half of a surrogate pair and null characters included, and what it writes it reads again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_AcceptsAnyCharacters() =>
        await Assert.That(static () => Gen.Char.Array[0, MostBytes].Sample(static characters =>
        {
            var written = HtmlDocumentParser.Parse(characters).ToHtml();
            return HtmlDocumentParser.Parse(written).DocumentElement is not null;
        })).ThrowsNothing();

    /// <summary>Checks the content of a body is read as it is after a body tag, and that no element is said to come from a tag that is not there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParseBodyContent_ReadsAsAfterABodyTag() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(string.Empty, " ", "\uFEFF", "<!--a-->"), HtmlMarkupGenerators.Markup, string.Concat).Sample(static html =>
        {
            var expected = HtmlDocumentParser.Parse($"<body>{html}");
            var actual = HtmlDocumentParser.ParseBodyContent(html);
            var first = actual.Body?.FirstElementChild;
            return HtmlTreeText.Write(actual) == HtmlTreeText.Write(expected)
                && (first is null || first.SourceIndex < 0 || html[first.SourceIndex] == '<');
        })).ThrowsNothing();

    /// <summary>Checks any markup is read the same way from a string as from a part of a longer piece of text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_ReadsAStringAsAPartOfLongerText() =>
        await Assert.That(static () => HtmlMarkupGenerators.Markup.Sample(static html =>
        {
            var longer = $"<i>{html}</b>";
            var part = longer.AsSpan("<i>".Length, html.Length);
            return HtmlTreeText.Write(HtmlDocumentParser.Parse(html)) == HtmlTreeText.Write(HtmlDocumentParser.Parse(part));
        })).ThrowsNothing();

    /// <summary>Checks that writing a document a parser wrote, after reading it again, gives the same markup once it has settled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_WrittenDocumentsReadTheSame() =>
        await Assert.That(static () => Vocabulary.Html
            .Where(static html => !html.Contains("plaintext", StringComparison.OrdinalIgnoreCase))
            .Sample(static html =>
            {
                // A parser can move elements that a browser would not write where they are, so the first reading may still settle.
                var settled = HtmlDocumentParser.Parse(HtmlDocumentParser.Parse(html).ToHtml()).ToHtml();
                var again = HtmlDocumentParser.Parse(settled);
                return HtmlTreeText.Write(again) == HtmlTreeText.Write(HtmlDocumentParser.Parse(again.ToHtml()));
            })).ThrowsNothing();

    /// <summary>Checks the text of a document comes back through character references.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_GivesBackWrittenText() =>
        await Assert.That(static () => Gen.Select(HtmlMarkupGenerators.AnyText, HtmlMarkupGenerators.AnyText, Drawn.Of).Sample(static (text, value) =>
        {
            var expected = text.Replace("\0", string.Empty, StringComparison.Ordinal);
            var document = HtmlDocumentParser.Parse("<body><div>");
            var div = document.Body!.FirstElementChild!;
            div.TextContent = expected;
            div.SetAttribute(Title, value);

            var read = HtmlDocumentParser.Parse(Returns(document.ToHtml())).Body!.FirstElementChild!;
            return read.TextContent == Returns(expected) && read.GetAttribute(Title) == Returns(value.Replace('\0', '\uFFFD'));
        })).ThrowsNothing();

    /// <summary>Checks no more elements are open at once than the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_KeepsToTheDepthLimit() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(Nesting).Array[0, MostBytes], Gen.Int[1, DeepestLimit], Drawn.Of).Sample(static (names, limit) =>
        {
            var html = new StringBuilder();
            foreach (var name in names)
            {
                _ = html.Append('<').Append(name).Append('>').Append('x');
            }

            var document = HtmlDocumentParser.Parse(html.ToString(), limit);

            // A table adds the body and row that were left out, text sits one deeper than its element, and the limit is never under three.
            var allowed = Math.Max(FewestOpen, limit) + Extra;
            foreach (var node in document.Descendants())
            {
                var depth = 0;
                for (var parent = node.Parent; parent is { Kind: HtmlNodeKind.Element }; parent = parent.Parent)
                {
                    depth++;
                }

                if (depth > allowed)
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();

    /// <summary>Checks content can be read inside any element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParseFragment_AcceptsAnyMarkupInAnyElement() =>
        await Assert.That(static () => Gen.Select(HtmlMarkupGenerators.Markup, Gen.OneOf(Contexts), Drawn.Of)
            .Sample(static (html, name) =>
            {
                var document = HtmlDocumentParser.Parse(string.Empty);
                var element = document.CreateElement(name);
                element.InnerHtml = html;
                return element.OuterHtml.StartsWith($"<{name}", StringComparison.Ordinal);
            })).ThrowsNothing();

    /// <summary>Gives the line breaks a parser reads from the carriage returns of a source.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text with line feeds.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Returns(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
}
