// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IsoLines</c>.</summary>
public sealed partial class IsoLinesPropertyTests
{
    /// <summary>Checks a line placed by hand replaces the automatic ones at its intercept, and clearing brings those back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearManualPositionsAndIntercept_ChooseTheLines()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Ten], static input =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var lines = new IsoLines { LineColor = Colors.Black };
            _ = plot.Add.Plottable(lines);
            var automatic = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            lines.AddManualPosition(new(0, "a"));
            var placed = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            lines.ClearManualPositions();
            lines.AddManualPosition(new(input, "a"));
            var moved = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            lines.ClearManualPositions();
            var cleared = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            return lines.ManualPositions.Count == 0 && !placed.AsSpan().SequenceEqual(automatic) && !moved.AsSpan().SequenceEqual(placed) && cleared.AsSpan().SequenceEqual(automatic);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
