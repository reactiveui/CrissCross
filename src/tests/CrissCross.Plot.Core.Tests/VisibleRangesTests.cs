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

    /// <summary>Values that are not finite are left out, in an array and in a list, and none that are finite gives no limits.</summary>
    /// <param name="skip">How many values come before the run.</param>
    /// <param name="take">How many values the run has.</param>
    /// <param name="low">The lowest value, or a value that is not finite when there is none.</param>
    /// <param name="high">The highest value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, 5, -3D, 8D)]
    [Arguments(-1, 9, -3D, 8D)]
    [Arguments(2, 2, 8D, 8D)]
    [Arguments(1, 1, double.NaN, double.NaN)]
    [Arguments(5, 1, double.NaN, double.NaN)]
    [Arguments(0, -1, double.NaN, double.NaN)]
    public async Task GetExtrema_LeavesOutWhatIsNotFinite(int skip, int take, double low, double high)
    {
        double[] values = [-3, double.NaN, 8, double.PositiveInfinity, double.NegativeInfinity];
        List<double> list = [.. values];
        var expected = double.IsNaN(low) ? CoordinateRange.NoLimits : new(low, high);

        await Assert.That(VisibleRanges.GetExtrema(values, skip, take)).IsEqualTo(expected);
        await Assert.That(VisibleRanges.GetExtrema(list, skip, take)).IsEqualTo(expected);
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
        await Assert.That(VisibleRanges.GetLimits(new ArraySegment<Coordinates>(_all), 1, _middle.Length)).IsEqualTo(expected);
    }

    /// <summary>A run that takes nothing has no points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPoints_TakingNothing_IsEmpty() =>
        await Assert.That(VisibleRanges.GetPoints(_xs, _ys, 0, 0).Count).IsEqualTo(0);
}
