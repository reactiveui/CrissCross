// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using static CrissCross.Plot.Core.Tests.NonFiniteLimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>AxisLimits</c>.</summary>
public sealed class AxisLimitsTests
{
    /// <summary>Checks an empty price source has no limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyPriceSource_HasNoLimits()
    {
        var source = new OHLCSourceList([]);

        await Assert.That(source.GetLimits()).IsEqualTo(AxisLimits.NoLimits);
        await Assert.That(() => source.GetLimitsX()).Throws<InvalidOperationException>();
        await Assert.That(() => source.GetLimitsY()).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a new plot with data reports the limits of its data before anything sets a view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataLimits_CoverTheData()
    {
        using var plot = new Plot();
        _ = plot.Add.Line(1, LimitsAndControlCases.Count, LimitsAndControlCases.Maximum, LimitsAndControlCases.Count + LimitsAndControlCases.Count);

        var limits = plot.Axes.GetDataLimits();
        AxisLimits expected = new(1, LimitsAndControlCases.Maximum, LimitsAndControlCases.Count, LimitsAndControlCases.Count + LimitsAndControlCases.Count);

        await Assert.That(limits).IsEqualTo(expected);
    }

    /// <summary>Checks an item with no finite value leaves the view to the others.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(NonFiniteLimitCases), nameof(NonFiniteLimitCases.Values))]
    public async Task OnlyBadValues_LeaveTheViewToOthers(string name)
    {
        var make = NonFiniteLimitCases.SampleValues[name];
        var alone = Fit(static plot => plot.Add.Marker(0, NonFiniteLimitCases.Reach));
        var beside = Fit(plot =>
        {
            make(plot, [double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.NaN, double.NaN]);
            _ = plot.Add.Marker(0, NonFiniteLimitCases.Reach);
        });

        // Bars and error bars stand on zero or on their places, which are finite, so only the top is the marker's.
        await Assert.That(beside.Top).IsGreaterThanOrEqualTo(alone.Bottom);
        await Assert.That(beside.IsReal).IsTrue();
    }
}
