// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelPadding</c>.</summary>
public sealed class PixelPaddingPropertyTests
{
    /// <summary>Checks padding and sizes add up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Sizes_AndPadding_AddUp()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n => CoordinateMathCases.Padding(n.First, n.Second) && CoordinateMathCases.Sizes(n.First, n.Second));

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Drawn.Of(PixelSize.Zero.Area, float.IsNaN(PixelSize.NaN.Width), float.IsPositiveInfinity(PixelSize.Infinity.Height))).IsEqualTo(Drawn.Of(0F, true, true));
        await Assert.That(PixelPadding.Zero.Horizontal).IsEqualTo(0F);
    }
}
