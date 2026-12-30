// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalXYSourceGenericArray</c>.</summary>
public sealed partial class SignalXYSourceGenericArrayPropertyTests
{
    /// <summary>Checks the pixels of the line are the pixels of each column in turn, across or up the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixels_AreThoseOfEachColumn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SortedSignalCases.Samples, Gen.Bool, static (data, rotated) => new TurnCase(data, rotated)), static input =>
        {
            var source = new SignalXYSourceGenericArray<double, double>(input.Data.Xs, input.Data.Ys);
            source.XScale = input.Data.Scale;
            source.YScale = input.Data.Scale;
            source.XOffset = input.Data.Offset;
            source.YOffset = -input.Data.Offset;
            source.Rotated = input.Rotated;
            return SortedSignalCases.OnPlot(input.Data, input.Rotated, (plot, pack, axes) =>
            {
                var shown = new IndexRange(0, input.Data.Xs.Length - 1);
                var drawn = source.GetPixelsToDraw(pack, axes, ConnectStyle.Straight);
                var horizontal = input.Rotated ? null : source.GetPixelsToDrawHorizontally(pack, axes, ConnectStyle.Straight);
                var vertical = input.Rotated ? source.GetPixelsToDrawVertically(pack, axes, ConnectStyle.Straight) : null;
                return input.Rotated
                    ? SortedSignalCases.AreTheColumns(vertical!, line => source.GetColumnPixelsY(line, shown, pack, axes), pack.DataRect.Height)
                        && SortedSignalCases.AreTheColumns(drawn, line => source.GetColumnPixelsY(line, shown, pack, axes), pack.DataRect.Height)
                    : SortedSignalCases.AreTheColumns(horizontal!, line => source.GetColumnPixelsX(line, shown, pack, axes), pack.DataRect.Width)
                        && SortedSignalCases.AreTheColumns(drawn, line => source.GetColumnPixelsX(line, shown, pack, axes), pack.DataRect.Width);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks positions are found, value ranges read and limits worked out as a plain reading of the data does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexesRangesAndLimits_FollowTheData()
    {
        var checks = PropertyCheck.Holds(Gen.Select(SortedSignalCases.Samples, Gen.Bool, static (data, rotated) => new TurnCase(data, rotated)), static input =>
        {
            var source = new SignalXYSourceGenericArray<double, double>(input.Data.Xs, input.Data.Ys);
            source.XScale = input.Data.Scale;
            source.YScale = input.Data.Scale;
            source.XOffset = input.Data.Offset;
            source.YOffset = -input.Data.Offset;
            source.Rotated = input.Rotated;
            var last = input.Data.Xs.Length - 1;
            var middle = last / (1 + 1);
            var look = input.Data.Look.X;
            var all = source.GetIndex(look) == SortedSignalCases.IndexOf(input.Data, look)
                && source.GetIndex(look, new(0, last)) == SortedSignalCases.IndexOf(input.Data, look)
                && SortedSignalCases.RangeIs(input.Data, source.GetRangeY(middle, last), middle, last)
                && SortedSignalCases.LimitsAre(input.Data, source.GetAxisLimits(), input.Rotated)
                && source.MinimumIndex == 0 && source.MaximumIndex == last;
            source.MinimumIndex = middle;
            source.MaximumIndex = middle;
            return all && source.MinimumIndex == middle && source.MaximumIndex == middle && source.GetIndex(look) <= middle;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the nearest point, by distance or by position across, is that found by measuring every point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearest_IsTheClosestPoint()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SortedSignalCases.Samples, Gen.Bool, static (data, rotated) => new TurnCase(data, rotated)), static input =>
        {
            var source = new SignalXYSourceGenericArray<double, double>(input.Data.Xs, input.Data.Ys);
            source.XScale = input.Data.Scale;
            source.YScale = input.Data.Scale;
            source.XOffset = input.Data.Offset;
            source.YOffset = -input.Data.Offset;
            source.Rotated = input.Rotated;
            return SortedSignalCases.OnPlot(input.Data, input.Rotated, (plot, pack, axes) =>
                SortedSignalCases.NearestIs(input.Data, plot.LastRender, input.Rotated, false, source.GetNearest)
                && SortedSignalCases.NearestIs(input.Data, plot.LastRender, input.Rotated, true, source.GetNearestX));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks new data replaces the old, and lists of different lengths are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetData_ReplacesEveryPoint()
    {
        var checks = PropertyCheck.Holds(SortedSignalCases.Samples, static input =>
        {
            var source = new SignalXYSourceGenericArray<double, double>([0], [0]);
            source.SetData(input.Xs, input.Ys);
            return ReferenceEquals(source.Xs, input.Xs) && ReferenceEquals(source.Ys, input.Ys) && source.Count == input.Xs.Length
                && MemberCases.Refuses<ArgumentException>(() => source.SetData(input.Xs, []));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Points and which way up they are drawn.</summary>
    /// <param name="Data">The points.</param>
    /// <param name="Rotated">Whether positions run up the plot.</param>
    private readonly record struct TurnCase(SortedSignalCases.Sample Data, bool Rotated);
}
