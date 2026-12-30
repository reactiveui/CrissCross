// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IsoLinePosition</c>.</summary>
public sealed class IsoLinePositionPropertyTests
{
    /// <summary>Checks a line placed by hand is drawn at its intercept with its label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InterceptAndLabel_AreTheLineAndItsText()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var lines = new IsoLines { LineColor = Colors.Black };
            _ = plot.Add.Plottable(lines);
            var position = new IsoLinePosition(input, "a");
            lines.AddManualPosition(position);
            var first = OwnCases.Bytes(plot);
            lines.ClearManualPositions();
            lines.AddManualPosition(position with { Intercept = -input });
            var moved = OwnCases.Bytes(plot);
            lines.ClearManualPositions();
            lines.AddManualPosition(position with { Label = "mm" });
            var renamed = OwnCases.Bytes(plot);
            return !first.AsSpan().SequenceEqual(moved) && !first.AsSpan().SequenceEqual(renamed);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
