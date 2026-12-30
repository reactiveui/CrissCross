// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the reading of the rendered run of a source.</summary>
public sealed class VisibleRangesPropertyTests
{
    /// <summary>Values with a run inside them.</summary>
    private static readonly Gen<Drawn<int[], int, int>> _runs =
        from values in Gen.Int[-100, 100].Array[1, 20]
        from skip in Gen.Int[0, values.Length - 1]
        from take in Gen.Int[1, values.Length - skip]
        select Drawn.Of(values, skip, take);

    /// <summary>The range of a run is its lowest and highest value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetExtrema_CoversTheRun() =>
        await Assert.That(PropertyCheck.Holds(_runs, static input =>
        {
            var run = input.First.AsSpan(input.Second, input.Third).ToArray();
            Array.Sort(run);
            var range = VisibleRanges.GetExtrema(input.First, input.Second, input.Third);
            return range.Min.CompareTo(run[0]) == 0 && range.Max.CompareTo(run[^1]) == 0;
        })).IsGreaterThan(0);

    /// <summary>The points and limits of a run are those of its own values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPointsAndLimits_ReadTheRun() =>
        await Assert.That(PropertyCheck.Holds(_runs, static input =>
        {
            var (values, skip, take) = input;
            var all = new Coordinates[values.Length];
            var ys = new int[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                ys[i] = -values[i];
                all[i] = new(values[i], ys[i]);
            }

            var points = VisibleRanges.GetPoints(values, ys, skip, take);
            var limits = VisibleRanges.GetLimits(all, skip, take);
            var left = double.PositiveInfinity;
            var right = double.NegativeInfinity;
            for (var i = 0; i < take; i++)
            {
                if (points[i] != all[skip + i])
                {
                    return false;
                }

                left = Math.Min(left, values[skip + i]);
                right = Math.Max(right, values[skip + i]);
            }

            return points.Count == take
                && limits.Left.CompareTo(left) == 0
                && limits.Right.CompareTo(right) == 0
                && limits.Bottom.CompareTo(-right) == 0
                && limits.Top.CompareTo(-left) == 0;
        })).IsGreaterThan(0);
}
