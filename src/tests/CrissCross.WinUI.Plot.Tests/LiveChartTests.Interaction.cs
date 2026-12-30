// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Windows.System;

namespace CrissCross.WinUI.Plot.Tests;

/// <content>What the pointer does over the chart.</content>
public sealed partial class LiveChartTests
{
    /// <summary>Checks a move shows the coordinates under the pointer as the tool tip of the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovePointer_ShowsTheValuesUnderThePointer()
    {
        LiveChart chart = new();
        var plot = chart.ViewModel!.WinUiPlot1vm!;
        plot.Plot.RenderInMemory();
        chart.ViewModel.IsXAxisDateTime = false;

        chart.MovePointer(Inside);

        await Assert.That(ToolTipService.GetToolTip(plot) as string).IsEqualTo(ChartPointerRules.HoverText(chart.ViewModel, Inside));
        await Assert.That(chart.DraggedPlottable).IsNull();
    }

    /// <summary>Checks an axis line that is being dragged follows the pointer and shows where it is, until it is let go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DraggedLines_FollowThePointer()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        var plot = model.WinUiPlot1vm!;
        model.IsXAxisDateTime = false;
        var level = plot.Plot.Add.HorizontalLine(double.MaxValue);
        var upright = plot.Plot.Add.VerticalLine(double.MaxValue);
        plot.Plot.RenderInMemory();
        var under = plot.Plot.GetCoordinateRect(Inside.X, Inside.Y, radius: 5, model.XAxis1, model.FirstYAxis);

        chart.DraggedPlottable = level;
        chart.MovePointer(Inside);
        chart.DraggedPlottable = upright;
        chart.MovePointer(Inside);
        chart.ReleasePointer();

        await Assert.That(level.Y).IsEqualTo(under.VerticalCenter);
        await Assert.That(level.Text).IsEqualTo($"{level.Y:0.00}");
        await Assert.That(upright.X).IsEqualTo(under.HorizontalCenter);
        await Assert.That(upright.Text).IsEqualTo($"{upright.X:0.00}");
        await Assert.That(chart.DraggedPlottable).IsNull();
        await Assert.That(plot.UserInputProcessor.IsEnabled).IsFalse();
    }

    /// <summary>Checks a left press with Control adds a coordinate marker, and any other press on empty space does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressPointer_AddsAMarkerOnlyWithControl()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        model.WinUiPlot1vm!.Plot.RenderInMemory();
        var atFirst = model.LabelCollection.Count;

        chart.PressPointer(Inside, true, VirtualKeyModifiers.None);
        var afterPlainPress = model.LabelCollection.Count;
        chart.PressPointer(Inside, true, VirtualKeyModifiers.Control);

        await Assert.That(afterPlainPress).IsEqualTo(atFirst);
        await Assert.That(model.LabelCollection.Count).IsEqualTo(atFirst + 1);
        await Assert.That(chart.DraggedPlottable).IsNull();
    }
}
