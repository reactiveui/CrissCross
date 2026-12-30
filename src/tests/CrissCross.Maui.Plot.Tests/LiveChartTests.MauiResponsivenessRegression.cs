// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Guards MAUI settings editors against redundant and stale native work.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The test series name.</summary>
    private const string SeriesName = "regression";

    /// <summary>The edited item name.</summary>
    private const string EditedNameForMauiResponsivenessRegression = "edited regression";

    /// <summary>The series settings collection's empty count.</summary>
    private const int EmptySeriesCount = 0;

    /// <summary>The settings body's layout row.</summary>
    private const int BodyRowIndex = 2;

    /// <summary>The settings panel's layout column.</summary>
    private const int SettingsColumnIndex = 1;

    /// <summary>Verifies ordinary editor changes retain unchanged picker choice sources.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Appearance_EditNameAndWidth_KeepsChoiceSourcesStable()
    {
        using var view = new RightPropertiesView();
        var model = view.ViewModel!;
        var colors = view.ColorsComboBox.ItemsSource;
        var visibilities = view.VisibilityComboBox.ItemsSource;

        model.ItemName = EditedNameForMauiResponsivenessRegression;
        model.LineWidth = EditedWidth;

        var observed = new AppearanceEditNameAndWidthKeepsChoiceSourcesStableObservation(
            ReferenceEquals(colors, view.ColorsComboBox.ItemsSource),
            ReferenceEquals(visibilities, view.VisibilityComboBox.ItemsSource),
            view.ItemNameTextBox.Text,
            view.LineWidthNumberBox.Text);

        await Assert.That(observed.ColorsRetained).IsTrue();
        await Assert.That(observed.VisibilitiesRetained).IsTrue();
        await Assert.That(observed.Name).IsEqualTo(EditedNameForMauiResponsivenessRegression);
        await Assert.That(observed.Width).IsEqualTo(EditedWidth.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>Verifies a burst of settings notifications rebuilds the native panel once.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SettingsRebuild_NotificationBurst_CoalescesNativeRebuild()
    {
        using var chart = new LiveChart();
        chart.OpenPlotSettings();
        PlotTestApp.Drain();
        var settings = GetSettingsForMauiResponsivenessRegression(chart);
        var added = 0;
        settings.ChildAdded += (_, _) => added++;
        using ReactivePlotSeriesSettings first = new(new("first", 0), PlotType.Line, "Red");
        using ReactivePlotSeriesSettings second = new(new("second", 0), PlotType.Line, "Red");
        using ReactivePlotSeriesSettings third = new(new("third", 0), PlotType.Line, "Red");
        chart.ViewModel.SeriesSettings.Add(first);
        chart.ViewModel.SeriesSettings.Add(second);
        chart.ViewModel.SeriesSettings.Add(third);
        PlotTestApp.Drain();
        var observed = new AddedAndExpected(added, settings.Children.Count);

        await Assert.That(observed.Expected).IsGreaterThan(0);
        await Assert.That(observed.Added).IsEqualTo(observed.Expected);
    }

    /// <summary>Verifies an already queued settings rebuild is ignored after native unload.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SettingsRebuild_QueuedBeforeUnload_DoesNotRebuildStaleControls()
    {
        var chart = new LiveChart();
        MauiViewEvents.Load(chart);
        chart.OpenPlotSettings();
        PlotTestApp.Drain();
        using var series = new ReactivePlotSeriesSettings(new(SeriesName, EmptySeriesCount), PlotType.Line, "Red");
        chart.ViewModel.SeriesSettings.Add(series);
        var controlCountBeforeUnload = GetSettingsForMauiResponsivenessRegression(chart).Children.Count;

        MauiViewEvents.Unload(chart);
        PlotTestApp.Drain();

        var controlCountAfterUnload = GetSettingsForMauiResponsivenessRegression(chart).Children.Count;
        chart.Dispose();
        var observed = new ControlCountBeforeUnloadAndControlCountAfterUnload(controlCountBeforeUnload, controlCountAfterUnload);

        await Assert.That(observed.ControlCountAfterUnload).IsEqualTo(observed.ControlCountBeforeUnload);
    }

    /// <summary>Verifies an already queued settings rebuild is ignored after chart disposal.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SettingsRebuild_QueuedBeforeDispose_DoesNotRebuildStaleControls()
    {
        var chart = new LiveChart();
        chart.OpenPlotSettings();
        using var series = new ReactivePlotSeriesSettings(new(SeriesName, EmptySeriesCount), PlotType.Line, "Red");
        chart.ViewModel.SeriesSettings.Add(series);
        var controlCountBeforeDispose = GetSettingsForMauiResponsivenessRegression(chart).Children.Count;

        chart.Dispose();
        PlotTestApp.Drain();

        var observed = new ControlCountBeforeDisposeAndControlCountAfterDispose(controlCountBeforeDispose, GetSettingsForMauiResponsivenessRegression(chart).Children.Count);

        await Assert.That(observed.ControlCountAfterDispose).IsEqualTo(observed.ControlCountBeforeDispose);
    }

    /// <summary>Gets the native settings layout.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The settings layout.</returns>
    private static VerticalStackLayout GetSettingsForMauiResponsivenessRegression(LiveChart chart) =>
        (VerticalStackLayout)((ScrollView)((Grid)((Grid)chart.Content).Children[BodyRowIndex]).Children[SettingsColumnIndex]).Content;
}
