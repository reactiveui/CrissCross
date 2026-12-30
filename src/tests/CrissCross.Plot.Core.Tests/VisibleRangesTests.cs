// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the reading of the rendered run of a source.</summary>
public sealed class VisibleRangesTests
{
    /// <summary>The horizontal values.</summary>
    private static readonly int[] _xs = [1, 2, 3, 4];

    /// <summary>The vertical values.</summary>
    private static readonly double[] _ys = [40, -5, 7, 100];

    /// <summary>The middle two points.</summary>
    private static readonly Coordinates[] _middle = [new(2, -5), new(3, 7)];

    /// <summary>All the points.</summary>
    private static readonly Coordinates[] _all = [new(1, 40), new(2, -5), new(3, 7), new(4, 100)];

    /// <summary>The range covers only the run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetExtrema_CoversOnlyTheRun()
    {
        const double Low = -5;
        const double High = 7;

        var range = VisibleRanges.GetExtrema(_ys, 1, _middle.Length);

        using (Assert.Multiple())
        {
            await Assert.That(range.Min).IsEqualTo(Low);
            await Assert.That(range.Max).IsEqualTo(High);
        }
    }

    /// <summary>The points are those of the run, paired from the two columns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPoints_PairsTheRun()
    {
        var points = VisibleRanges.GetPoints(_xs, _ys, 1, _middle.Length);

        using (Assert.Multiple())
        {
            await Assert.That(points.Count).IsEqualTo(_middle.Length);
            await Assert.That(points[0]).IsEqualTo(_middle[0]);
            await Assert.That(points[1]).IsEqualTo(_middle[1]);
        }
    }

    /// <summary>The limits cover only the run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_CoversOnlyTheRun()
    {
        const double Left = 2;
        const double Right = 3;
        const double Bottom = -5;
        const double Top = 7;
        AxisLimits expected = new(Left, Right, Bottom, Top);

        await Assert.That(VisibleRanges.GetLimits(_all, 1, _middle.Length)).IsEqualTo(expected);
    }

    /// <summary>A run that takes nothing has no points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPoints_TakingNothing_IsEmpty() =>
        await Assert.That(VisibleRanges.GetPoints(_xs, _ys, 0, 0).Count).IsEqualTo(0);
}
