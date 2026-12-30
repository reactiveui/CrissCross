// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlMarkup"/>.</summary>
public sealed class HtmlMarkupTests
{
    /// <summary>Checks where a piece of markup ends, hidden content included.</summary>
    /// <param name="source">The markup followed by one visible letter.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<b>x")]
    [Arguments("<!-- a > b -->x")]
    [Arguments("<!-- a --!>x")]
    [Arguments("<script>if (a < b) {}</script>x")]
    [Arguments("<head><meta><title>t</title></head>x")]
    [Arguments("<head><base>x")]
    [Arguments("<pre>\r\nx")]
    [Arguments("<a title='>'>x")]
    public async Task GetEnd_StopsBeforeTheVisibleText(string source) =>
        await Assert.That(HtmlMarkup.GetEnd(source, 0)).IsEqualTo(source.Length - 1);

    /// <summary>Checks markup without an end runs to the end of the source.</summary>
    /// <param name="source">Unfinished markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<a title='x")]
    [Arguments("<!-- x")]
    [Arguments("<style>x")]
    public async Task GetEnd_OfUnfinishedMarkup_IsTheSourceEnd(string source) =>
        await Assert.That(HtmlMarkup.GetEnd(source, 0)).IsEqualTo(source.Length);

    /// <summary>Checks which sources are whole documents and which tags are pictures.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DocumentsAndPictures_AreRecognised()
    {
        await Assert.That(HtmlMarkup.IsDocument("  <!DOCTYPE html>")).IsTrue();
        await Assert.That(HtmlMarkup.IsDocument("<bodyx>")).IsFalse();
        await Assert.That(HtmlMarkup.IsPicture("<img src=a.png>", 0)).IsTrue();
        await Assert.That(HtmlMarkup.IsPicture("<img alt=a>", 0)).IsFalse();
        await Assert.That(HtmlMarkup.IsPicture("</img>", 0)).IsFalse();
        await Assert.That(HtmlMarkup.IsMarkup("a < b", "a ".Length)).IsFalse();
    }
}
