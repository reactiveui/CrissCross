// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>GrayscaleReversed</c>.</summary>
public sealed class GrayscaleReversedPropertyTests
{
    /// <summary>Checks the <c>Colormaps.GrayscaleReversed</c> colormap holds its end colors past its ends and is clear for no position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColor_HoldsTheEnds()
    {
        var checks = PropertyCheck.Holds(ColorSetChecks.Positions, static position =>
            ColorSetChecks.Clamps(new Colormaps.GrayscaleReversed(), new Colormaps.GrayscaleReversed(), position));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
