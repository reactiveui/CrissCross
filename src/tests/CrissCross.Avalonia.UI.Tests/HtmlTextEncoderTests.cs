// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlTextEncoder"/>.</summary>
public sealed class HtmlTextEncoderTests
{
    /// <summary>Checks each kind of character is written so that HTML reads it back.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The HTML.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments("plain text", "plain text")]
    [Arguments("<a href=\"b\">'c' & d</a>", "&lt;a href=&quot;b&quot;&gt;&#39;c&#39; &amp; d&lt;/a&gt;")]
    [Arguments("caf\u00E9 & \U0001F600", "caf&#233; &amp; &#128512;")]
    public async Task Text_IsWrittenForHtml(string text, string expected)
    {
        var fromText = new StringBuilder();
        var fromBuffer = new StringBuilder();
        HtmlTextEncoder.Append(fromText, text);
        HtmlTextEncoder.Append(fromBuffer, new StringBuilder(text));

        await Assert.That(fromText.ToString()).IsEqualTo(expected);
        await Assert.That(fromBuffer.ToString()).IsEqualTo(expected);
    }
}
