// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Checks the rules of <see cref="Brushes"/> over generated input.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class BrushesPropertyTests
{
    /// <summary>The number of inputs tried.</summary>
    private const int Iterations = 200;

    /// <summary>Checks that any color comes back unchanged from its text, as a color and as the color of a brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToHex_GivesTextThatNamesTheSameColor()
    {
        var tried = 0;

        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Windows.UI.Color.FromArgb).Sample(
            color =>
            {
                tried++;
                var text = Brushes.ToHex(color);
                return Brushes.ToColor(text) == color && Brushes.Of(text).Color == color;
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }
}
