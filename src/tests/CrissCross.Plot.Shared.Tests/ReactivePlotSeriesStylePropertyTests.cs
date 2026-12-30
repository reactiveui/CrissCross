// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the sizes of a series style that a source sends.</summary>
public sealed class ReactivePlotSeriesStylePropertyTests
{
    /// <summary>The line width of new settings.</summary>
    private const double DefaultLineWidth = 2;

    /// <summary>The marker size of new settings.</summary>
    private const double DefaultMarkerSize = 5;

    /// <summary>Sizes, including every kind that cannot be drawn.</summary>
    private static readonly Gen<float> Size = Gen.OneOf(
        Gen.Float,
        Gen.OneOf(float.NaN, float.PositiveInfinity, float.NegativeInfinity, -1F, 0F, float.MaxValue));

    /// <summary>Verifies sizes that can be drawn are used, and others leave the size as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_KeepsTheSizeWhenTheSourceSendsABadOne()
    {
        Gen.Select(Size, Size, Size, Drawn.Of).Sample(static (lineWidth, markerSize, baseline) =>
        {
            PlotSeriesKey key = new("Series", 0);
            using ReactivePlotSeriesSettings settings = new(key, PlotType.Signal, "Red");
            ReactivePlotSeriesStyle style = new() { LineWidth = lineWidth, MarkerSize = markerSize, Baseline = baseline };
            settings.Initialize(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, [], [], PlotXAxisKind.Numeric, 0, Style: style));
            return settings.LineWidth.CompareTo(float.IsFinite(lineWidth) && lineWidth >= 0 ? lineWidth : DefaultLineWidth) == 0
                && settings.MarkerSize.CompareTo(float.IsFinite(markerSize) && markerSize >= 0 ? markerSize : DefaultMarkerSize) == 0
                && settings.Baseline.CompareTo(float.IsFinite(baseline) ? baseline : 0D) == 0;
        });

        await Task.CompletedTask;
    }
}
