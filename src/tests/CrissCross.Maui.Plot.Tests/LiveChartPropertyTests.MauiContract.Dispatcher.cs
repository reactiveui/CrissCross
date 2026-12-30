// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Primitives.Reactive.Signals;
#else
using ReactiveUI.Primitives.Signals;
#endif
using Interactivity = CrissCross.Plot.Interactivity;
using Plottables = CrissCross.Plot.Plottables;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks what the chart interfaces promise, through the interfaces.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The largest generated setting.</summary>
    private const int Largest = 1000;

    /// <summary>The largest generated line width or marker size.</summary>
    private const int LargestStroke = 20;

    /// <summary>A series color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The points of an area.</summary>
    private static readonly double[] Points = [1, 2];

    /// <summary>Checks both ways of binding to a chart draw one series for each source, on that chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Binder_Bind_DrawsOneSeriesForEachSourceOnTheChart() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Most], Gen.Int[1, Most], Gen.Bool, Drawn.Of).Sample(
            static (series, points, hasOptions) =>
            {
                using var chart = new LiveChartViewModel(null);
                var updates = new Signal<ReactivePlotUpdate>[series];
                var sources = new IReactivePlotSource[series];
                for (var i = 0; i < series; i++)
                {
                    updates[i] = new();
                    sources[i] = ReactivePlotSource.FromUpdates(new($"{Label}{i}", 0), PlotType.Signal, updates[i]);
                }

                using var connection = Bind(new ReactivePlotBinder(), chart, sources, hasOptions);
                var values = new double[points];
                for (var i = 0; i < series; i++)
                {
                    updates[i].OnNext(new(sources[i].Key, PlotType.Signal, ReactivePlotUpdateKind.Append, values, values, PlotXAxisKind.Numeric, 0));
                }

                PlotTestApp.Drain();
                var drawn = chart.PlotLinesCollectionUI.Count;
                foreach (var signal in updates)
                {
                    signal.Dispose();
                }

                return drawn == series && connection.CurrentState == ReactivePlotConnectionState.Active;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks each setting of a series is kept without changing the others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlottableUI_KeepsEachSetting() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[0, Largest], Gen.Int[0, Largest], Gen.Bool, Drawn.Of).Sample(
            static (isAuto, isManual, mode, count, isFixed) =>
            {
                using var chart = new LiveChartViewModel(null);
                chart.InitializeLinesForScatterPoints(new(Label, [1], [1], 0));
                var series = chart.PlotLinesCollectionUI[0];
                using var other = new LiveChartViewModel(null);
                other.InitializeLinesForScatterPoints(new(Label, [1], [1], 0));
                var settings = other.PlotLinesCollectionUI[0].ChartSettings;
                series.ChartSettings = settings;
                series.AutoScale = isAuto;
                series.ManualScale = isManual;
                series.Mode = mode;
                series.NumberPointsPlotted = count;
                series.UseFixedNumberOfPoints = isFixed;
                return series.AutoScale == isAuto
                    && series.ManualScale == isManual
                    && series.Mode == mode
                    && series.NumberPointsPlotted == count
                    && series.UseFixedNumberOfPoints == isFixed
                    && ReferenceEquals(series.ChartSettings, settings)
                    && settings.ItemName == Label;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a data logger is added to the plot in the given color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataLoggerUI_CreateDataLogger_AddsALineOfTheColor() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(
            static (red, green, blue) =>
            {
                using var plot = new PlotControl();
                using Signal<CappedSeriesValues> values = new();
                using var ui = new DataLoggerUI(plot, values, Red);
                var before = plot.Plot.PlottableList.Count;
                ui.CreateDataLogger($"#{red:X2}{green:X2}{blue:X2}");
                var color = ui.PlotLine!.Color;
                return plot.Plot.PlottableList.Count == before + 1
                    && ReferenceEquals(plot.Plot.PlottableList[^1], ui.PlotLine)
                    && color.R == red && color.G == green && color.B == blue;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the scale, plot list, menu and input processor of the plot control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MauiPlot_BehavesAsAPlotControl() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Most], Gen.Int[0, Largest], Gen.Int[0, Largest], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (scale, x, y, hasMenu, isDispatched) =>
            {
                using var plot = new MauiPlot();
                var menu = new RecordingPlotMenu();
                plot.DisplayScale = scale;
                var kept = plot.DetectDisplayScale();
                plot.Menu = hasMenu ? menu : null;
                plot.ShowContextMenu(new(x, y));
                var processor = plot.UserInputProcessor;
                var replaced = new CrissCross.Plot.Plot();
                plot.Reset(replaced);
                PlotGenerators.Draw(plot);
                plot.SetCursor(Cursor.Hand);
                PlotTestApp.Drain();
                PlotTestApp.SetDispatch(isDispatched, true);
                plot.Refresh();
                var queued = PlotTestApp.PendingCount;
                PlotTestApp.SetDispatch(false, true);
                PlotTestApp.Drain();
                return PlotGenerators.IsNear(kept, scale)
                    && menu.Shown.Count == (hasMenu ? 1 : 0)
                    && (!hasMenu || (PlotGenerators.IsNear(menu.Shown[0].X, x) && PlotGenerators.IsNear(menu.Shown[0].Y, y)))
                    && ReferenceEquals(plot.UserInputProcessor, processor)
                    && ReferenceEquals(processor.PlotControl, plot)
                    && ReferenceEquals(plot.Multiplot.GetPlot(0), replaced)
                    && replaced.RenderManager.LastRender.FigureRect.Width > 0
                    && plot.GRContext is null
                    && queued == (isDispatched ? 1 : 0);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the line mode and legend choice of a style decide what a points series shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesStyle_DecidesWhatIsShown() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<PlotLineMode>(), Gen.Bool, Gen.Int[1, LargestStroke], Gen.Int[1, LargestStroke], Gen.Enum<PlotBaselineMode>(), Drawn.Of).Sample(
            static (mode, inLegend, width, size, baseline) =>
            {
                using var chart = new LiveChartViewModel(null);
                using Signal<ReactivePlotUpdate> updates = new();
                PlotSeriesKey key = new(Label, 0);
                var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
                using var connection = new ReactivePlotBinder().Bind(chart, [ReactivePlotSource.FromUpdates(key, PlotType.Area, updates)], options);
                var style = new ReactivePlotSeriesStyle { Color = Red, LineWidth = width, MarkerSize = size, LineMode = mode, BaselineMode = baseline, ShowInLegend = inLegend };
                updates.OnNext(new ReactivePlotUpdate(key, PlotType.Area, ReactivePlotUpdateKind.Replace, Points, Points, PlotXAxisKind.Numeric, 0) with { Style = style });
                PlotTestApp.Drain();
                Plottables.Scatter? area = null;
                foreach (var plottable in chart.MauiPlot1vm!.Plot.PlottableList)
                {
                    area ??= plottable as Plottables.Scatter;
                }

                return area is not null
                    && area.IsVisible == (mode != PlotLineMode.Hidden)
                    && area.LegendText == (inLegend ? Label : string.Empty)
                    && area.FillY == (baseline != PlotBaselineMode.None);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Records where a menu is shown.</summary>
    private sealed class RecordingPlotMenu : IPlotMenu
    {
        /// <inheritdoc/>
        public List<ContextMenuItem> ContextMenuItems { get; set; } = [];

        /// <summary>Gets the positions the menu was shown at.</summary>
        internal List<Pixel> Shown { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void ShowContextMenu(Pixel pixel) => Shown.Add(pixel);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Reset() => Clear();

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Clear() => ContextMenuItems.Clear();

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Add(string label, Action<CrissCross.Plot.Plot> action) => ContextMenuItems.Add(new() { Label = label, OnInvoke = action });

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void AddSeparator() => ContextMenuItems.Add(new() { IsSeparator = true });
    }
}
