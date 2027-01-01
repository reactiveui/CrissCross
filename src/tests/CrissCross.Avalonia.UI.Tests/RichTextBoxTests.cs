// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for the text element walk of <see cref="RichTextBox"/>.</summary>
public sealed class RichTextBoxTests
{
    /// <summary>The next boundary never splits a grapheme.</summary>
    /// <param name="text">The text.</param>
    /// <param name="caret">The position.</param>
    /// <param name="back">Whether to seek backward.</param>
    /// <param name="expected">The boundary.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", 0, true, 0)]
    [Arguments("", 0, false, 0)]
    [Arguments("abc", 2, true, 1)]
    [Arguments("abc", 2, false, 3)]
    [Arguments("ae\u0301b", 3, true, 1)]
    [Arguments("ae\u0301b", 1, false, 3)]
    [Arguments("a\r\nb", 3, true, 1)]
    [Arguments("ab\ncd\n", 6, true, 5)]
    [Arguments("ab\ncd", 3, true, 2)]
    public async Task AdjacentTextElement_FindsTheBoundary(string text, int caret, bool back, int expected) =>
        await Assert.That(RichTextBox.AdjacentTextElement(text, caret, back, text.Length)).IsEqualTo(expected);
}
