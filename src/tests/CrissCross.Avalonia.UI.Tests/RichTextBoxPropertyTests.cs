// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for the text element walk of <see cref="RichTextBox"/>.</summary>
public sealed class RichTextBoxPropertyTests
{
    /// <summary>The walk agrees with the boundaries of the whole text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AdjacentTextElement_MatchesTheWholeTextBoundaries() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char["ab \n\r\u0301\u200D\uD83D\uDE00"], 0, 12], Gen.Int[0, 12], Gen.Bool, Drawn.Of).Sample(
            static (text, position, back) =>
            {
                var caret = Math.Min(position, text.Length);
                var boundaries = StringInfo.ParseCombiningCharacters(text);
                var before = 0;
                var after = text.Length;
                for (var i = boundaries.Length - 1; i >= 0; i--)
                {
                    after = boundaries[i] > caret ? boundaries[i] : after;
                }

                for (var i = 0; i < boundaries.Length; i++)
                {
                    before = boundaries[i] < caret ? boundaries[i] : before;
                }

                var expected = back ? before : after;
                return RichTextBox.AdjacentTextElement(text, caret, back, text.Length) == expected;
            })).ThrowsNothing();
}
