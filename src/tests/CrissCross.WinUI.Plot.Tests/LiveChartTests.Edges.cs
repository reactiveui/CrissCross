// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Windows.System;
#if REACTIVE_SHIM
using PortableColorPicker = CrissCross.Reactive.WinUI.UI.PortableColorPicker;
#else
using PortableColorPicker = CrissCross.WinUI.UI.PortableColorPicker;
#endif

namespace CrissCross.WinUI.Plot.Tests;

/// <content>The less common paths of the chart: date axes, missing view models and settings that are not valid.</content>
public sealed partial class LiveChartTests
{
    /// <summary>A day number a date axis can show.</summary>
    private const double KnownDay = 45_000;

    /// <summary>A position far beyond the last date a date axis can show.</summary>
    private const double BeyondTheCalendar = 1e12;

    /// <summary>Checks a date axis writes the pointer position as a date, and marks it and drags to it as one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DateAxis_WritesPositionsAsDates()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        var plot = model.WinUiPlot1vm!;
        model.IsXAxisDateTime = true;

        // A chart follows its data until it is unlocked, which would replace these limits when it is drawn.
        plot.Plot.Axes.ContinuouslyAutoscale = false;
        plot.Plot.Axes.SetLimitsX(KnownDay, KnownDay + 1, model.XAxis1);
        var upright = plot.Plot.Add.VerticalLine(KnownDay);
        plot.Plot.RenderInMemory();
        var labels = model.LabelCollection.Count;

        var hover = ChartPointerRules.HoverText(model, Inside);
        chart.PressPointer(Inside, true, VirtualKeyModifiers.Control);
        chart.DraggedPlottable = upright;
        chart.MovePointer(Inside);

