// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlTokenizer"/>.</summary>
public sealed class HtmlTokenizerPropertyTests
{
    /// <summary>Checks a text element gives back any text that does not end it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_GivesBackRawText() =>
        await Assert.That(static () => Gen.String["<>/!-& stylecrip\n"].Where(static text => !text.Contains("</style", StringComparison.OrdinalIgnoreCase)).Sample(static text =>
        {
            var document = HtmlDocumentParser.Parse($"<style>{text}</style>");
            return document.Head!.FirstElementChild!.TextContent == text;
        })).ThrowsNothing();

    /// <summary>Checks a script of any text is followed by what comes after its end tag or holds all of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_EndsAScriptOnce() =>
        await Assert.That(static () => Gen.OneOf("<!--", "-->", "<script>", "</script>", "<", "-", "a", " ").Array[0, 12].Sample(static parts =>
        {
            var source = string.Concat(parts);
            var script = HtmlDocumentParser.Parse($"<script>{source}").Head!.FirstElementChild!.TextContent;
            return source.StartsWith(script, StringComparison.Ordinal);
        })).ThrowsNothing();
}
