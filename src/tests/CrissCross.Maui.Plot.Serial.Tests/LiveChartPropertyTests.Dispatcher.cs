// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="LiveChart"/>.</summary>
[TUnit.Core.Executors.TestExecutor<ChartPumpedTaskpoolTestExecutor>]
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The number of kinds of step.</summary>
    private const int Actions = 14;

    /// <summary>Gets a generator of the text typed into a setting.</summary>
    private static Gen<string> Typed { get; } =
        Gen.OneOf("0", "-4", "0.5", "7", "1e300", "NaN", "wide", string.Empty, "Red", "#00FF00", "no color");

    /// <summary>Checks any use of the chart, its buttons, its settings and its touch input keeps it working.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AnyUse_KeepsTheChartWorking()
    {
        var step = Gen.Select(Gen.Int[0, Actions - 1], Gen.Int[0, PlotGenerators.Size], Gen.Int[0, PlotGenerators.Size], Typed, Drawn.Of);

        Gen.Select(Gen.Int[0, Kinds - 1], step.Array[1, Steps], Drawn.Of).Sample(
            static (kind, steps) =>
            {
                // Timed batches would sleep on the immediate scheduler, so background work waits to be pumped.
                var background = (ManualPumpScheduler)RxSchedulers.TaskpoolScheduler;

                // Timed batches would sleep on the immediate scheduler, so background work waits to be pumped.
                background.RunsAtOnce = false;

                // Timed batches would sleep on the immediate scheduler, so background work waits to be pumped.
                background.Clear();
                var chart = new LiveChart();
                Show(chart, kind);
                foreach (var (action, x, y, text) in steps)
                {
                    Act(chart, action, x, y, text);
                    background.RunAll();
                    PlotTestApp.Drain();
                }

                chart.Dispose();
                chart.Dispose();
                Show(chart, kind);
                chart.OpenPlotSettings();
                return chart.ReactivePlotConnection is null && chart.ViewModel.PlotLinesCollectionUI.Count == 0;
            },
            iter: PlotGenerators.ChartIterations * Kinds,
            threads: 1);
    }

    /// <summary>Checks the toolbar, batch and editor paths that need a connected series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ConnectedSeries_FollowTheToolbarAndTheEditors() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Name, Gen.Int[1, Samples], Drawn.Of).Sample(
            static (name, window) =>
            {
                var background = (ManualPumpScheduler)RxSchedulers.TaskpoolScheduler;
                background.RunsAtOnce = false;
                background.Clear();
                using var chart = new LiveChart { ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric(name, 0, Pair, Pair), PlotType.Line)] };
                background.RunAll();
                PlotTestApp.Drain();
                Click(chart, "Pointer");
                var isPointed = chart.ViewModel.SeriesSettings[0].IsCrossHairVisible;
                chart.OpenPlotSettings();
                var entries = Array.FindAll(Editors(chart), static view => view is Entry);
                var captions = Editors(chart);
                var batchWindow = Array.FindIndex(captions, static view => view is Label { Text: "Batch window (ms)" });
                ((Entry)captions[batchWindow + 1]).Text = $"{window}";
                PlotTestApp.Drain();

                // A window too long to be a time span is limited.
                captions = Editors(chart);
                batchWindow = Array.FindIndex(captions, static view => view is Label { Text: "Batch window (ms)" });
                ((Entry)captions[batchWindow + 1]).Text = "1e300";
                PlotTestApp.Drain();

                // An item with no name and no color still gets editors.
                chart.ViewModel.ChartObjectsCollection.Add(new() { ItemName = null, Color = null });
                chart.OpenPlotSettings();
                chart.OpenPlotSettings();
                chart.AssignLiveChartData(Data(UserPlotType.ScatterPoints), (UserPlotType)Actions);
                return isPointed && entries.Length > 0 && chart.ReactivePlotConnection is not null;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Uses a chart in one way.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="action">The kind of use.</param>
    /// <param name="x">The horizontal position, or a number that picks a control.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="text">The text to type.</param>
    private static void Act(LiveChart chart, int action, int x, int y, string text)
    {
        var view = chart.ViewModel.MauiPlot1vm!;
        string[] buttons = ["Lock", "Auto scale", "Pointer", "Crosshair", "Label", "Clear labels", "Clear crosshairs"];
        Action[] actions =
        [
            () => Click(chart, buttons[x % buttons.Length]),
            () => chart.OpenPlotSettings(),
            () => Edit(chart, x, text),
            () => Edit(chart, y, text),
            () => Toggle(chart, x),
            () => Choose(chart, x, y),
            () => Press(chart, x),
            () => Touch(view, (SKTouchAction)(x % (int)SKTouchAction.WheelChanged), new(x, y)),
            () => PlotGenerators.Draw(view),
            () => Unload(chart),
            () => Load(chart),
            () => chart.ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("series", 0, Pair, Pair), PlotType.Line)],
            () => chart.ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.DateTime("series", 0, [DateTime.UnixEpoch], [1]), PlotType.Scatter)],
            () => chart.YAxisName = new(x % Kinds == 0 ? [] : [text], y % Kinds == 0 ? [] : [PlotGenerators.Hex]),
        ];
        actions[action]();
    }

    /// <summary>Types into one of the text editors.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="index">A number that picks the editor.</param>
    /// <param name="text">The text.</param>
    private static void Edit(LiveChart chart, int index, string text)
    {
        var entries = Array.FindAll(Editors(chart), static view => view is Entry);
        if (entries.Length == 0)
        {
            return;
        }

        ((Entry)entries[index % entries.Length]).Text = text;
    }

    /// <summary>Changes one of the ticks.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="index">A number that picks the tick.</param>
    private static void Toggle(LiveChart chart, int index)
    {
        var rows = Array.FindAll(Editors(chart), static view => view is HorizontalStackLayout);
        if (rows.Length == 0)
        {
            return;
        }

        var toggle = (CheckBox)((HorizontalStackLayout)rows[index % rows.Length]).Children[1];
        toggle.IsChecked = !toggle.IsChecked;
    }

    /// <summary>Chooses from one of the lists.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="index">A number that picks the list.</param>
    /// <param name="choice">A number that picks the choice, or clears it.</param>
    private static void Choose(LiveChart chart, int index, int choice)
    {
        var lists = Array.FindAll(Editors(chart), static view => view is Picker);
        if (lists.Length == 0)
        {
            return;
        }

        var picker = (Picker)lists[index % lists.Length];
        picker.SelectedIndex = (choice % (picker.ItemsSource.Count + 1)) - 1;
    }

    /// <summary>Presses one of the edit buttons.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="index">A number that picks the button.</param>
    private static void Press(LiveChart chart, int index)
    {
        var buttons = Array.FindAll(Editors(chart), static view => view is Button);
        if (buttons.Length == 0)
        {
            return;
        }

        ((IButtonController)buttons[index % buttons.Length]).SendClicked();
    }
}
