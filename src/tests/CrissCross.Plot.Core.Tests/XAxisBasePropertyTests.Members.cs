// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>XAxisBase</c>.</summary>
public sealed partial class XAxisBasePropertyTests
{
    /// <summary>Checks the frame and marks are painted on the panel's side nearest the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawFrameAndDrawTicks_PaintTheAxisEdge()
    {
        var checks = PropertyCheck.Holds(AxisDrawingChecks.Panels, static input =>
            AxisDrawingChecks.FrameRunsAlong(input, XAxisBase.DrawFrame) && AxisDrawingChecks.TickStandsAtItsPosition(input, XAxisBase.DrawTicks));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
