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

/// <summary>Tests for <c>RichTextViewGeometry</c>.</summary>
public sealed class RichTextViewGeometryPropertyTests
{
    /// <summary>The longest text tried.</summary>
    private const int LongestText = 30;

    /// <summary>The furthest point tried.</summary>
    private const int Furthest = 500;

    /// <summary>The largest font size tried.</summary>
    private const int LargestFont = 60;

    /// <summary>Checks an estimated position is always inside the text, and a letter has a size.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task EstimatePosition_StaysInsideTheText() =>
        await Assert.That(static () => Gen.Select(
            Gen.String[Gen.OneOf(Gen.Char['a', 'z'], Gen.Const('\n')), 0, LongestText],
            Gen.Int[-Furthest, Furthest],
            Gen.Int[-Furthest, Furthest],
            Gen.Int[0, LargestFont],
            Drawn.Of).Sample(static (text, x, y, font) =>
        {
            var letter = RichTextViewGeometry.EstimateLetterSize(font);
            var position = RichTextViewGeometry.EstimatePosition(text, new(x, y), font);
            return letter.Width >= 1 && letter.Height >= 1 && position >= 0 && position <= text.Length;
        })).ThrowsNothing();
}
