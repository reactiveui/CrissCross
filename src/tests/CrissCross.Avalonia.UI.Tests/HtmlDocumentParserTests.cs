// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlDocumentParser"/>.</summary>
public sealed class HtmlDocumentParserTests
{
    /// <summary>A great many levels of nesting.</summary>
    private const int Deep = 100_000;

    /// <summary>Checks a document is read from a string and from part of one, with or without a byte order mark.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_ReadsStringsAndPartsOfStrings()
    {
        const string paragraph = "<p>a</p>";

        await Assert.That(HtmlDocumentParser.Parse("<p>a").Body!.InnerHtml).IsEqualTo(paragraph);
        await Assert.That(HtmlDocumentParser.Parse("\uFEFF<p>a").Body!.InnerHtml).IsEqualTo(paragraph);
        await Assert.That(HtmlDocumentParser.Parse("xx<p>a".AsSpan("xx".Length)).Body!.InnerHtml).IsEqualTo(paragraph);
        await Assert.That(static () => HtmlDocumentParser.Parse((string)null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => HtmlDocumentParser.ParseFragment("a", null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a very deep document is read and written without using up the stack.</summary>
    /// <param name="name">The element that is repeated.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("div")]
    [Arguments("b")]
    [Arguments("table")]
    [Arguments("template")]
    [Arguments("svg")]
    public async Task Parse_ReadsAnyDepth(string name)
    {
        var html = new System.Text.StringBuilder();
        for (var i = 0; i < Deep; i++)
        {
            _ = html.Append('<').Append(name).Append('>');
        }

        var written = HtmlDocumentParser.Parse(html.ToString()).ToHtml();

        await Assert.That(written).Contains($"<{name}>");
    }
}
