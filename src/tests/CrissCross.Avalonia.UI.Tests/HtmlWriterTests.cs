// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlWriter"/>.</summary>
public sealed class HtmlWriterTests
{
    /// <summary>Checks what is escaped in text and in values, and what is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_EscapesByWhereTheTextIs()
    {
        var document = HtmlDocumentParser.Parse(string.Empty);
        var body = document.Body!;
        var element = body.AppendChild(document.CreateElement("p"));
        element.SetAttribute("title", "&<>\"'\u00A0\u00C2\u00A9");
        element.TextContent = "&<>\"'\u00A0\u00C2\u00A9";
        var style = body.AppendChild(document.CreateElement("style"));
        style.TextContent = "&<>";

        await Assert.That(body.InnerHtml).IsEqualTo(
            "<p title=\"&amp;&lt;&gt;&quot;'&nbsp;\u00C2\u00A9\">&amp;&lt;&gt;\"'&nbsp;\u00C2\u00A9</p><style>&<></style>");
    }

    /// <summary>Checks a document is written with its type, and half of a surrogate pair is kept as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteString_WritesADocumentAndKeepsHalfASurrogatePair()
    {
        var document = HtmlDocumentParser.Parse("<!DOCTYPE html><p>\uD800x\uDC00</p>");

        await Assert.That(HtmlWriter.WriteString(document.Body!.FirstElementChild!, includeSelf: false)).IsEqualTo("\uD800x\uDC00");
        await Assert.That(HtmlWriter.WriteString(document, includeSelf: true))
            .IsEqualTo("<!DOCTYPE html><html><head></head><body><p>\uD800x\uDC00</p></body></html>");
        await Assert.That(static () => HtmlWriter.WriteString(null!, true)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a template is written with its content, however the templates are nested and whichever node is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_WritesTheContentOfTemplates()
    {
        const string markup = "<template><b>a</b><template><i>c</i></template>d</template><p>e</p>";
        var body = HtmlDocumentParser.Parse($"<body>{markup}").Body!;
        var outer = body.FirstElementChild!;
        var inner = outer.TemplateContent!.FirstElementChild!.NextElementSibling!;

        await Assert.That(body.InnerHtml).IsEqualTo(markup);
        await Assert.That(outer.OuterHtml).IsEqualTo("<template><b>a</b><template><i>c</i></template>d</template>");
        await Assert.That(outer.InnerHtml).IsEqualTo("<b>a</b><template><i>c</i></template>d");
        await Assert.That(inner.OuterHtml).IsEqualTo("<template><i>c</i></template>");
        await Assert.That(outer.TemplateContent!.ToHtml()).IsEqualTo("<b>a</b><template><i>c</i></template>d");
    }

    /// <summary>Checks only the node that is asked for is written, and not the nodes beside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_WritesOnlyTheNodeAskedFor()
    {
        var body = HtmlDocumentParser.Parse("<p>a<br><i></i><!--c--></p><p>b</p>").Body!;
        var first = body.FirstElementChild!;

        await Assert.That(first.OuterHtml).IsEqualTo("<p>a<br><i></i><!--c--></p>");
        await Assert.That(first.InnerHtml).IsEqualTo("a<br><i></i><!--c-->");
        await Assert.That(first.FirstChild!.ToHtml()).IsEqualTo("a");
        await Assert.That(first.FirstElementChild!.ToHtml()).IsEqualTo("<br>");
        await Assert.That(first.FirstElementChild!.NextElementSibling!.ToHtml()).IsEqualTo("<i></i>");
        await Assert.That(body.Document.CreateElement("p").InnerHtml).IsEmpty();
    }

    /// <summary>Checks a holder of nodes that is put inside an element is written as the nodes it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_WritesAHolderAsWhatItHolds()
    {
        var document = HtmlDocumentParser.Parse(string.Empty);
        var element = document.CreateElement("p");
        var holder = document.CreateFragment();
        _ = holder.AppendChild(document.CreateText("a"));
        _ = holder.AppendChild(document.CreateElement("b"));
        var empty = document.CreateFragment();
        element.Link(holder, null);
        element.Link(empty, null);

        await Assert.That(element.OuterHtml).IsEqualTo("<p>a<b></b></p>");
    }

    /// <summary>Checks a line break that a parser would drop is doubled.</summary>
    /// <param name="name">The element.</param>
    /// <param name="expected">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("pre", "<pre>\n\na</pre>")]
    [Arguments("textarea", "<textarea>\n\na</textarea>")]
    [Arguments("listing", "<listing>\n\na</listing>")]
    [Arguments("div", "<div>\na</div>")]
    public async Task Write_KeepsAFirstLineBreak(string name, string expected)
    {
        var element = HtmlDocumentParser.Parse(string.Empty).CreateElement(name);
        element.TextContent = "\na";

        await Assert.That(element.ToHtml()).IsEqualTo(expected);
    }
}
