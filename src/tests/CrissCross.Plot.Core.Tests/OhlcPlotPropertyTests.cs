// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>OhlcPlot</c>.</summary>
public sealed partial class OhlcPlotPropertyTests
{
    /// <summary>Checks prices are placed one unit apart when sequential and by their dates when not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OhlcPlot_SequentialPlacesPricesByPosition()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 100], Gen.Int[PlottableSettingDrawingCases.Rounding, 10], Drawn.Of), static input =>
        {
            var (day, gap) = input;
            var date = DateTime.UnixEpoch.AddDays(day);
            List<OHLC> prices = [new(1, PlottableSettingDrawingCases.Rounding, 0, 1, date, TimeSpan.FromDays(1)), new(
                1,
                PlottableSettingDrawingCases.Rounding,
                0,
                1,
                date.AddDays(gap),
                TimeSpan.FromDays(1))];
            using var plot = new Plot();
            var ohlc = plot.Add.OHLC(prices);
            var byDate = ohlc.GetAxisLimits().HorizontalSpan;
            ohlc.Sequential = true;
            var byPosition = ohlc.GetAxisLimits().HorizontalSpan;
            return Math.Abs(byDate - byPosition - (gap - 1)) < PlottableSettingDrawingCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
