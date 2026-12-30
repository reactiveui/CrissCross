// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="PlotDataPoint"/>.</summary>
public sealed class PlotDataPointPropertyTests
{
    /// <summary>Checks a point is its two values, so both count when points are compared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Point_IsItsTwoValues()
    {
        Gen.Select(PlotGenerators.Value, PlotGenerators.Value, static (x, y) => new PlotDataPoint(x, y)).Equality(static fields => fields
            .Compared(static (point, x) => point with { X = x }, PlotGenerators.Value)
            .Compared(static (point, y) => point with { Y = y }, PlotGenerators.Value));
        var point = new PlotDataPoint(0, 1);

        await Assert.That(point.X).IsEqualTo(0D);
        await Assert.That(point.Y).IsEqualTo(1D);
    }
}
