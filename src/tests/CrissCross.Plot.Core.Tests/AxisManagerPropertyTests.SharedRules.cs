// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks setting any ends of an axis.</summary>
public sealed partial class AxisManagerPropertyTests
{
    /// <summary>The largest end.</summary>
    private const int MaximumEnd = 1000;

    /// <summary>Checks an axis has a range exactly when its two ends differ.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetEnds_HasARangeWhenTheEndsDiffer()
    {
        var ends = Gen.Int[-MaximumEnd, MaximumEnd];
        var checks = PropertyCheck.Holds(Gen.Select(ends, ends, Drawn.Of), static input =>
        {
            var (first, second) = input;
            using var plot = new Plot();

            var hasRange = AxisManager.SetEnds(plot.Axes.Bottom, first, second);

            return hasRange == (first != second) && Exactly.Same(plot.Axes.Bottom.Min, first) && Exactly.Same(plot.Axes.Bottom.Max, second);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
