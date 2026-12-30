// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the frame of an axis over generated widths.</summary>
public sealed partial class AxisDrawingPropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Side = 200;

    /// <summary>Verifies a plot with frame lines of any width can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Frames_OfAnyWidth_AreDrawn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, 4], static width =>
        {
            using var plot = new Plot();
            plot.Axes.FrameWidth(width);

            return plot.GetImage(Side, Side).GetImageBytes().Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
