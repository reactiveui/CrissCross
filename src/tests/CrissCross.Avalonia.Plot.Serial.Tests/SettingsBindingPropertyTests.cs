// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks the settings editor's bindings read and write the property they name.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class SettingsBindingPropertyTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "Series";

    /// <summary>Verifies each series setting is read through its binding, whatever value it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_ReadsEverySeriesSetting() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int[1, 100], Gen.Enum<PlotLineMode>(), Gen.Enum<PlotBaselineMode>(), Gen.Enum<StreamerViewMode>(), Drawn.Of).Sample(
            static (flag, number, line, baseline, view) =>
            {
                using var settings = new ReactivePlotSeriesSettings(new(SeriesName, 0), PlotType.Line, "red");
                settings.SeriesLabel = number.ToString(System.Globalization.CultureInfo.InvariantCulture);
                settings.IsVisible = flag;
                settings.IsPaused = flag;
                settings.IsCrossHairVisible = flag;
                settings.ShowInLegend = flag;
                settings.LineWidth = number;
                settings.MarkerSize = number;
                settings.SamplePeriod = number;
                settings.Baseline = number;
                settings.MaxPoints = number;
                settings.LineMode = line;
                settings.BaselineMode = baseline;
                settings.StreamerViewMode = view;
                return Reads(settings, nameof(settings.SeriesLabel), settings.SeriesLabel)
                    && Reads(settings, nameof(settings.IsVisible), flag)
                    && Reads(settings, nameof(settings.IsPaused), flag)
                    && Reads(settings, nameof(settings.IsCrossHairVisible), flag)
                    && Reads(settings, nameof(settings.ShowInLegend), flag)
                    && Reads(settings, nameof(settings.Color), settings.Color)
                    && Reads(settings, nameof(settings.LineWidth), settings.LineWidth)
                    && Reads(settings, nameof(settings.MarkerSize), settings.MarkerSize)
                    && Reads(settings, nameof(settings.SamplePeriod), settings.SamplePeriod)
                    && Reads(settings, nameof(settings.Baseline), settings.Baseline)
                    && Reads(settings, nameof(settings.MaxPoints), settings.MaxPoints)
                    && Reads(settings, nameof(settings.LineMode), line)
                    && Reads(settings, nameof(settings.BaselineMode), baseline)
                    && Reads(settings, nameof(settings.StreamerViewMode), view);
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the chart and series object settings are read through their bindings, and edits are written back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Create_BindsChartAndObjectSettings()
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        using var objects = new ChartObjects("Line", "Red");
        var chartRead = Reads(chart, nameof(chart.TitleContent), chart.TitleContent)
            && Reads(chart, nameof(chart.LegendPosition), chart.LegendPosition)
            && Reads(chart, nameof(chart.UseFixedNumberOfPoints), chart.UseFixedNumberOfPoints)
            && Reads(chart, nameof(chart.NumberPointsPlotted), chart.NumberPointsPlotted);
        var objectsRead = Reads(objects, nameof(objects.IsChecked), objects.IsChecked)
            && Reads(objects, nameof(objects.IsPaused), objects.IsPaused)
            && Reads(objects, nameof(objects.IsCrossHairVisible), objects.IsCrossHairVisible)
            && Reads(objects, nameof(objects.ItemName), objects.ItemName)
            && Reads(objects, nameof(objects.Color), objects.Color)
            && Reads(objects, nameof(objects.LineWidth), objects.LineWidth);

        var box = new CheckBox();
        _ = box.Bind(CheckBox.IsCheckedProperty, SettingsBinding.Create(objects, nameof(objects.IsPaused)));
        box.IsChecked = true;

        await Assert.That(chartRead).IsTrue();
        await Assert.That(objectsRead).IsTrue();
        await Assert.That(objects.IsPaused).IsTrue();
    }

    /// <summary>Verifies a series property name with one character changed is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_RefusesAMisspeltSeriesProperty()
    {
        var refused = Observe();

        static bool Observe()
        {
            using var series = new ReactivePlotSeriesSettings(new(SeriesName, 0), PlotType.Line, "red");
            string[] names =
            [
                nameof(series.SeriesLabel), nameof(series.IsVisible), nameof(series.IsPaused), nameof(series.IsCrossHairVisible),
                nameof(series.ShowInLegend), nameof(series.Color), nameof(series.LineWidth), nameof(series.StreamerViewMode),
                nameof(series.SamplePeriod), nameof(series.MarkerSize), nameof(series.LineMode), nameof(series.BaselineMode),
                nameof(series.Baseline), nameof(series.MaxPoints),
            ];
            foreach (var name in names)
            {
                for (var at = 0; at < name.Length; at++)
                {
                    var misspelt = $"{name[..at]}?{name[(at + 1)..]}";
                    try
                    {
                        _ = SettingsBinding.Create(series, misspelt);
                        return false;
                    }
                    catch (ArgumentException)
                    {
                        // Refused, as it should be.
                    }
                }
            }

            return true;
        }

        await Assert.That(refused).IsTrue();
    }

    /// <summary>Verifies an unknown source or property is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Create_RefusesWhatItCannotEdit()
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        using var objects = new ChartObjects();
        using var series = new ReactivePlotSeriesSettings(new(SeriesName, 0), PlotType.Line, "red");
        object[] sources = [chart, objects, series, new()];
        Gen.Select(Gen.Int[0, sources.Length - 1], Gen.String[0, 12], Drawn.Of).Sample(
            (source, property) =>
            {
                try
                {
                    _ = SettingsBinding.Create(sources[source], $"?{property}");
                    return false;
                }
                catch (ArgumentException)
                {
                    return true;
                }
            },
            threads: 1);
        await Assert.That(static () => SettingsBinding.Create(null!, "Color")).Throws<ArgumentNullException>();
        await Assert.That(static () => SettingsBinding.Create(new(), null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Reads a property through the binding made for it.</summary>
    /// <typeparam name="T">The property type.</typeparam>
    /// <param name="source">The settings.</param>
    /// <param name="property">The property name.</param>
    /// <param name="expected">The value it holds.</param>
    /// <returns>Whether the binding gives that value.</returns>
    private static bool Reads<T>(object source, string property, T expected)
    {
        var target = new ContentControl();
        using var subscription = target.Bind(ContentControl.ContentProperty, SettingsBinding.Create(source, property)) as IDisposable;
        return Equals(target.Content, expected);
    }
}
