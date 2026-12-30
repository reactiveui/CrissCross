// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Testing;
using static CrissCross.Plot.Core.Tests.DrawnPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the range that a dragged rectangle gives an axis.</summary>
public sealed class ZoomRectangleTests
{
    /// <summary>The axis takes the coordinates between the pixels of a drag and keeps its direction.</summary>
    /// <param name="inverted">Whether the axis is inverted.</param>
    /// <param name="vertical">Whether the axis is vertical.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task SetRangeFromDrag_KeepsTheDirection([Matrix(true, false)] bool inverted, [Matrix(true, false)] bool vertical)
    {
        const float First = 120;
        const float Second = 300;
        using var plot = Draw();
        IAxis axis = vertical ? plot.Axes.Left : plot.Axes.Bottom;
        if (inverted)
        {
            axis.Range = new(End, 0);
        }

        var dataRect = plot.LastRender.DataRect;
        var one = axis.GetCoordinate(First, dataRect);
        var two = axis.GetCoordinate(Second, dataRect);

        ZoomRectangle.SetRangeFromDrag(axis, Second, First, dataRect);

        using (Assert.Multiple())
        {
            await Assert.That(axis.Min).IsEqualTo(inverted ? Math.Max(one, two) : Math.Min(one, two));
            await Assert.That(axis.Max).IsEqualTo(inverted ? Math.Min(one, two) : Math.Max(one, two));
        }
    }

    /// <summary>Checks turning the wheel while drawing a zoom rectangle does not end the drag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_DuringAZoomRectangle_DoesNotEndTheDrag()
    {
        var control = InteractionCases.Open();
        _ = control.UserInputProcessor.RemoveResponses(static x => x is MouseWheelZoom);
        var from = control.Center;

        control.MiddleMouseDown(from);
        control.MoveMouse(new(from.X + InteractionCases.Changes, from.Y + InteractionCases.Changes));
        var before = control.Plot.Axes.GetLimits();
        control.ScrollWheelDown(from);

        await Assert.That(control.Plot.ZoomRectangle.IsVisible).IsTrue();
        await Assert.That(control.Plot.Axes.GetLimits()).IsEqualTo(before);
    }
}
