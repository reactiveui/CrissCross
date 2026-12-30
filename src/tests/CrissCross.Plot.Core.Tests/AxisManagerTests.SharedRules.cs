// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks setting the ends of an axis.</summary>
public sealed partial class AxisManagerTests
{
    /// <summary>Checks both ends are kept as given and give the axis a range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetEnds_SetsBothEnds()
    {
        const double Left = 8;
        const double Right = 3;
        using var plot = new Plot();
        var axis = plot.Axes.Bottom;

        var hasRange = AxisManager.SetEnds(axis, Left, Right);

        await Assert.That(hasRange).IsTrue();
        await Assert.That(axis.Min).IsEqualTo(Left);
        await Assert.That(axis.Max).IsEqualTo(Right);
    }

    /// <summary>Checks an end that is not a number leaves the axis without a range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetEnds_WithoutANumber_HasNoRange()
    {
        using var plot = new Plot();

        await Assert.That(AxisManager.SetEnds(plot.Axes.Left, double.NaN, 1)).IsFalse();
    }
}
