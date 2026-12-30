// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.CoordinateMathCases;
using static CrissCross.Plot.Core.Tests.NonFiniteLimitCases;
using static CrissCross.Plot.Core.Tests.PriceItemCases;
using static CrissCross.Plot.Core.Tests.SourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OHLC</c>.</summary>
public sealed partial class OHLCPropertyTests
{
    /// <summary>Checks changing one part of a price bar leaves the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceBars_ChangeOnePartAtATime()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var low = n.Third;
            var high = n.Third + n.First + n.Second;
            var open = low + n.First;
            var date = DateTime.FromOADate(n.First);
            var span = TimeSpan.FromHours(n.Second);
            var bar = new OHLC(open, high, low, open, date, span);
            var changes = bar.WithOpen(high) == new OHLC(high, high, low, open, date, span)
                && bar.WithClose(high) == new OHLC(open, high, low, high, date, span)
                && bar.WithHigh(high + 1) == new OHLC(open, high + 1, low, open, date, span)
                && bar.WithLow(low - 1) == new OHLC(open, high, low - 1, open, date, span)
                && bar.WithDate(date.AddDays(1)) == new OHLC(open, high, low, open, date.AddDays(1), span)
                && bar.WithTimeSpan(span + span) == new OHLC(open, high, low, open, date, span + span);
            var shifts = bar.ShiftedBy(span) == bar.WithDate(date + span)
                && bar.ShiftedBy(n.Fourth) == new OHLC(open + n.Fourth, high + n.Fourth, low + n.Fourth, open + n.Fourth, date, span);
            var same = bar.Clone() == bar && bar.Clone() != bar.WithOpen(high) && bar.Equals((object)bar.Clone()) && bar.GetHashCode() == bar.Clone().GetHashCode();
            var short1 = new OHLC(open, high, low, open);
            return changes && shifts && same && short1.DateTime == default(DateTimeOffset) && short1.TimeSpan == TimeSpan.FromDays(1)
                && RefusesBadPrices(low, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the view fits the finite values of items placed by index.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(NonFiniteLimitCases), nameof(NonFiniteLimitCases.Values))]
    public async Task BadValues_DoNotCount(string name)
    {
        var make = NonFiniteLimitCases.SampleValues[name];
        var checks = PropertyCheck.Holds(NonFiniteLimitCases.Value.Array[NonFiniteLimitCases.Length], ys =>
        {
            ys[0] = 1;
            return Fit(plot => make(plot, ys)) == Fit(plot => make(plot, Mended(ys)));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the nearest bar is the one a search of every bar finds, and there is none outside the bars.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NearestItem_IsTheOneASearchFinds()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Bars, PriceItemCases.SampleView, Gen.Bool, Drawn.Of), static input =>
        {
            var (made, view, sequential) = input;
            var bars = PriceItemCases.Make(made);
            var x = (sequential ? 0 : PriceItemCases.Start(bars)) + (view.First * PriceItemCases.Half);
            var found = new OHLCSourceArray(bars).GetNearestItem(x, sequential);
            if (bars.Length == 0)
            {
                return found is null;
            }

            var (left, right, _, _) = Cover(bars, sequential);
            if (x < left || x > right)
            {
                return found is null;
            }

            var shortest = double.PositiveInfinity;
            for (var index = 0; index < bars.Length; index++)
            {
                shortest = Math.Min(shortest, PriceItemCases.Distance(bars, index, sequential, x));
            }

            return found is { } nearest
                && nearest.Ohlc.Equals(bars[nearest.Index])
                && PriceItemCases.Near(PriceItemCases.Distance(bars, nearest.Index, sequential, x), shortest);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks price sources give the earliest and latest times, and the lowest and highest prices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceSources_BoundTheirBars()
    {
        var checks = PropertyCheck.Holds(Gen.Select(SourceCases.SamplePoints, Gen.Int[0, SourceCases.Most - 1], Gen.Int[0, SourceCases.Most - 1], Gen.Bool, Drawn.Of), static input =>
        {
            var (points, first, second, list) = input;
            var start = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var bars = new OHLC[points.Length];
            var times = new Drawn<double, double>[points.Length];
            for (var index = 0; index < bars.Length; index++)
            {
                var time = start.AddDays(points[index].First * SourceCases.Halves);
                var low = points[index].Second - 1;
                var high = points[index].Second + index;
                bars[index] = new(low, high, low, high, time, TimeSpan.FromDays(1));
                times[index] = new(NumericConversion.ToNumber(time), low);
            }

            IOHLCSource source = list ? new OHLCSourceList([.. bars]) : new OHLCSourceArray(bars);
            var (from, to) = SourceCases.Shown(points.Length, first, second);
            var lowest = double.MaxValue;
            var highest = double.MinValue;
            for (var index = from; index <= to; index++)
            {
                lowest = Math.Min(lowest, bars[index].Low);
                highest = Math.Max(highest, bars[index].High);
            }

            var bottom = double.MaxValue;
            var top = double.MinValue;
            foreach (var bar in bars)
            {
                bottom = Math.Min(bottom, bar.Low);
                top = Math.Max(top, bar.High);
            }

            var (left, right, _, _) = SourceCases.Extremes(times);
            var limits = source.GetLimits();
            return source.Count == bars.Length
                && Exact(limits, left, right, bottom, top)
                && source.GetPriceRange(from, to) == new CoordinateRange(lowest, highest)
                && (from == to || source.GetPriceRange(to, from) == CoordinateRange.NotSet);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
