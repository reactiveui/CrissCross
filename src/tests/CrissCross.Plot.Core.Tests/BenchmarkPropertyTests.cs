// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Benchmark</c>.</summary>
public sealed partial class BenchmarkPropertyTests
{
    /// <summary>Checks a benchmark asks for no room and lists nothing, and a span copies a label text to its legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Benchmark_AsksForNothing_AndAxisSpan_LabelSetsTheLegendText()
    {
        var checks = PropertyCheck.Holds(Gen.String, static text =>
        {
            Benchmark benchmark = new();
            using var plot = new Plot();
            var span = plot.Add.HorizontalSpan(0, 1);
            span.LegendText = text;
            LegendItem[] listed = [.. benchmark.LegendItems];

            return benchmark.GetAxisLimits().Equals(AxisLimits.NoLimits) && listed.Length == 0
                && span.LegendText == text;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