        await Assert.That(hover).IsNotNull();
        await Assert.That(model.LabelCollection.Count).IsEqualTo(labels + 1);
        await Assert.That(upright.Text).IsEqualTo(AxisDates.ToText(upright.X, "T"));
    }

    /// <summary>Checks a position a date axis cannot show as a date gets no text, no marker and no drag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAxis_IgnoresPositionsThatAreNotDates()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        var plot = model.WinUiPlot1vm!;
        model.IsXAxisDateTime = true;

        // A chart follows its data until it is unlocked, which would replace these limits when it is drawn.
        plot.Plot.Axes.ContinuouslyAutoscale = false;
        plot.Plot.Axes.SetLimitsX(BeyondTheCalendar, BeyondTheCalendar + BeyondTheCalendar, model.XAxis1);
        var upright = plot.Plot.Add.VerticalLine(KnownDay);
        plot.Plot.RenderInMemory();
        var labels = model.LabelCollection.Count;

        var hover = ChartPointerRules.HoverText(model, Inside);
        chart.PressPointer(Inside, true, VirtualKeyModifiers.Control);
        chart.DraggedPlottable = upright;
        chart.MovePointer(Inside);

        await Assert.That(hover).IsNull();
        await Assert.That(model.LabelCollection.Count).IsEqualTo(labels);
        await Assert.That(upright.X).IsEqualTo(KnownDay);
    }

    /// <summary>Checks sources that all draw dates give the chart a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateSources_GiveTheChartADateAxis()
    {
        IReactivePlotSource[] dates = [ReactivePlotSource.FromDateTimeLive(new(SeriesName, 0), Observable.Empty<TimestampedValue>())];
        IReactivePlotSource[] numbers = [ReactivePlotSource.FromLive(new(SeriesName, 0), Observable.Empty<PlotDataPoint>())];
        LiveChart chart = new();

        chart.ReactivePlotSources = dates;
        var withDates = chart.ViewModel!.IsXAxisDateTime;
        chart.YAxisName = new(["Pressure"], ["#FF0000"]);
        chart.ReactivePlotSources = numbers;

        await Assert.That(withDates).IsTrue();
        await Assert.That(chart.ViewModel.IsXAxisDateTime).IsFalse();
    }

    /// <summary>Checks a chart whose view model was taken away still takes its settings, and names no axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChartWithoutAViewModel_StillTakesItsSettings()
    {
        LiveChart chart = new() { LegendWidth = SelectorWidth };
        chart.ViewModel = null;

        chart.TitleContent = NewName;
        chart.LegendPosition = LegendPosition.Right;
        chart.UseFixedNumberOfPoints = true;
        chart.NumberPointsPlotted = FewPoints;
        chart.YAxisName = new(["Pressure"], ["#FF0000"]);

        await Assert.That(chart.TitleContent).IsEqualTo(NewName);
        await Assert.That(chart.LegendPosition).IsEqualTo(LegendPosition.Right);
        await Assert.That(chart.UseFixedNumberOfPoints).IsTrue();
        await Assert.That(chart.NumberPointsPlotted).IsEqualTo(FewPoints);
        await Assert.That(chart.LegendWidth).IsEqualTo(SelectorWidth);
    }

    /// <summary>Checks series data handed over with its kind is drawn, and data of another kind is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AssignLiveChartData_DrawsDataOfTheKindItSays()
    {
        PlotSeriesPoints points = new(SeriesName, Xs, Ys, 0);
        LiveChart drawn = new();
        LiveChart ignored = new();

        drawn.AssignLiveChartData(new LiveChart.SignalXYPoints(points), UserPlotType.SignalXYPoints);
        ignored.AssignLiveChartData(new LiveChart.SignalXYPoints(points), UserPlotType.ScatterPoints);

        await Assert.That(drawn.ViewModel!.PlotLinesCollectionUI.Count).IsEqualTo(1);
        await Assert.That(ignored.ViewModel!.PlotLinesCollectionUI.Count).IsEqualTo(0);
    }

    /// <summary>Checks a series with no name has an empty row, and a series added later gets a row too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesSelectors_FollowTheSeries()
    {
        LiveChart chart = new() { SignalWithPoints = new(SeriesName, Xs, Ys, 0) };
        var top = (StackPanel)chart.TopLegendViewer.Content;
        var before = top.Children.Count;
        chart.ViewModel!.PlotLinesCollectionUI[0].ChartSettings.ItemName = null;
        var unnamed = (string)((Button)((StackPanel)top.Children[0]).Children[1]).Content;

        PlotSeriesPoints[] two = [new(SeriesName, Xs, Ys, 0), new("Second", Xs, Ys, 0)];
        chart.SignalsWithPoints = two;

        await Assert.That(before).IsEqualTo(1);
        await Assert.That(unnamed).IsEqualTo(string.Empty);
        await Assert.That(top.Children.Count).IsEqualTo(chart.ViewModel.PlotLinesCollectionUI.Count);
    }

    /// <summary>Checks a shown chart shows the settings of the series whose name is pressed in the panel that edits one series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownChart_ShowsTheSelectedSeriesInThePanel()
    {
        LiveChart chart = new() { SignalWithPoints = new(SeriesName, Xs, Ys, 0) };
        var shown = false;
        var hidden = false;
        await TestWindow.Show(chart, async () =>
        {
            _ = await TestWindow.WaitUntil(() => chart.RightPropertiesPanel.ViewModel is not null);
            var name = (Button)((StackPanel)((StackPanel)chart.TopLegendViewer.Content).Children[0]).Children[1];
            new ButtonAutomationPeer(name).Invoke();
            shown = await TestWindow.WaitUntil(() => chart.RightPropertiesPanel.Visibility == Visibility.Visible && chart.RightPropertiesPanel.ViewModel!.ItemName == SeriesName);
            ((System.Windows.Input.ICommand)chart.ViewModel!.LinePropCommand).Execute(null);
            hidden = await TestWindow.WaitUntil(() => chart.RightPropertiesPanel.Visibility == Visibility.Collapsed);
        });

        await Assert.That(shown).IsTrue();
        await Assert.That(hidden).IsTrue();
    }

    /// <summary>Checks the settings report text that is not valid, refuse a range with no axis chosen, and take a color and a choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsEditors_RefuseWhatIsNotValid()
    {
        IReactivePlotSource[] sources = [ReactivePlotSource.FromUpdates(new("Streamer", 0), PlotType.Streamer, Observable.Return(Update("Streamer", PlotType.Streamer)))];
        LiveChart chart = new() { NumberPointsPlotted = FewPoints };
        var countKept = false;
        var noAxisRefused = false;
        var colorWritten = false;
        var choiceKept = false;
        await TestWindow.Show(chart, async () =>
        {
            chart.ReactivePlotSources = sources;
            _ = await TestWindow.WaitUntil(() => chart.ViewModel!.SeriesSettings.Count == sources.Length);
            var settings = await OpenLoadedSettings(chart);
            var series = chart.ViewModel!.SeriesSettings[0];

            var count = Named<TextBox>(settings, "Displayed point count");
            _ = count.Focus(FocusState.Programmatic);
            count.Text = "none";
            _ = chart.PlotSettings.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => count.FocusState == FocusState.Unfocused);
            countKept = chart.NumberPointsPlotted == FewPoints;

            Find<ComboBox>(settings, "Select the vertical axis whose range will be set.")?.SelectedIndex = -1;
            foreach (var picker in AllOf<ComboBox>(settings))
            {
                if (picker.Items.Count > 0 && picker.Items[0] is ComboBoxItem)
                {
                    picker.SelectedIndex = -1;
                }
            }

            Press(settings, "Apply fixed ranges");
            noAxisRefused = chart.ViewModel.WinUiPlot1vm!.Plot.Axes.ContinuouslyAutoscale;

            var color = Named<PortableColorPicker>(settings, "Series color");
            color.SelectedColor = Microsoft.UI.Colors.Teal;
            colorWritten = Brushes.ToColor(series.Color) == Microsoft.UI.Colors.Teal;

            var mode = Named<ComboBox>(settings, "Streaming display");
            var before = series.StreamerViewMode;
            mode.SelectedIndex = -1;
            choiceKept = series.StreamerViewMode == before;
        });

        await Assert.That(countKept).IsTrue();
        await Assert.That(noAxisRefused).IsTrue();
        await Assert.That(colorWritten).IsTrue();
        await Assert.That(choiceKept).IsTrue();
    }

    /// <summary>Finds every control of a type below an element.</summary>
    /// <typeparam name="T">The type of the control.</typeparam>
    /// <param name="root">The element to search below.</param>
    /// <returns>The controls.</returns>
    private static List<T> AllOf<T>(DependencyObject root)
        where T : FrameworkElement
    {
        List<T> found = [];
        if (root is T match)
        {
            found.Add(match);
        }

        foreach (var child in ChildrenOf(root))
        {
            found.AddRange(AllOf<T>(child));
        }

        return found;
    }
}
