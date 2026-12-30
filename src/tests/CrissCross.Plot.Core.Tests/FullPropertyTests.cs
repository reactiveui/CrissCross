// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.AxisLimitManagers;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using Full = CrissCross.Plot.AxisLimitManagers.Full;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Full"/>.</summary>
public sealed partial class FullPropertyTests
{
    /// <summary>The far end of the axes.</summary>
    private const int Far = 10;

    /// <summary>Makes a range, which can be empty.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        Gen.Select(Gen.Int[-Far, Far], Gen.Int[0, Far], static (start, length) => new CoordinateRange(start, start + length));

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Full(),
                SettingCheck.Of<Full, double>(
                    nameof(Full.ExpansionRatio),
                    ValidValues.Fraction,
                    static (owner, value) => owner.ExpansionRatio = value,
                    static owner => owner.ExpansionRatio)) > 0).IsTrue();

    /// <summary>Checks each way of viewing takes over the axis limits with its own manager, and the view then holds the newest point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Views_KeepTheNewestPointInSight()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DataLoggerCases.SampleValues, Gen.Int[0, 1 + 1], Gen.Int[1, DataLoggerCases.Largest], Drawn.Of), static input =>
        {
            var (values, view, width) = input;
            using var plot = new Plot();
            var logger = plot.Add.DataLogger();
            logger.ManageAxisLimits = false;
            foreach (var value in values)
            {
                logger.Add(value);
            }

            if (view == 0)
            {
                logger.ViewFull();
            }
            else if (view == 1)
            {
                logger.ViewJump(width);
            }
            else
            {
                logger.ViewSlide(width);
            }

            _ = plot.GetImage(DataLoggerCases.Size, DataLoggerCases.Size);
            var newest = logger.Data.Coordinates[^1];
            var limits = plot.Axes.GetLimits();
            var expected = view == 0 ? typeof(Full) : typeof(Slide);
            return logger.ManageAxisLimits
                && logger.AxisManager.GetType() == expected
                && limits.Left <= newest.X && newest.X <= limits.Right
                && limits.Bottom <= newest.Y && newest.Y <= limits.Top
                && !logger.HasNewData;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the full view always holds the data, and is never much larger than it needs to be.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FullView_FitsTheData() =>
        await Assert.That(static () => Gen.Select(_ranges, _ranges, Drawn.Of).Sample(static input =>
        {
            var (view, data) = input;
            var manager = new Full();
            var x = manager.GetRangeX(view, data);
            var y = manager.GetRangeY(view, data);
            return x == new CoordinateRange(data.Min, x.Max)
                && x.Max >= data.Max && x.Max <= data.Max + data.Span
                && y.Max >= data.Max && y.Max <= data.Max + data.Span
                && y.Min <= data.Min && y.Min >= data.Min - data.Span;
        })).ThrowsNothing();
}
