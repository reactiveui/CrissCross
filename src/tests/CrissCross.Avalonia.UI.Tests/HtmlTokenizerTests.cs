// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlTokenizer"/>.</summary>
public sealed class HtmlTokenizerTests
{
    /// <summary>The length of a name that is longer than the tokenizer puts on the stack.</summary>
    private const int LongName = 100;

    /// <summary>Checks text, references and line breaks.</summary>
    /// <param name="html">The source.</param>
    /// <param name="expected">The text of the body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a\r\nb\rc\r", "a\nb\nc\n")]
    [Arguments("&amp;&lt;&gt;&quot;&nbsp;", "&<>\"\u00A0")]
    [Arguments("&notin;&notit;&acE;", "\u2209\u00ACit;\u223E\u0333")]
    [Arguments("&amp=1&ampx&zz;&", "&=1&x&zz;&")]
    [Arguments("&#65;&#x41;&#X41&#", "AAA&#")]
    [Arguments("&#x;&#;", "&#x;&#;")]
    [Arguments("&#0;&#xD800;&#x110000;&#99999999999999999999;", "\uFFFD\uFFFD\uFFFD\uFFFD")]
    [Arguments("&#x80;&#x81;&#x9F;", "\u20AC\u0081\u0178")]
    [Arguments("\uFEFFa\uFEFF", "a\uFEFF")]
    [Arguments("<", "<")]
    [Arguments("x</", "x</")]
    [Arguments("<1></>", "<1>")]
    public async Task Read_ReadsText(string html, string expected) =>
        await Assert.That(HtmlDocumentParser.Parse(html).Body!.TextContent).IsEqualTo(expected);

    /// <summary>Checks the names and values of attributes.</summary>
    /// <param name="html">A tag.</param>
    /// <param name="expected">The element as a tree.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<a b>", "a b=()")]
    [Arguments("<A B=C D='e' F=\"g\">", "a b=C d=e f=g()")]
    [Arguments("<a =b c = d>", "a =b= c=d()")]
    [Arguments("<a b= >", "a b=()")]
    [Arguments("<a/b/ c=1/>", "a b= c=1/()")]
    [Arguments("<a b=1 B=2>", "a b=1()")]
    [Arguments("<a b='&amp;&amp=&ampz&notit;&amp;x'>", "a b=&&amp=&ampz&notit;&x()")]
    [Arguments("<a b='\r\n\0'>", "a b=\n\uFFFD()")]
    [Arguments("<a \0=1>", "a \uFFFD=1()")]
    public async Task Read_ReadsAttributes(string html, string expected) =>
        await Assert.That(HtmlTreeText.Write(HtmlDocumentParser.Parse($"<body>{html}").Body!.FirstElementChild!)).IsEqualTo(expected);

    /// <summary>Checks the names of tags are put in small letters, however long they are and whatever they hold.</summary>
    /// <param name="html">A tag.</param>
    /// <param name="expected">The name of the element.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<DIV>", "div")]
    [Arguments("<Custom-Tag>", "custom-tag")]
    [Arguments("<D\0V>", "d\uFFFDv")]
    [Arguments("<D\u00C9>", "d\u00C9")]
    public async Task Read_PutsNamesInSmallLetters(string html, string expected) =>
        await Assert.That(HtmlDocumentParser.Parse($"<body>{html}").Body!.FirstElementChild!.LocalName).IsEqualTo(expected);

    /// <summary>Checks a name too long for the stack is put in small letters too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_PutsALongNameInSmallLetters()
    {
        var name = new string('A', LongName);

        await Assert.That(HtmlDocumentParser.Parse($"<body><{name}>").Body!.FirstElementChild!.LocalName).IsEqualTo(name.ToLowerInvariant());
    }

    /// <summary>Checks text between two tags is one node, whatever references and line breaks it holds.</summary>
    /// <param name="html">The source.</param>
    /// <param name="expected">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a&amp;b\r\nc\rd&lt;", "a&b\nc\nd<")]
    [Arguments("&amp;", "&")]
    [Arguments("\r", "\n")]
    [Arguments("a\r", "a\n")]
    [Arguments("a&amp;", "a&")]
    [Arguments("a&amp;b<i></i>", "a&b")]
    public async Task Read_GivesTextBetweenTagsInOnePiece(string html, string expected)
    {
        var first = HtmlDocumentParser.Parse($"<body><p>{html}").Body!.FirstElementChild!.FirstChild!;

        await Assert.That(first.IsText).IsTrue();
        await Assert.That(first.Data).IsEqualTo(expected);
    }

