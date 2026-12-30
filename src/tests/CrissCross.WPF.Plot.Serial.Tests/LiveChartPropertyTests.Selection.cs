// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks choosing a series in the legend, and what the live chart does without a view model or axis names.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The most series in a test.</summary>
    private const int MostSeries = 4;

    /// <summary>The points of a small series.</summary>
    private static readonly double[] Values = [1, 2, 3];

    /// <summary>Checks a click on a series name shows its properties, and a second click hides them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClickingASeriesName_ShowsAndHidesItsProperties()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[1, MostSeries], Gen.Int[0, MostSeries - 1], Drawn.Of),
            static input =>
            {
                var (count, pick) = input;
                var index = pick % count;
                using var host = new ChartHost();
                var chart = host.Chart;
                chart.LegendPosition = LegendPosition.Right;
                host.Model.YAxesSetup(new(["Value"], ["#FFFFFF"]));
                Window window = new() { Content = chart, ShowInTaskbar = false };
                window.Show();
                try
                {
                    for (var i = 0; i < count; i++)
                    {
                        host.Model.InitializeLinesForScatterPoints(new($"series{i}", Values, Values, 0));
                    }

                    Settle(window);
                    var name = FindText(chart.RightLegendViewer, $"series{index}")!;
                    var settings = host.Model.PlotLinesCollectionUI[index].ChartSettings;

                    Release(name);
                    Settle(window);
                    var panel = chart.RightPropertiesPanel;
                    var isShown = host.Model.SelectedSetting == settings
                        && panel.Visibility == Visibility.Visible
                        && panel.ViewModel!.SelectedSetting == settings
                        && panel.ViewModel.ItemName == settings.ItemName;

                    Release(name);
                    Settle(window);
                    var isHidden = host.Model.SelectedSetting is null && panel.Visibility == Visibility.Collapsed;

                    name.DataContext = null;
                    Release(name);
                    return isShown && isHidden && host.Model.SelectedSetting is null;
                }
                finally
                {
                    window.Content = null;
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the axes are rebuilt only for names that come with colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YAxisName_NeedsNamesAndColors()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[-1, MostSeries], Gen.Int[-1, MostSeries], Drawn.Of),
            static input =>
            {
                var (names, colors) = input;
                using var host = new ChartHost();
                var before = host.Model.YAxisList.Count;
                host.Chart.YAxisName = new(List(names, "axis")!, List(colors, "#FF000")!);
                return host.Model.YAxisList.Count == (names > 0 && colors > 0 ? Math.Min(names, colors) : before);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a chart whose view model was taken away ignores new sources, axis names and presses.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AChartWithoutAViewModel_IgnoresInput()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, MostSeries],
            static count =>
            {
                using var host = new ChartHost();
                var model = host.Model;
                model.YAxesSetup(new(["Value"], ["#FFFFFF"]));
                var axes = model.YAxisList.Count;
                host.Chart.ViewModel = null;
                try
                {
                    var sources = new IReactivePlotSource[count];
                    for (var i = 0; i < count; i++)
                    {
                        sources[i] = ReactivePlotSource.FromSignalPoints(ReactiveUI.Primitives.Signals.Signal.Silent<PlotSeriesPoints>());
                    }

                    host.Chart.ReactivePlotSources = sources;
                    host.Chart.YAxisName = new(List(count, "axis")!, List(count, "#FF000")!);
                    ChartPointer.Press(host.Chart);
                    return model.SeriesSettings.Count == 0 && model.YAxisList.Count == axes;
                }
                finally
                {
                    host.Chart.ViewModel = model;
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Makes a list of names, or none.</summary>
    /// <param name="count">How many to make, or less than zero for no list.</param>
    /// <param name="start">The start of each name.</param>
    /// <returns>The list.</returns>
    private static List<string>? List(int count, string start)
    {
        if (count < 0)
        {
            return null;
        }

        List<string> names = [];
        for (var i = 0; i < count; i++)
        {
            names.Add($"{start}{i}");
        }

        return names;
    }

    /// <summary>Lays the window out and runs the queued work.</summary>
    /// <param name="window">The window.</param>
    private static void Settle(Window window)
    {
        window.UpdateLayout();
        window.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
    }

    /// <summary>Releases the left mouse button over an element.</summary>
    /// <param name="element">The element.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Release(UIElement element) =>
        element.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseUpEvent });

    /// <summary>Finds the text block that shows a text.</summary>
    /// <param name="root">The element to search.</param>
    /// <param name="text">The text.</param>
    /// <returns>The text block, or null.</returns>
    private static TextBlock? FindText(DependencyObject root, string text)
    {
        if (root is TextBlock block && block.Text == text)
        {
            return block;
        }

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            if (FindText(VisualTreeHelper.GetChild(root, i), text) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
