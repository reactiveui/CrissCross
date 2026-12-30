// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveTrendLine</c>.</summary>
public sealed partial class InteractiveTrendLinePropertyTests
{
    /// <summary>Checks each end's marker is painted in its own color, and both follow the line's color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartMarkerStyleAndEndMarkerStyle_PaintTheEnds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Tints, static input =>
        {
            var line = new InteractiveTrendLine { Color = input };
            var right = line.StartMarkerStyle.FillColor == input && line.EndMarkerStyle.FillColor == input;
            line.MoveHandle(new(line, Cursor.Hand, 0), new(Two, Two));
            line.MoveHandle(new(line, Cursor.Hand, 1), new(Reach, Reach));
            line.StartMarkerStyle.FillColor = Colors.Red;
            line.EndMarkerStyle.FillColor = Colors.Blue;
            line.StartMarkerStyle.LineWidth = 0;
            line.EndMarkerStyle.LineWidth = 0;
            using var plot = new Plot();
            _ = plot.Add.Plottable(line);
            plot.Axes.SetLimits(0, Reach + Two, 0, Reach + Two);
            using var picture = plot.GetImage(PictureSide, PictureSide);
            return right && OwnCases.Shows(picture, Colors.Red) && OwnCases.Shows(picture, Colors.Blue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
