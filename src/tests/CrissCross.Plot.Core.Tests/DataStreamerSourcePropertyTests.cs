// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataStreamerSource</c>.</summary>
public sealed partial class DataStreamerSourcePropertyTests
{
    /// <summary>Checks a streamer source keeps the newest values in a ring, and counts all it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StreamerSource_KeepsTheNewestValues()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[1, DataSourceContractCases.Maximum],
            DataSourceContractCases.Heights,
            Gen.Int[1, DataSourceContractCases.Two * DataSourceContractCases.Two],
            Drawn.Of),
            static input =>
        {
            var (length, values, period) = input;
            var source = new DataStreamerSource(new double[length]) { SamplePeriod = period };
            source.Add(values[0]);
            var rest = new List<double>(values);
            rest.RemoveAt(0);
            source.AddRange(rest);
            var (low, high) = DataSourceContractCases.Extremes(values, 0, values.Length - 1);
            var newest = (values.Length - 1) % length;
            var kept = source.Length == length && source.CountTotal == values.Length && source.CountTotalOnLastRender < 0
                && source.NewestIndex == newest && DataSourceContractCases.Near(source.Data[newest], values[^1])
                && DataSourceContractCases.Near(source.DataMin, low) && DataSourceContractCases.Near(source.DataMax, high)
                && DataSourceContractCases.Near(source.SamplePeriod, period)
                && DataSourceContractCases.Near(source.GetAxisLimits().Right, length * period);
            source.Clear(values[0]);
            return kept && source.CountTotal == 0 && DataSourceContractCases.Near(source.Data[0], values[0]) && DataSourceContractCases.Near(source.Data[^1], values[0]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks clearing a stream fills it with one value and starts it over, and an empty one has no limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streamer_StartsOverWhenCleared()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[1, RangeStoreCases.Most], Gen.Int[0, RangeStoreCases.Most], Gen.Int[-RangeStoreCases.Reach, RangeStoreCases.Reach], Drawn.Of),
            static input =>
        {
            var (size, added, value) = input;
            var source = new DataStreamerSource(new double[size]);
            var unused = double.IsNaN(source.GetAxisLimits().Left) && source.CountTotalOnLastRender == -1;
            for (var index = 0; index < added; index++)
            {
                source.Add(index);
            }

            source.Clear(value);
            var limits = source.GetAxisLimits(false);
            var same = source.CountTotal == 0 && source.NextIndex == 0 && source.NewestIndex == 0
                && source.DataMin.CompareTo(value) == 0 && source.DataMax.CompareTo(value) == 0
                && limits.Bottom.CompareTo(value) == 0 && limits.Top.CompareTo(value) == 0;
            for (var index = 0; same && index < size; index++)
            {
                same = source.Data[index].CompareTo(value) == 0;
            }

            source.Clear();
            return unused && same && source.DataMax.CompareTo(0) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a streaming source keeps the newest values in a ring, and bounds them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StreamerSource_KeepsTheNewest()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SourceCases.Most], SourceCases.SamplePoints, Placed, Gen.Bool, Drawn.Of), static input =>
        {
            var (size, points, placed, tight) = input;
            var source = new DataStreamerSource(new double[size]) { OffsetX = placed.Third, OffsetY = placed.Fourth, SamplePeriod = Math.Abs(SourceCases.Scales[placed.First]) };
            var ring = new double[size];
            var least = double.PositiveInfinity;
            var most = double.NegativeInfinity;
            var added = new double[points.Length];
            for (var index = 0; index < points.Length; index++)
            {
                added[index] = points[index].Second;
                ring[index % size] = added[index];
                least = Math.Min(least, added[index]);
                most = Math.Max(most, added[index]);
            }

            source.AddRange(added);
            var whole = new Drawn<double, double>[size];
            var same = true;
            for (var index = 0; index < size; index++)
            {
                whole[index] = new(0, ring[index]);
                same = same && source.Data[index].CompareTo(ring[index]) == 0;
            }

            if (tight)
            {
                var extremes = SourceCases.Extremes(whole);
                least = extremes.Third;
                most = extremes.Fourth;
            }

            var limits = source.GetAxisLimits(tight);
            return same
                && source.Length == size && source.CountTotal == points.Length
                && source.NextIndex == points.Length % size && source.NewestIndex == (points.Length - 1) % size
                && source.NewestPoint.CompareTo(added[^1]) == 0
                && SourceCases.Near(limits.Left, placed.Third) && SourceCases.Near(limits.Right, placed.Third + (size * source.SamplePeriod))
                && SourceCases.Near(limits.Bottom, least + placed.Fourth) && SourceCases.Near(limits.Top, most + placed.Fourth);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
