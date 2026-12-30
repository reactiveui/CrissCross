// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisPanels.Experimental;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LeftAxisWithSubtitle</c>.</summary>
public sealed partial class LeftAxisWithSubtitlePropertyTests
{
    /// <summary>Checks a date axis turns dates into its coordinates and a subtitle takes room of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DatesAndSubtitles_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, AxisPanelCases.Largest], Gen.String[Gen.Char.AlphaNumeric, 1, AxisPanelCases.Kinds], Drawn.Of), static input =>
        {
            var (day, text) = input;
            var dates = new DateTimeXAxis();
            var date = DateTime.FromOADate(day);
            double[] converted = [.. dates.ConvertToCoordinateSpace([date])];
            using var paint = Paint.NewDisposablePaint();
            var subtitled = new LeftAxisWithSubtitle();
            var plain = subtitled.Measure(paint);
            subtitled.SubLabelText = text;
            return converted.Length == 1 && AxisPanelCases.Near(converted[0], day)
                && dates.Edge == Edge.Bottom && dates.TickGenerator is DateTimeAutomatic
                && subtitled.SubLabelStyle.Text == text && subtitled.SubLabelText == text && subtitled.Edge == Edge.Left
                && subtitled.TickGenerator is NumericAutomatic && subtitled.Measure(paint) >= plain;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
