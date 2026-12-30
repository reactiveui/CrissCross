// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks finding samples over generated signals.</summary>
public sealed partial class SignalSourcesPropertyTests
{
    /// <summary>Verifies the shown index is the sample at or before a position, held to the shown range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetIndex_AnyPosition_StaysInTheShownRange()
    {
        var inputs = Gen.Select(Gen.Int[-100, 100], Gen.Int[-10, 10], Gen.Int[1, 5], Gen.Int[1, 20], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (x, offset, period, count) = input;
            var source = new SignalSourceDouble(new double[count], period) { XOffset = offset };

            var found = SignalSources.GetIndex(source, x, visibleDataOnly: true);
            var raw = SignalSources.GetIndex(source, x, visibleDataOnly: false);

            var expected = (int)Math.Floor((double)(x - offset) / period);
            return raw == expected && found == Math.Clamp(expected, 0, count - 1)
                && SignalSources.RangeContains(source, x, x) == (expected >= 0 && expected < count);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every evenly spaced source places its heights by period and offset, and bounds the part asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_PlaceTheirHeights()
    {
        var shape = Gen.Select(
            Gen.Int[1, DataSourceContractCases.Maximum],
            Gen.Int[-DataSourceContractCases.Largest, DataSourceContractCases.Largest],
            Gen.Int[-DataSourceContractCases.Largest, DataSourceContractCases.Largest],
            Gen.Int[1, DataSourceContractCases.Two * DataSourceContractCases.Two],
            Drawn.Of);
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[0, DataSourceContractCases.Signals.Length - 1],
            DataSourceContractCases.Heights,
            shape,
            Gen.Int[0, DataSourceContractCases.Maximum - 1],
            Drawn.Of),
            static input =>
        {
            var (which, ys, (period, offsetX, offsetY, scale), chosen) = input;
            var source = DataSourceContractCases.Signals[which](ys, period);
            source.XOffset = offsetX;
            source.YOffset = offsetY;
            source.YScale = scale;
            var index = chosen % ys.Length;
            var (low, high) = DataSourceContractCases.Extremes(ys, 0, ys.Length - 1);
            var (partLow, partHigh) = DataSourceContractCases.Extremes(ys, index, ys.Length - 1);
            var listed = source.GetYs();
            var part = new List<double>(source.GetYs(index, ys.Length - 1));
            var limits = source.GetLimits();
            var placed = source.MinimumIndex == 0 && source.MaximumIndex >= ys.Length - 1
                && DataSourceContractCases.Near(source.Period, period)
                && listed.Count == ys.Length && DataSourceContractCases.Near(listed[index], ys[index])
                && part.Count >= ys.Length - index - 1 && DataSourceContractCases.Near(part[0], ys[index])
                && DataSourceContractCases.Near(source.GetY(index), ys[index])
                && DataSourceContractCases.Near(source.GetX(index), (index * period) + offsetX)
                && source.GetIndex((index * period) + offsetX, visibleDataOnly: true) == index
                && source.GetIndex(offsetX - period, visibleDataOnly: true) == 0
                && source.GetIndex(offsetX + (period * (ys.Length + 1)), visibleDataOnly: true) == ys.Length - 1;
            var bounded = DataSourceContractCases.Near(limits.Left, offsetX) && DataSourceContractCases.Near(limits.Right, offsetX + (period * (ys.Length - 1)))
                && DataSourceContractCases.Near(limits.Bottom, offsetY + (low * scale)) && DataSourceContractCases.Near(limits.Top, offsetY + (high * scale))
                && DataSourceContractCases.Near(source.GetLimitsX().Min, limits.Left) && DataSourceContractCases.Near(source.GetLimitsY().Max, limits.Top);
            if (source is ISampledSignalSource based)
            {
                var range = based.GetLimitsY(index, ys.Length - 1);
                bounded &= based.Length == ys.Length && SignalSources.RangeContains(based, offsetX, offsetX + 1)
                    && !SignalSources.RangeContains(based, offsetX - (DataSourceContractCases.Two * period), offsetX - period)
                    && DataSourceContractCases.Near(range.Min, partLow) && DataSourceContractCases.Near(range.Max, partHigh);
                source.MinimumIndex = index;
                source.MaximumIndex = ys.Length - 1;
                bounded &= based.MinRenderIndex == index && based.MaxRenderIndex == ys.Length - 1
                    && DataSourceContractCases.Near(based.GetLimitsX().Min, (index * period) + offsetX);
            }

            return placed && bounded;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every source of evenly spaced heights draws the same picture for the same numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_DrawTheSamePicture()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, DataSourceContractCases.Signals.Length - 1], DataSourceContractCases.Heights, Gen.Bool, Drawn.Of), static input =>
        {
            var (which, ys, dense) = input;
            var values = ys;
            if (dense)
            {
                values = new double[DataSourceContractCases.Size * (DataSourceContractCases.Two * DataSourceContractCases.Two)];
                for (var index = 0; index < values.Length; index++)
                {
                    values[index] = ys[index % ys.Length];
                }
            }

            return DataSourceContractCases.Picture(DataSourceContractCases.Signals[which](
                values,
                1)).AsSpan().SequenceEqual(DataSourceContractCases.Picture(DataSourceContractCases.Signals[0](values, 1)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks signal sources place their samples by index, period and offsets.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_PlaceTheirSamples()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DataSourceMemberCases.Heights, Gen.Int[0, DataSourceMemberCases.Count - 1], Drawn.Of), static input =>
        {
            var (heights, chosen) = input;
            var ys = new double[DataSourceMemberCases.Count];
            for (var index = 0; index < DataSourceMemberCases.Count; index++)
            {
                ys[index] = heights[index];
            }

            var lowest = ys[0];
            var highest = ys[0];
            foreach (var value in ys)
            {
                lowest = Math.Min(lowest, value);
                highest = Math.Max(highest, value);
            }

            var source = new SignalSourceDouble(ys, DataSourceMemberCases.Period);
            var limits = source.GetLimits();
            var range = source.GetLimitsY();
            var ok = Math.Abs(source.Period - DataSourceMemberCases.Period) < DataSourceMemberCases.Tolerance && source.MinimumIndex == 0 && source.MaximumIndex >= DataSourceMemberCases.Count - 1
                && source.GetIndex(chosen * DataSourceMemberCases.Period, true) == chosen
                && Math.Abs(source.GetX(chosen) - (chosen * DataSourceMemberCases.Period)) < DataSourceMemberCases.Tolerance
                && Math.Abs(range.Min - lowest) < DataSourceMemberCases.Tolerance && Math.Abs(range.Max - highest) < DataSourceMemberCases.Tolerance
                && Math.Abs(limits.Right - ((DataSourceMemberCases.Count - 1) * DataSourceMemberCases.Period)) < DataSourceMemberCases.Tolerance;
            return ok && !source.UsePixelOverlap;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks evenly spaced sources place their values by period, scale and offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_PlaceValuesByPeriod()
    {
        var number = Gen.Int[1, DataSourceCases.Maximum];
        var inputs = Gen.Select(
            Gen.Int[-DataSourceCases.Maximum, DataSourceCases.Maximum].Array[1, DataSourceCases.Length],
            number,
            number,
            Gen.Int[-DataSourceCases.Maximum, DataSourceCases.Maximum],
            Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (whole, period, scale, offset) = input;
            var matches = true;
            foreach (var source in DataSourceCases.Signals(whole, period))
            {
                source.XOffset = offset;
                source.YOffset = offset;
                source.YScale = scale;
                var data = (IDataSource)source;
                matches &= data.Length == whole.Length && data.IsSorted() && !data.PreferCoordinates;
                for (var i = 0; i < whole.Length; i++)
                {
                    var scaled = new Coordinates((i * period) + offset, (whole[i] * scale) + offset);
                    matches &= data.GetCoordinate(i) == new Coordinates(i * period, whole[i])
                        && data.GetCoordinateScaled(i) == scaled
                        && DataSourceCases.Near(data.GetX(i), i * period) && DataSourceCases.Near(data.GetY(i), whole[i])
                        && DataSourceCases.Near(data.GetXScaled(i), scaled.X) && DataSourceCases.Near(data.GetYScaled(i), scaled.Y)
                        && data.GetXClosestIndex(new(scaled.X, 0)) == i;
                }
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks evenly spaced sources place, scale, find and bound their values like the arrays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_AnswerLikeTheirArrays()
    {
        var details = Details();
        var checks = PropertyCheck.Holds(Gen.Select(SourceCases.SamplePoints, SourceCases.SampleSearch, Gen.Int[0, SignalKinds - 1], Placed, Drawn.Of), input =>
        {
            var (points, search, kind, placed) = input;
            var period = SourceCases.Scales[placed.First] < 0 ? 1 : SourceCases.Scales[placed.First];
            var scale = SourceCases.Scales[placed.Second];
            var values = new double[points.Length];
            for (var index = 0; index < values.Length; index++)
            {
                values[index] = points[index].Second;
            }

            var (min, max) = SourceCases.Shown(points.Length, search.Fourth, search.Fifth);
            var source = SourceCases.Signal(kind, values, period);
            source.MinimumIndex = min;
            source.MaximumIndex = max;
            source.XOffset = placed.Third;
            source.YScale = scale;
            source.YOffset = placed.Fourth;
            var shown = new Drawn<double, double>[max - min + 1];
            for (var index = 0; index < shown.Length; index++)
            {
                shown[index] = new(((min + index) * period) + placed.Third, (values[min + index] * scale) + placed.Fourth);
            }

            var limits = source.GetLimits();
            var (left, right, bottom, top) = SourceCases.Extremes(shown);
            var data = (IDataSource)source;
            var truncated = (int)Math.Floor((search.First - placed.Third) / period);
            return SourceCases.Near(Math.Min(limits.Left, limits.Right), left) && SourceCases.Near(Math.Max(limits.Left, limits.Right), right)
                && SourceCases.Near(Math.Min(limits.Bottom, limits.Top), bottom) && SourceCases.Near(Math.Max(limits.Bottom, limits.Top), top)
                && source.GetIndex(search.First, false) == truncated
                && source.GetIndex(search.First, true) == Math.Max(min, Math.Min(max, truncated))
                && SourceCases.Near(data.GetX(min), min * period) && SourceCases.Near(data.GetXScaled(min), shown[0].First)
                && SourceCases.Near(data.GetY(min), values[min]) && SourceCases.Near(data.GetYScaled(min), shown[0].Second)
                && data.GetCoordinate(min) == new Coordinates(min * period, values[min])
                && data.GetCoordinateScaled(min) == new Coordinates(shown[0].First, shown[0].Second)
                && SourceCases.Agrees(DataSourceUtilities.GetNearestSmart(data, new(search.First, search.Second), details, SourceCases.Reaches[search.Third]), shown, min, search, details, false)
                && SourceCases.Agrees(DataSourceUtilities.GetNearestXSmart(data, new(search.First, search.Second), details, SourceCases.Reaches[search.Third]), shown, min, search, details, true);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
