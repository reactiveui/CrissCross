// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlClipboardUtilities</c>.</summary>
public sealed partial class HtmlClipboardUtilitiesTests
{
    /// <summary>Verifies that HTML clipboard envelopes round-trip Unicode fragments.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HtmlClipboardEnvelope_RoundTripsUnicodeFragment()
    {
        const string fragment = "<strong>CrissCross \u00A9</strong>"; // copyright sign

        var clipboardHtml = HtmlClipboardUtilities.CreateClipboardHtml(fragment);
        var extracted = HtmlClipboardUtilities.ExtractFragment(clipboardHtml);

        await Assert.That(clipboardHtml).Contains("StartHTML:");
        await Assert.That(clipboardHtml).Contains("StartFragment:");
        await Assert.That(extracted).IsEqualTo(fragment);
    }

    /// <summary>Verifies empty and plain clipboard payload handling.</summary>
    /// <param name="payload">The clipboard payload.</param>
    /// <param name="expected">The expected fragment.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(null, "")]
    [Arguments("   ", "")]
    [Arguments("plain html", "plain html")]
    public async Task HtmlClipboardEnvelope_HandlesEmptyAndUnwrappedPayloads(string? payload, string expected)
    {
        var extracted = HtmlClipboardUtilities.ExtractFragment(payload!);

        await Assert.That(extracted).IsEqualTo(expected);
    }

    /// <summary>Verifies that an empty fragment survives a Windows HTML clipboard round trip.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HtmlClipboardEnvelope_RoundTripsEmptyFragment()
    {
        var clipboardHtml = HtmlClipboardUtilities.CreateClipboardHtml(string.Empty);

        await Assert.That(HtmlClipboardUtilities.ExtractFragment(clipboardHtml)).IsEmpty();
    }

    /// <summary>Verifies numeric offsets when a producer omits the optional fragment comments.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HtmlClipboardEnvelope_UsesNumericOffsetsWithoutMarkers()
    {
        const int fragmentStartOffset = 60;
        const int fragmentEndOffset = 63;

        var header =
            $"StartFragment:{fragmentStartOffset:0000000000}\r\n"
            + $"EndFragment:{fragmentEndOffset:0000000000}\r\n";
        var payload = $"{header.PadRight(fragmentStartOffset)}abc";

        await Assert.That(HtmlClipboardUtilities.ExtractFragment(payload)).IsEqualTo("abc");
    }

    /// <summary>Verifies malformed numeric offsets leave the original payload unchanged.</summary>
    /// <param name="payload">The malformed payload.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("StartFragment:x\r\nEndFragment:3\r\nabc")]
    [Arguments("StartFragment:999999999999999999999\r\nEndFragment:3\r\nabc")]
    [Arguments("StartFragment:9\r\nEndFragment:3\r\nabc")]
    public async Task HtmlClipboardEnvelope_PreservesMalformedOffsetPayload(string payload) => await Assert.That(HtmlClipboardUtilities.ExtractFragment(payload)).IsEqualTo(payload);

    /// <summary>Verifies plain text is HTML encoded and all newline forms become breaks.</summary>
    /// <param name="text">The plain text.</param>
    /// <param name="expected">The expected HTML.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(null, "")]
    [Arguments("", "")]
    [Arguments("<&>\r\nA\nB\rC", "&lt;&amp;&gt;<br />A<br />B<br />C")]
    public async Task HtmlClipboardEnvelope_EncodesPlainText(string? text, string expected) => await Assert.That(HtmlClipboardUtilities.EncodePlainText(text)).IsEqualTo(expected);
}
