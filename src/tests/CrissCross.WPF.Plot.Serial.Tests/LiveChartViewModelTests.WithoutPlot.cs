// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of the chart view model when parts of its chart were taken away, and of lines it cannot add.</summary>
public sealed partial class LiveChartViewModelTests
{
    /// <summary>The color of each line.</summary>
    private const string Color = "Red";

    /// <summary>The width and height of a drawn plot.</summary>
    private const int Side = 300;

    /// <summary>Verifies clearing and scaling work once the plot control is taken away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operations_WithoutAPlotControl_DoNotFail()
    {
        using LiveChartViewModel chart = new(new Grid());
        chart.YAxesSetup(new(["left"], [Color]));
        chart.WpfPlot1vm = null;
        chart.ClearContent();
        chart.ManualScaleY();

        await Assert.That(chart.YAxisList.Count).IsEqualTo(1);
    }

    /// <summary>Verifies a pointer that moves is still published when the chart has no Y axis left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovingThePointer_WithoutAYAxis_PublishesThePosition()
    {
        using LiveChartViewModel chart = new(new Grid());
        chart.YAxisList.Clear();
        var count = 0;
        using var watching = chart.MouseCoordinatesObservable.Subscribe(_ => count++);
        _ = chart.WpfPlot1vm!.ApplyTemplate();
        chart.WpfPlot1vm.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });

        await Assert.That(count).IsEqualTo(1);
    }

    /// <summary>Verifies a chart with no Y axis left still names and marks the place under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerOverAChart_WithoutAYAxis_DoesNotFail()
    {
        LiveChart chart = new();
        using var model = chart.ViewModel!;
        _ = model.WpfPlot1vm!.Plot.GetImage(Side, Side);
        model.YAxisList.Clear();
        ChartPointer.Move(chart);
        ChartPointer.Press(chart);
        _ = ChartPointerRules.Press(model, default, addsMarker: true);

        var (hasTooltip, markers) = new PointerOverAChartWithoutAYAxisDoesNotFailObservation(model.WpfPlot1vm.ToolTip is string, model.LabelCollection.Count);

        using (Assert.Multiple())
        {
            await Assert.That(hasTooltip).IsTrue();
            await Assert.That(markers).IsEqualTo(1);
        }
    }

    /// <summary>Verifies clearing releases menu entries with and without a command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearContent_EmptiesTheControlMenu()
    {
        using LiveChartViewModel chart = new(new Grid());
        chart.ControlMenu.Add(new("plain", Color));
        chart.ControlMenu.Add(new("command", Color) { IsCheckedCmd = ReactiveCommand.Create(static () => { }) });
        chart.ClearContent();

        await Assert.That(chart.ControlMenu.Count).IsEqualTo(0);
    }
}