    /// <summary>Checks tags and values the source ends inside are dropped.</summary>
    /// <param name="html">The source.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<a")]
    [Arguments("<a b")]
    [Arguments("<a b=")]
    [Arguments("<a b='c")]
    [Arguments("<a b=c")]
    [Arguments("</a")]
    [Arguments("<a/")]
    public async Task Read_DropsATagThatDoesNotEnd(string html) =>
        await Assert.That(HtmlDocumentParser.Parse($"<body>{html}").Body!.InnerHtml).IsEmpty();

    /// <summary>Checks comments and the things that are read as comments.</summary>
    /// <param name="html">The source.</param>
    /// <param name="expected">The text of the first comment.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<!--a-->", "a")]
    [Arguments("<!---->", "")]
    [Arguments("<!-->", "")]
    [Arguments("<!--->", "")]
    [Arguments("<!--a--!>", "a")]
    [Arguments("<!--a---->", "a--")]
    [Arguments("<!--a--b-->", "a--b")]
    [Arguments("<!--a", "a")]
    [Arguments("<!--a-", "a")]
    [Arguments("<!--a--", "a")]
    [Arguments("<!--a--!", "a")]
    [Arguments("<!--\r\n\0-->", "\n\uFFFD")]
    [Arguments("<!a>", "a")]
    [Arguments("<!a", "a")]
    [Arguments("<?a?>", "?a?")]
    [Arguments("</ a>", " a")]
    public async Task Read_ReadsComments(string html, string expected) =>
        await Assert.That(HtmlDocumentParser.Parse(html).FirstChild!.Data).IsEqualTo(expected);

    /// <summary>Checks the text of elements in which tags are not read.</summary>
    /// <param name="html">The source.</param>
    /// <param name="expected">The text of the first element of the head or body.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<style></a></stylex></style >x", "</a></stylex>")]
    [Arguments("<style>a<\r\n\0</style>", "a<\n\uFFFD")]
    [Arguments("<style></style>", "")]
    [Arguments("<title>&amp;<b></TITLE>", "&<b>")]
    [Arguments("<title>\r\n\0&lt;</title", "\n\uFFFD<</title")]
    [Arguments("<script><!--a--></script>", "<!--a-->")]
    [Arguments("<script><!--<script></script></script>", "<!--<script></script>")]
    [Arguments("<script><!--<script>--></script>", "<!--<script>-->")]
    [Arguments("<script><!--<script></script>--></script>", "<!--<script></script>-->")]
    [Arguments("<script><!--></script>", "<!-->")]
    [Arguments("<script><!--</script>", "<!--")]
    [Arguments("<script>-->a<script></script>", "-->a<script>")]
    [Arguments("<script></script>", "")]
    [Arguments("<script>a", "a")]
    [Arguments("<xmp></xmp>", "")]
    [Arguments("<plaintext>a\r\n\0</plaintext>", "a\n\uFFFD</plaintext>")]
    public async Task Read_ReadsRawText(string html, string expected)
    {
        var document = HtmlDocumentParser.Parse(html);
        var element = document.Head!.FirstElementChild ?? document.Body!.FirstElementChild!;

        await Assert.That(element.TextContent).IsEqualTo(expected);
    }

    /// <summary>Checks document types and whether they leave a document in quirks mode, where a table stays in a paragraph.</summary>
    /// <param name="type">The document type.</param>
    /// <param name="isQuirks">Whether the document is in quirks mode.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<!DOCTYPE html>", false)]
    [Arguments("<!doctype HTML >", false)]
    [Arguments("<!DOCTYPE>", true)]
    [Arguments("<!DOCTYPE x>", true)]
    [Arguments("<!DOCTYPE html PUBLIC>", true)]
    [Arguments("<!DOCTYPE html bogus>", true)]
    [Arguments("<!DOCTYPE html SYSTEM 'about:legacy-compat'>", false)]
    public async Task Read_ReadsDocumentTypes(string type, bool isQuirks)
    {
        // Only in quirks mode does a table open inside a paragraph.
        var paragraph = HtmlDocumentParser.Parse($"{type}<p><table></table>").Body!.FirstElementChild!;

        await Assert.That(paragraph.FirstElementChild is not null).IsEqualTo(isQuirks);
    }

    /// <summary>Checks the position of a tag is its index in the source, after characters of one and of two units and a line break.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_GivesPositionsAsIndexesIntoTheSource()
    {
        const string source = "\u00E9\U0001F600<a>\r\n<b>";
        var document = HtmlDocumentParser.Parse(source.AsSpan());

        await Assert.That(document.FindFirst(new HtmlMatch("a"))!.SourceIndex).IsEqualTo(source.IndexOf("<a>", StringComparison.Ordinal));
        await Assert.That(document.FindFirst(new HtmlMatch("b"))!.SourceIndex).IsEqualTo(source.IndexOf("<b>", StringComparison.Ordinal));
    }
}
