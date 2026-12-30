// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
using Microsoft.Maui.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Verifies native settings controls preserve cross-platform plot semantics.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The largest cap and typed value tried.</summary>
    private const int LargestCap = 50;

    /// <summary>The runs of the caps property.</summary>
    private const int CapRuns = 25;

    /// <summary>The name typed for a line.</summary>
    private const string EditedName = "Edited";

    /// <summary>The caption of the batch window setting.</summary>
    private const string BatchWindowCaption = "Batch window (ms)";

    /// <summary>The caption of the line width setting.</summary>
    private const string LineWidthCaption = "Line width";

    /// <summary>A width with a fraction that a <see cref="float"/> holds exactly.</summary>
    private const float FractionWidth = 2.5F;

    /// <summary>Verifies the settings cog opens the editor and checkbox input controls series visibility.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_CogAndCheckbox_OperateNativeEditor()
    {
        using var chart = new LiveChart { ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("series", 0, [1D], [1D]), PlotType.Line)] };
        PlotTestApp.Drain();
        var layout = (Grid)chart.Content;
        var toolbar = (HorizontalStackLayout)((ScrollView)layout.Children[1]).Content;
        var button = (Button)toolbar.Children[0];
        ((IButtonController)button).SendClicked();
        var scroll = (ScrollView)((Grid)layout.Children[2]).Children[1];
        var toggle = FindCheckbox((VerticalStackLayout)scroll.Content, "Visible");
        var initial = toggle.IsChecked;
        toggle.IsChecked = false;
        var hidden = !chart.ViewModel.SeriesSettings[0].IsVisible;
        toggle.IsChecked = true;
        var restored = chart.ViewModel.SeriesSettings[0].IsVisible;
        var opened = scroll.IsVisible;
        ((IButtonController)button).SendClicked();
        var observed = new SettingsCogAndCheckboxOperateNativeEditorObservation(
            button.Text,
            button.AutomationId,
            SemanticProperties.GetDescription(button),
            initial,
            hidden,
            restored,
            opened,
            !scroll.IsVisible);
        await Assert.That(observed.Text).IsEqualTo("\u2699");
        await Assert.That(observed.AutomationId).IsEqualTo("PlotSettings");
        await Assert.That(observed.Description).IsEqualTo("Plot settings");
        await Assert.That(observed.Initial).IsTrue();
        await Assert.That(observed.Hidden).IsTrue();
        await Assert.That(observed.Restored).IsTrue();
        await Assert.That(observed.Opened).IsTrue();
        await Assert.That(observed.Closed).IsTrue();
    }

    /// <summary>Checks a value typed into a setting is used, and one that makes no sense is limited or left out.</summary>
    /// <param name="caption">The name of the setting.</param>
    /// <param name="typed">The typed text.</param>
    /// <param name="expected">The value of the setting afterwards.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [Arguments("Chart title", "Pump 1.5", "Pump 1.5")]
    [Arguments("Displayed points", "12", "12")]
    [Arguments("Displayed points", "-4", "1")]
    [Arguments("Name", "Flow", "Flow")]
    [Arguments("Color", "#00FF00", "#00FF00")]
    [Arguments("Color", "Red", "Red")]
    [Arguments("Color", "#00F", null)]
    [Arguments("Color", "#ZZZZZZ", null)]
    [Arguments("Color", "no color", null)]
    [Arguments("Line width", "3.5", "3.5")]
    [Arguments("Line width", "-1", "0")]
    [Arguments("Line width", "1e300", "3.4028234663852886E+38")]
    [Arguments("Line width", "NaN", null)]
    [Arguments("Line width", "wide", null)]
    [Arguments("Marker size", "7", "7")]
    [Arguments("Marker size", "1e300", "3.4028234663852886E+38")]
    [Arguments("Point limit (0 = unlimited)", "5", "5")]
    [Arguments("Point limit (0 = unlimited)", "0.5", "")]
    [Arguments("Point limit (0 = unlimited)", "-1", "")]
    [Arguments("Sample period", "0.25", "0.25")]
    [Arguments("Sample period", "0", "5E-324")]
    [Arguments("Baseline", "-2", "-2")]
    public async Task TypedValue_IsUsedWhenItMakesSense(string caption, string typed, string? expected)
    {
        using var chart = OpenSettings(PlotType.Area);
        var first = GetSetting(chart, caption);
        FindAfter<Entry>(chart, caption).Text = InTheCulture(typed);
        var (before, after) = new TypedValueIsUsedWhenItMakesSenseObservation(first, GetSetting(chart, caption));

        await Assert.That(after).IsEqualTo(expected ?? before);
    }

    /// <summary>Checks a number with a fraction is shown and read with the decimal separator of the culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TypedFraction_IsShownAndReadInTheCulture()
    {
        using var chart = OpenSettings(PlotType.Area);
        var text = FractionWidth.ToString(CultureInfo.CurrentCulture);
        FindAfter<Entry>(chart, LineWidthCaption).Text = text;
        var stored = chart.ViewModel.SeriesSettings[0].LineWidth;

        // Closing and opening the settings shows what the chart stored.
        chart.OpenPlotSettings();
        chart.OpenPlotSettings();
        var shown = FindAfter<Entry>(chart, LineWidthCaption).Text;

        await Assert.That(stored).IsEqualTo(FractionWidth);
        await Assert.That(shown).IsEqualTo(text);
    }

    /// <summary>Checks any caps set on a chart limit what is typed into its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TypedValue_IsHeldToTheCapsOfTheChart()
    {
        var allHeld = true;
        Gen.Select(Gen.Int[-1, LargestCap], Gen.Int[-1, LargestCap], Gen.Int[0, LargestCap], Drawn.Of).Sample(
            (count, window, typed) =>
            {
                using var chart = OpenSettings(PlotType.Area);
                chart.MaximumTypedCount = count;
                chart.MaximumTypedBatchWindowMilliseconds = window;
                var text = typed.ToString(CultureInfo.InvariantCulture);
                FindAfter<Entry>(chart, "Displayed points").Text = text;
                var points = chart.NumberPointsPlotted;
                FindAfter<Entry>(chart, "Point limit (0 = unlimited)").Text = text;
                var limit = chart.ViewModel.SeriesSettings[0].MaxPoints;
                FindAfter<Entry>(chart, BatchWindowCaption).Text = text;
                PlotTestApp.Drain();

                // Closing and opening the settings shows what the chart stored.
                chart.OpenPlotSettings();
                chart.OpenPlotSettings();
                var stored = FindAfter<Entry>(chart, BatchWindowCaption).Text;
                var expected = Math.Clamp(typed, 1, Math.Max(1, count));
                allHeld &= points == expected
                    && limit == (typed >= 1 ? expected : null)
                    && stored == Math.Clamp(typed, 0, Math.Max(0, window)).ToString(CultureInfo.InvariantCulture);
            },
            iter: CapRuns,
            threads: 1);

        await Assert.That(allHeld).IsTrue();
    }

    /// <summary>Checks a choice from a list and a tick are used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Choices_AreUsed()
    {
        using var chart = OpenSettings(PlotType.Area);
        var series = chart.ViewModel.SeriesSettings[0];
        FindPicker(chart, "Line mode").SelectedItem = PlotLineMode.MarkersOnly;
        FindPicker(chart, "Baseline mode").SelectedItem = PlotBaselineMode.None;
        FindPicker(chart, "Streamer view").SelectedItem = StreamerViewMode.WipeRight;
        FindPicker(chart, "Legend").SelectedItem = LegendPosition.Right;
        var settings = GetSettings(chart);
        FindCheckbox(settings, "Paused").IsChecked = true;
        FindCheckbox(settings, "Pointer values").IsChecked = true;
        FindCheckbox(settings, "Show in legend").IsChecked = false;
        FindCheckbox(settings, "Fixed point window").IsChecked = !chart.UseFixedNumberOfPoints;
        var observed = new ModesTicksAndIsFixed(
            new ModesTicksAndIsFixedObservation(series.LineMode, series.BaselineMode, series.StreamerViewMode, chart.LegendPosition),
            new ModesTicksAndIsFixedIsPausedIsCrossHairVisibleAndShowInLegend(series.IsPaused, series.IsCrossHairVisible, series.ShowInLegend),
            chart.UseFixedNumberOfPoints == FindCheckbox(settings, "Fixed point window").IsChecked);

        await Assert.That(observed.Modes).IsEqualTo(new(PlotLineMode.MarkersOnly, PlotBaselineMode.None, StreamerViewMode.WipeRight, LegendPosition.Right));
        await Assert.That(observed.Ticks).IsEqualTo(new(true, true, false));
        await Assert.That(observed.IsFixed).IsTrue();
    }

    /// <summary>Checks a list with nothing chosen leaves its setting as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Choices_WithNothingChosenKeepTheSetting()
    {
        using var chart = OpenSettings(PlotType.Area);
        var series = chart.ViewModel.SeriesSettings[0];
        var mode = series.LineMode;
        FindPicker(chart, "Line mode").SelectedIndex = -1;
        var (before, after) = new ModeAndLineMode(mode, series.LineMode);

        await Assert.That(after).IsEqualTo(before);
    }

    /// <summary>Checks new feed settings connect the feeds again, and the open panel then edits the new series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task FeedSettings_ConnectTheFeedsAgain()
    {
        using var chart = OpenSettings(PlotType.Line);
        var connection = chart.ReactivePlotConnection;
        FindAfter<Entry>(chart, BatchWindowCaption).Text = "-5";
        FindAfter<Entry>(chart, "Maximum batch").Text = "1.5";
        FindPicker(chart, "Overflow").SelectedItem = ReactivePlotOverflowStrategy.DropNewest;
        FindPicker(chart, "Errors").SelectedItem = ReactivePlotErrorMode.IgnoreInvalidUpdates;
        PlotTestApp.WaitUntil(() =>
        {
            FindAfter<Entry>(chart, "Name").Text = EditedName;
            return chart.ViewModel.SeriesSettings[0].SeriesLabel == EditedName;
        });
        var (isNew, name) = new FeedSettingsConnectTheFeedsAgainObservation(!ReferenceEquals(connection, chart.ReactivePlotConnection), chart.ViewModel.SeriesSettings[0].SeriesLabel);

        await Assert.That(isNew).IsTrue();
        await Assert.That(name).IsEqualTo(EditedName);
    }

    /// <summary>Checks a line that was added directly to the chart can be edited, and wrong colors are left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DirectLine_CanBeEdited()
    {
        using var chart = new LiveChart { SignalsWithPoints = [new PlotSeriesPoints("Direct", [0D, 1D], [1D, 1D], 0)] };
        chart.OpenPlotSettings();
        var item = chart.ViewModel.ChartObjectsCollection[0];
        var settings = GetSettings(chart);
        FindAfter<Entry>(chart, "Name").Text = EditedName;
        FindAfter<Entry>(chart, "Color").Text = "Blue";
        FindAfter<Entry>(chart, "Color").Text = "#12";
        FindAfter<Entry>(chart, LineWidthCaption).Text = "1e300";
        FindCheckbox(settings, "Visible").IsChecked = false;
        FindCheckbox(settings, "Paused").IsChecked = true;
        FindCheckbox(settings, "Pointer values").IsChecked = true;
        foreach (var child in settings.Children)
        {
            if (child is Button { Text: "Edit Direct" } button)
            {
                button.SendClicked();
            }
        }

        var observed = new DirectLineCanBeEditedObservation(
            new DirectLineCanBeEditedObservationItemNameColorAndLineWidth(item.ItemName, item.Color, item.LineWidth),
            new DirectLineCanBeEditedObservationIsCheckedIsPausedAndIsCrossHairVisible(item.IsChecked, item.IsPaused, item.IsCrossHairVisible),
            ReferenceEquals(chart.ViewModel.SelectedSetting, item),
            chart.RightPropertiesPanel.ItemNameTextBox.Text);

        await Assert.That(observed.Look).IsEqualTo(new(EditedName, "Blue", float.MaxValue));
        await Assert.That(observed.Ticks).IsEqualTo(new(false, true, true));
        await Assert.That(observed.IsSelected).IsTrue();
        await Assert.That(observed.PanelName).IsEqualTo(EditedName);
    }

    /// <summary>Checks named values from a simple feed are drawn, and new axis names keep the feed connected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SimpleFeed_IsDrawnOnTheNamedAxis()
    {
        using var values = new Signal<PlotNamedValue>();
        using var chart = new LiveChart { Observables = [values] };
        chart.YAxisName = new(["Flow"], ["#FF0000"]);
        chart.YAxisName = new([], []);
        chart.RightWidth = new(1);
        chart.LegendWidth = 1;
        PlotTestApp.Drain();
        values.OnNext(new("Pump", 1));
        PlotTestApp.WaitUntil(() => chart.ViewModel.SeriesSettings.Count > 0);
        var axes = chart.ViewModel.YAxisList;
        var observed = new SimpleFeedIsDrawnOnTheNamedAxisObservation(
            chart.ViewModel.SeriesSettings.Count,
            axes.Count,
            axes[0].Label.Text,
            new SimpleFeedIsDrawnOnTheNamedAxisObservationValueAndLegendWidth(chart.RightWidth.Value, chart.LegendWidth));

        await Assert.That(observed.FirstCount).IsEqualTo(1);
        await Assert.That(observed.SecondCount).IsEqualTo(1);
        await Assert.That(observed.Text).IsEqualTo("Flow");
        await Assert.That(observed.Value).IsEqualTo(new(1D, 1D));
    }

    /// <summary>Checks the item panel ignores edits without an item, and leaves out empty values when it saves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ItemPanel_LeavesOutMissingValues()
    {
        using var view = new RightPropertiesView();
        using var item = new ChartObjects { ItemName = "Kept", Color = "Red" };
        var model = view.ViewModel!;
        ((System.Windows.Input.ICommand)model.SaveConfiguration).Execute(null);
        model.SelectedSetting = item;
        model.ItemName = string.Empty;
        model.LineColor = null;
        model.ItemVisibility = null;
        ((System.Windows.Input.ICommand)model.SaveConfiguration).Execute(null);
        view.ViewModel = null;
        view.ItemNameTextBox.Text = "Ignored";
        view.ColorsComboBox.SelectedItem = "Blue";
        var hasRoot = view.BindingRoot is not null;
        model.Dispose();
        var observed = new ItemNameColorAndHasRoot(item.ItemName, item.Color, hasRoot);

        await Assert.That(observed).IsEqualTo(new("Kept", "Red", false));
    }

    /// <summary>Creates a chart with one series, and opens its settings.</summary>
    /// <param name="type">The kind of series.</param>
    /// <returns>The chart.</returns>
    private static LiveChart OpenSettings(PlotType type)
    {
        var chart = new LiveChart { ReactivePlotSources = [ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("series", 0, [1D], [1D]), type)] };
        PlotTestApp.Drain();
        chart.OpenPlotSettings();
        return chart;
    }

    /// <summary>Gets the panel that holds the settings.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The panel.</returns>
    private static VerticalStackLayout GetSettings(LiveChart chart) =>
        (VerticalStackLayout)((ScrollView)((Grid)((Grid)chart.Content).Children[^1]).Children[1]).Content;

    /// <summary>Finds the editor after a caption.</summary>
    /// <typeparam name="T">The type of editor.</typeparam>
    /// <param name="chart">The chart.</param>
    /// <param name="caption">The caption.</param>
    /// <returns>The editor.</returns>
    /// <exception cref="InvalidOperationException">No editor has the caption.</exception>
    private static T FindAfter<T>(LiveChart chart, string caption)
    {
        var children = GetSettings(chart).Children;
        for (var i = 1; i < children.Count; i++)
        {
            if (children[i] is T editor && children[i - 1] is Label label && label.Text == caption)
            {
                return editor;
            }
        }

        throw new InvalidOperationException($"Missing setting: {caption}");
    }

    /// <summary>Finds a list of choices.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="caption">The caption.</param>
    /// <returns>The list.</returns>
    /// <exception cref="InvalidOperationException">No list has the caption.</exception>
    private static Picker FindPicker(LiveChart chart, string caption)
    {
        foreach (var child in GetSettings(chart).Children)
        {
            if (child is Picker picker && picker.Title == caption)
            {
                return picker;
            }
        }

        throw new InvalidOperationException($"Missing choice: {caption}");
    }

    /// <summary>Writes a number the way a user of the current culture types it.</summary>
    /// <param name="typed">A number with a dot before its fraction, or other text, which stays as it is.</param>
    /// <returns>The typed text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string InTheCulture(string typed) =>
        double.TryParse(typed, NumberStyles.Float, CultureInfo.InvariantCulture, out _)
            ? typed.Replace(".", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, StringComparison.Ordinal)
            : typed;

    /// <summary>Gets the value of a setting as text.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="caption">The name of the setting.</param>
    /// <returns>The value.</returns>
    private static string GetSetting(LiveChart chart, string caption)
    {
        var series = chart.ViewModel.SeriesSettings[0];
        object? value = caption switch
        {
            "Chart title" => chart.ChartTitleTextBlock.Text,
            "Displayed points" => chart.ViewModel.NumberPointsPlotted,
            "Name" => series.SeriesLabel,
            "Color" => series.Color,
            LineWidthCaption => series.LineWidth,
            "Marker size" => series.MarkerSize,
            "Sample period" => series.SamplePeriod,
            "Baseline" => series.Baseline,
            _ => series.MaxPoints,
        };
        return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
    }

    /// <summary>Finds a labeled checkbox in the native editor.</summary>
    /// <param name="settings">The editor layout.</param>
    /// <param name="caption">The selection caption.</param>
    /// <returns>The native checkbox.</returns>
    /// <exception cref="InvalidOperationException">No checkbox matches the caption.</exception>
    private static CheckBox FindCheckbox(VerticalStackLayout settings, string caption)
    {
        foreach (var child in settings.Children)
        {
            if (child is HorizontalStackLayout row && row.Children[0] is Label label && label.Text == caption && row.Children[1] is CheckBox checkbox)
            {
                return checkbox;
            }
        }

        throw new InvalidOperationException($"Missing settings checkbox: {caption}");
    }
}
