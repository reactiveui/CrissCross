// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FractionRect</c>.</summary>
public sealed partial class FractionRectPropertyTests
{
    /// <summary>The parts a side is split into.</summary>
    private const int Parts = 8;

    /// <summary>The width of the rectangle split.</summary>
    private const int Wide = 800;

    /// <summary>The height of the rectangle split.</summary>
    private const int Tall = 400;

    /// <summary>Checks a fraction takes that share of a rectangle and compares by its four parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelRect_TakesTheShare()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 7], Gen.Int[0, 7], Gen.Int[1, 8], Gen.Int[1, 8], Drawn.Of), static input =>
        {
            var (left, top, width, height) = input;
            const double Eighth = 0.125;
            FractionRect part = new(left * Eighth, top * Eighth, Math.Min(width, Parts - left) * Eighth, Math.Min(height, Parts - top) * Eighth);
            var same = new FractionRect(part.Left, part.Top, part.Width, part.Height);
            var rect = part.GetPixelRect(Wide, Tall);
            PixelRect expected = new((float)(part.Left * Wide), (float)((part.Left + part.Width) * Wide), (float)((part.Top + part.Height) * Tall), (float)(part.Top * Tall));
            return part == same && (part != same).Equals(false) && part.Equals((object)same) && part.GetHashCode() == same.GetHashCode()
                && !part.Equals((object)left)
                && (part == FractionRect.Full) == (part.Width.CompareTo(1) == 0 && part.Height.CompareTo(1) == 0)
                && rect == expected;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
