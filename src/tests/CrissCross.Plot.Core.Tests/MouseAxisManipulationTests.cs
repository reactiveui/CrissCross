// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using static CrissCross.Plot.Core.Tests.DrawnPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the axes that a mouse drag moves.</summary>
public sealed class MouseAxisManipulationTests
{
    /// <summary>A drag to the right and up pans or zooms both axes.</summary>
    /// <param name="zoom">Whether to zoom.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task DragAxes_ActsOnBothDirections(bool zoom)
    {
        const float From = 200;
        const float Right = 250;
        const float Up = 150;
        const double Allowed = 1e-9;
        using var plot = Draw();

        MouseAxisManipulation.DragAxes(plot, new(From, From), new(Right, Up), false, zoom);
        var horizontalSpan = plot.Axes.Bottom.Range.Span;
        var verticalSpan = plot.Axes.Left.Range.Span;
        var leftLimit = plot.Axes.Bottom.Min;
        var bottomLimit = plot.Axes.Left.Min;

        using (Assert.Multiple())
        {
            if (zoom)
            {
                await Assert.That(horizontalSpan).IsLessThan(End);
                await Assert.That(verticalSpan).IsLessThan(End);
            }
            else
            {
                await Assert.That(horizontalSpan).IsEqualTo(End).Within(Allowed);
                await Assert.That(leftLimit).IsLessThan(0);
                await Assert.That(bottomLimit).IsLessThan(0);
            }
        }
    }
}
