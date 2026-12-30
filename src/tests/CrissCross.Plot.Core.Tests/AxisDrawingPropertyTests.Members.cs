// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisDrawing</c>.</summary>
public sealed partial class AxisDrawingPropertyTests
{
    /// <summary>Checks the frame of each edge is painted along the panel's side nearest the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawFrame_RunsAlongTheSideFacingTheData()
    {
        var checks = PropertyCheck.Holds(AxisDrawingChecks.Panels, static input =>
            AxisDrawingChecks.FrameRunsAlong(input, AxisDrawing.DrawFrame));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a mark points away from the data at its position, as long as its style says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawTicks_StandAtTheirPositions()
    {
        var checks = PropertyCheck.Holds(AxisDrawingChecks.Panels, static input =>
            AxisDrawingChecks.TickStandsAtItsPosition(input, AxisDrawing.DrawTicks));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
