// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TUnit.Core.Executors;
using Windows.System;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for the WinUI <see cref="LiveChart"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed partial class LiveChartTests
{
    /// <summary>The name of the sample series.</summary>
    private const string SeriesName = "Series";

    /// <summary>The name a series is given during a test.</summary>
    private const string NewName = "Renamed";

    /// <summary>The title a shown chart is given.</summary>
    private const string ShownTitle = "Shown";

    /// <summary>A valid line width.</summary>
    private const double ValidWidth = 4;

    /// <summary>The width of the column beside the plot.</summary>
    private const double SideWidth = 120;

    /// <summary>The width of the series selector beside the chart.</summary>
    private const double SelectorWidth = 90;

    /// <summary>A point limit.</summary>
    private const int FewPoints = 25;

    /// <summary>A pointer position inside the plot.</summary>
    private static readonly Pixel Inside = new(150F, 100F);

    /// <summary>Checks a new chart has a plot control, a view model and its parts, with the plot following the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewChart_HasItsParts()
    {
        LiveChart chart = new();
        var plot = chart.ViewModel!.WinUiPlot1vm!;

        await Assert.That(chart.First).IsFalse();
        await Assert.That(chart.Content).IsTypeOf<Grid>();
        await Assert.That(plot.Plot.Axes.ContinuouslyAutoscale).IsTrue();
        await Assert.That(plot.UserInputProcessor.IsEnabled).IsFalse();
        await Assert.That(chart.ChartTitleTextBlock.Text).IsEqualTo("Title");
        await Assert.That(chart.RightPropertiesPanel.Visibility).IsEqualTo(Visibility.Collapsed);
        await Assert.That(chart.TopLegendViewer.Content).IsTypeOf<StackPanel>();
        await Assert.That(chart.RightLegendViewer.Content).IsTypeOf<StackPanel>();
        await Assert.That(ReferenceEquals(chart.ControlMenu, chart.ViewModel.ControlMenu)).IsTrue();
        await Assert.That(ReferenceEquals(chart.DataContext, chart.ViewModel)).IsTrue();
        await Assert.That(chart.PlotSettings.Icon.ToString()).IsEqualTo("Md_cog");
    }

    /// <summary>Checks the settings of the chart reach the view model and the layout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_ReachTheViewModelAndTheLayout()
    {
        LiveChart chart = new()
        {
            TitleContent = "Measurements",
            LegendPosition = LegendPosition.Right,
            UseFixedNumberOfPoints = true,
            NumberPointsPlotted = FewPoints,
            RightWidth = new(SideWidth),
            LegendWidth = SelectorWidth,
        };

        await Assert.That(chart.ViewModel!.Title).IsEqualTo("Measurements");
        await Assert.That(chart.ViewModel.LegendPosition).IsEqualTo(LegendPosition.Right);
        await Assert.That(chart.ViewModel.UseFixedNumberOfPoints).IsTrue();
        await Assert.That(chart.ViewModel.NumberPointsPlotted).IsEqualTo(FewPoints);
        await Assert.That(chart.RightLegendViewer.Width).IsEqualTo(SelectorWidth);
        await Assert.That(chart.RightWidth.Value).IsEqualTo(SideWidth);
    }

    /// <summary>Checks a shown chart shows its title and puts the series selector where the view model says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownChart_FollowsItsViewModel()
    {
        LiveChart chart = new();
        var top = Visibility.Collapsed;
        var right = Visibility.Collapsed;
        var title = string.Empty;
        var hiddenTitle = Visibility.Visible;
        await TestWindow.Show(chart, async () =>
        {
            chart.ViewModel!.Title = ShownTitle;
            chart.ViewModel.LegendPosition = LegendPosition.Right;
            _ = await TestWindow.WaitUntil(() => chart.RightLegendViewer.Visibility == Visibility.Visible && chart.ChartTitleTextBlock.Text == ShownTitle);
            top = chart.TopLegendViewer.Visibility;
            right = chart.RightLegendViewer.Visibility;
            title = chart.ChartTitleTextBlock.Text;
            chart.ViewModel.Title = " ";
            _ = await TestWindow.WaitUntil(() => chart.ChartTitleTextBlock.Visibility == Visibility.Collapsed);
            hiddenTitle = chart.ChartTitleTextBlock.Visibility;
        });

        await Assert.That(top).IsEqualTo(Visibility.Collapsed);
        await Assert.That(right).IsEqualTo(Visibility.Visible);
        await Assert.That(title).IsEqualTo(ShownTitle);
        await Assert.That(hiddenTitle).IsEqualTo(Visibility.Collapsed);
    }

    /// <summary>Checks a row of the series selector shows a series, follows its settings and toggles it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LegendRow_FollowsAndTogglesItsSeries()
    {
        using ChartObjects settings = new(SeriesName, "Red");
        SeriesStub series = new(settings);
        ChartObjects? selected = null;
        CompositeDisposable subscriptions = [];
        var row = LiveChart.CreateLegendRow(series, chosen => selected = chosen, subscriptions);
        var visible = (CheckBox)row.Children[0];
        var name = (Button)row.Children[1];
        var shownAtFirst = visible.IsChecked;

        settings.ItemName = NewName;
        var renamed = (string)name.Content;
        new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(name).Invoke();
        visible.IsChecked = !settings.IsChecked;
        var toggled = settings.IsChecked == visible.IsChecked;
        subscriptions.Dispose();
        settings.ItemName = "Ignored";

        await Assert.That(shownAtFirst).IsNotNull();
        await Assert.That(renamed).IsEqualTo(NewName);
        await Assert.That(toggled).IsTrue();
        await Assert.That((string)name.Content).IsEqualTo(NewName);
        await Assert.That(ReferenceEquals(selected, settings)).IsTrue();
    }

    /// <summary>Checks the sources share a date axis only when every one of them draws dates of one kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UsesDateAxis_NeedsOneKindOfDateAxis()
    {
        var dates = ReactivePlotSource.FromDateTimeLive(new(SeriesName, 0), Observable.Empty<TimestampedValue>());
        var numbers = ReactivePlotSource.FromLive(new(SeriesName, 0), Observable.Empty<PlotDataPoint>());
        var unknown = ReactivePlotSource.FromUpdates(new(SeriesName, 0), PlotType.Signal, Observable.Empty<ReactivePlotUpdate>());
        IReactivePlotSource[] onlyDates = [dates];
        IReactivePlotSource[] datesAndUnknown = [dates, unknown];
        IReactivePlotSource[] mixed = [dates, numbers];
        IReactivePlotSource[] onlyNumbers = [numbers];
        IReactivePlotSource[] none = [];

        await Assert.That(ChartPointerRules.UsesDateAxis(onlyDates)).IsTrue();
        await Assert.That(ChartPointerRules.UsesDateAxis(datesAndUnknown)).IsTrue();
        await Assert.That(ChartPointerRules.UsesDateAxis(mixed)).IsFalse();
        await Assert.That(ChartPointerRules.UsesDateAxis(onlyNumbers)).IsFalse();
        await Assert.That(ChartPointerRules.UsesDateAxis(none)).IsFalse();
    }

    /// <summary>Checks the cursor over an axis line says which way the line can be dragged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CursorFor_SaysWhichWayALineDrags()
    {
        using PlotModel plot = new();
        var upright = plot.Add.VerticalLine(1);
        upright.IsDraggable = true;
        var level = plot.Add.HorizontalLine(1);
        level.IsDraggable = true;
        var still = plot.Add.VerticalLine(1);

        await Assert.That(ChartPointerRules.DragCursor(null)).IsEqualTo(PlotCursor.Arrow);
        await Assert.That(ChartPointerRules.DragCursor(upright)).IsEqualTo(PlotCursor.SizeWestEast);
        await Assert.That(ChartPointerRules.DragCursor(level)).IsEqualTo(PlotCursor.SizeNorthSouth);
        await Assert.That(ChartPointerRules.DragCursor(still)).IsEqualTo(PlotCursor.Arrow);
    }

    /// <summary>Checks only a left press with Control held adds a coordinate marker.</summary>
    /// <param name="isLeft">Whether the left button is down.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <param name="expected">Whether a marker is added.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, VirtualKeyModifiers.Control, true)]
    [Arguments(true, VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift, true)]
    [Arguments(true, VirtualKeyModifiers.Shift, false)]
    [Arguments(true, VirtualKeyModifiers.None, false)]
    [Arguments(false, VirtualKeyModifiers.Control, false)]
    public async Task AddsCoordinateMarker_NeedsALeftPressWithControl(bool isLeft, VirtualKeyModifiers modifiers, bool expected) =>
        await Assert.That(LiveChart.AddsCoordinateMarker(isLeft, modifiers)).IsEqualTo(expected);

    /// <summary>Checks a press with Control adds a marker with its coordinates, and a plain press on nothing picks up nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressPointer_AddsAMarkerOrPicksUpALine()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        model.WinUiPlot1vm!.Plot.RenderInMemory();
        var labelsAtFirst = model.LabelCollection.Count;

        var afterMarker = ChartPointerRules.Press(model, Inside, true);
        var labels = model.LabelCollection.Count;
        var afterPlainPress = ChartPointerRules.Press(model, Inside, false);
        var withoutModel = ChartPointerRules.Press(null, Inside, false);

        await Assert.That(afterMarker).IsNull();
        await Assert.That(labels).IsEqualTo(labelsAtFirst + 1);
        await Assert.That(afterPlainPress).IsNull();
        await Assert.That(withoutModel).IsNull();
    }

    /// <summary>Checks the text under the pointer gives the coordinates, as a date on a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task HoverText_GivesTheCoordinates()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        model.WinUiPlot1vm!.Plot.RenderInMemory();
        model.IsXAxisDateTime = false;
        var numbers = ChartPointerRules.HoverText(model, Inside);
        var coordinates = model.WinUiPlot1vm.Plot.GetCoordinates(Inside, model.XAxis1, model.FirstYAxis);

        await Assert.That(numbers).IsNotNull();
        await Assert.That(numbers!).StartsWith($"X: {coordinates.X.ToString("F3", CultureInfo.CurrentCulture)}");
        await Assert.That(numbers).Contains("Y: ");
    }

    /// <summary>Checks the text of an editor reaches its setting only when it is valid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commit_WritesOnlyValidText()
    {
        using ChartObjects settings = new(SeriesName, "Red");
        var binding = SettingsBinding.Create(settings, nameof(ChartObjects.LineWidth));
        var before = settings.LineWidth;

        var refused = LiveChart.Commit(binding, "-4", CultureInfo.InvariantCulture);
        var afterRefusal = settings.LineWidth;
        var taken = LiveChart.Commit(binding, "4", CultureInfo.InvariantCulture);

        await Assert.That(refused).IsFalse();
        await Assert.That(afterRefusal).IsEqualTo(before);
        await Assert.That(taken).IsTrue();
        await Assert.That(settings.LineWidth).IsEqualTo(ValidWidth);
    }

    /// <summary>A series that has settings and nothing else, for a row of the series selector.</summary>
    /// <param name="settings">The settings.</param>
    private sealed class SeriesStub(ChartObjects settings) : IPlottableUI
    {
        /// <inheritdoc/>
        public bool AutoScale { get; set; }

        /// <inheritdoc/>
        public bool ManualScale { get; set; }

        /// <inheritdoc/>
        public int Mode { get; set; }

        /// <inheritdoc/>
        public int NumberPointsPlotted { get; set; }

        /// <inheritdoc/>
        public bool UseFixedNumberOfPoints { get; set; }

        /// <inheritdoc/>
        public ChartObjects ChartSettings { get; set; } = settings;

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
