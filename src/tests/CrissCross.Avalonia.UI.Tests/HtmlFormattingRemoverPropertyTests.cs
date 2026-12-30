// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlFormattingRemover"/>.</summary>
public sealed class HtmlFormattingRemoverPropertyTests
{
    /// <summary>The longest word of a sample.</summary>
    private const int LongestWord = 12;

    /// <summary>Checks the selected letters leave the bold element and the rest stay in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remove_SplitsTheElementAroundTheSelection()
    {
        var cases = Gen.String[Gen.Char['a', 'z'], 1, LongestWord].SelectMany(static word => Gen.Int[0, word.Length - 1].SelectMany(
            start => Gen.Int[1, word.Length - start].Select(length => new Drawn<string, int, int>(word, start, length))));

        await Assert.That(() => cases.Sample(static item =>
        {
            var (word, start, length) = item;
            var expected = Bold(word[..start]) + word[start..(start + length)] + Bold(word[(start + length)..]);
            return HtmlFormattingRemover.Remove(Bold(word), start, length, ControlResourceLimits.Default) == expected;
        })).ThrowsNothing();
    }

    /// <summary>Writes letters in a bold element, or nothing when there are none.</summary>
    /// <param name="letters">The letters.</param>
    /// <returns>The markup.</returns>
    private static string Bold(string letters) => letters.Length == 0 ? string.Empty : $"<b>{letters}</b>";
}
