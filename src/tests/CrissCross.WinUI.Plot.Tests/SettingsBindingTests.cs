// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="SettingsBinding"/>.</summary>
public sealed class SettingsBindingTests
{
    /// <summary>The name of the sample series.</summary>
    private const string SeriesName = "Series";

    /// <summary>The color a sample series starts with.</summary>
    private const string Black = "#FF000000";

    /// <summary>A line width.</summary>
    private const double Width = 2.5;

    /// <summary>A whole number above zero.</summary>
    private const int Count = 12;

    /// <summary>Checks text of each kind is read into a value of that kind.</summary>
    /// <param name="kind">The kind of value.</param>
    /// <param name="text">The text.</param>
    /// <param name="expected">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments((int)SettingKind.Text, "any text", "any text")]
    [Arguments((int)SettingKind.Text, null, "")]
    [Arguments((int)SettingKind.Number, "-2.5", -Width)]
    [Arguments((int)SettingKind.Size, "2.5", Width)]
    [Arguments((int)SettingKind.Size, "0", 0D)]
    [Arguments((int)SettingKind.Count, "12", Count)]
    [Arguments((int)SettingKind.OptionalCount, "12", Count)]
    [Arguments((int)SettingKind.OptionalCount, "", null)]
    [Arguments((int)SettingKind.OptionalCount, "  ", null)]
    [Arguments((int)SettingKind.OptionalCount, null, null)]
    public async Task TryParse_ReadsValidText(int kind, string? text, object? expected)
    {
        var isValid = SettingsBinding.TryParse((SettingKind)kind, text, CultureInfo.InvariantCulture, out var value);

        await Assert.That(isValid).IsTrue();
        await Assert.That(value).IsEqualTo(expected);
    }

    /// <summary>Checks text that is not a value of its kind is refused, and gives no value.</summary>
    /// <param name="kind">The kind of value.</param>
    /// <param name="text">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments((int)SettingKind.Number, "many")]
    [Arguments((int)SettingKind.Number, "NaN")]
    [Arguments((int)SettingKind.Number, null)]
    [Arguments((int)SettingKind.Size, "-1")]
    [Arguments((int)SettingKind.Size, "1e300")]
    [Arguments((int)SettingKind.Size, "wide")]
    [Arguments((int)SettingKind.Count, "0")]
    [Arguments((int)SettingKind.Count, "-3")]
    [Arguments((int)SettingKind.Count, "2.5")]
    [Arguments((int)SettingKind.Count, "")]
    [Arguments((int)SettingKind.OptionalCount, "0")]
    [Arguments((int)SettingKind.OptionalCount, "some")]
    [Arguments((int)SettingKind.Flag, "true")]
    [Arguments((int)SettingKind.Choice, "Top")]
    public async Task TryParse_RefusesTextThatIsNotAValue(int kind, string? text)
    {
        var isValid = SettingsBinding.TryParse((SettingKind)kind, text, CultureInfo.InvariantCulture, out var value);

        await Assert.That(isValid).IsFalse();
        await Assert.That(value).IsNull();
    }

    /// <summary>Checks a number is read and written the way the culture writes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NumbersFollowTheCulture()
    {
        var german = CultureInfo.GetCultureInfo("de-DE");
        var isValid = SettingsBinding.TryParse(SettingKind.Number, "2,5", german, out var value);

        await Assert.That(isValid).IsTrue();
        await Assert.That(value).IsEqualTo(Width);
        await Assert.That(SettingsBinding.Format(Width, german)).IsEqualTo("2,5");
        await Assert.That(SettingsBinding.Format(Width, CultureInfo.InvariantCulture)).IsEqualTo("2.5");
        await Assert.That(SettingsBinding.Format(null, german)).IsEqualTo(string.Empty);
        await Assert.That(SettingsBinding.Format(SeriesName, german)).IsEqualTo(SeriesName);
    }

    /// <summary>Checks each kind of setting has a message that says what to type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidMessage_SaysWhatToType()
    {
        await Assert.That(SettingsBinding.InvalidMessage(SettingKind.Count)).Contains("positive whole number");
        await Assert.That(SettingsBinding.InvalidMessage(SettingKind.OptionalCount)).Contains("leave it empty");
        await Assert.That(SettingsBinding.InvalidMessage(SettingKind.Size)).Contains("not negative");
        await Assert.That(SettingsBinding.InvalidMessage(SettingKind.Number)).IsEqualTo("Enter a finite number.");
    }

    /// <summary>Checks every setting of a reactive series is read, written and watched through its accessors.</summary>
    /// <param name="property">The name of the property.</param>
    /// <param name="kind">The kind of value.</param>
    /// <param name="written">The value to write.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(nameof(ReactivePlotSeriesSettings.SeriesLabel), (int)SettingKind.Text, "Renamed")]
    [Arguments(nameof(ReactivePlotSeriesSettings.IsVisible), (int)SettingKind.Flag, false)]
    [Arguments(nameof(ReactivePlotSeriesSettings.IsPaused), (int)SettingKind.Flag, true)]
    [Arguments(nameof(ReactivePlotSeriesSettings.IsCrossHairVisible), (int)SettingKind.Flag, true)]
    [Arguments(nameof(ReactivePlotSeriesSettings.ShowInLegend), (int)SettingKind.Flag, false)]
    [Arguments(nameof(ReactivePlotSeriesSettings.Color), (int)SettingKind.Text, "#FF112233")]
    [Arguments(nameof(ReactivePlotSeriesSettings.LineWidth), (int)SettingKind.Size, Width)]
    [Arguments(nameof(ReactivePlotSeriesSettings.StreamerViewMode), (int)SettingKind.Choice, StreamerViewMode.WipeLeft)]
    [Arguments(nameof(ReactivePlotSeriesSettings.SamplePeriod), (int)SettingKind.Number, Width)]
    [Arguments(nameof(ReactivePlotSeriesSettings.MarkerSize), (int)SettingKind.Size, Width)]
    [Arguments(nameof(ReactivePlotSeriesSettings.LineMode), (int)SettingKind.Choice, PlotLineMode.MarkersOnly)]
    [Arguments(nameof(ReactivePlotSeriesSettings.BaselineMode), (int)SettingKind.Choice, PlotBaselineMode.Custom)]
    [Arguments(nameof(ReactivePlotSeriesSettings.Baseline), (int)SettingKind.Number, Width)]
    [Arguments(nameof(ReactivePlotSeriesSettings.MaxPoints), (int)SettingKind.OptionalCount, Count)]
    public async Task Create_ReachesEverySettingOfASeries(string property, int kind, object written)
    {
        ReactivePlotSeriesSettings settings = new(new(SeriesName, 0), PlotType.Streamer, Black);
        var binding = SettingsBinding.Create(settings, property);
        var changes = 0;
        var watch = binding.Watch(() => changes++);

        binding.Write(written);
        var read = binding.Read();
        watch.Dispose();
        var seen = changes;
        settings.LineWidth++;
        settings.IsPaused = !settings.IsPaused;

        await Assert.That(binding.Kind).IsEqualTo((SettingKind)kind);
        await Assert.That(read).IsEqualTo(written);
        await Assert.That(seen).IsEqualTo(1);
        await Assert.That(changes).IsEqualTo(seen);
    }

    /// <summary>Checks every setting of a chart item is read, written and watched through its accessors.</summary>
    /// <param name="property">The name of the property.</param>
    /// <param name="kind">The kind of value.</param>
    /// <param name="written">The value to write.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(nameof(ChartObjects.IsChecked), (int)SettingKind.Flag, false)]
    [Arguments(nameof(ChartObjects.IsPaused), (int)SettingKind.Flag, true)]
    [Arguments(nameof(ChartObjects.IsCrossHairVisible), (int)SettingKind.Flag, true)]
    [Arguments(nameof(ChartObjects.ItemName), (int)SettingKind.Text, "Renamed")]
    [Arguments(nameof(ChartObjects.Color), (int)SettingKind.Text, "#FF112233")]
    [Arguments(nameof(ChartObjects.LineWidth), (int)SettingKind.Size, Width)]
    public async Task Create_ReachesEverySettingOfAChartItem(string property, int kind, object written)
    {
        using ChartObjects item = new(SeriesName, "Red");
        var binding = SettingsBinding.Create(item, property);
        var changes = 0;
        using var watch = binding.Watch(() => changes++);

        binding.Write(written);

        await Assert.That(binding.Kind).IsEqualTo((SettingKind)kind);
        await Assert.That(binding.Read()).IsEqualTo(written);
        await Assert.That(changes).IsGreaterThanOrEqualTo(1);
    }

    /// <summary>Checks a watched setting is told of its own changes only, not of the changes of other settings of the same object.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Watch_HearsOnlyItsOwnSetting()
    {
        ReactivePlotSeriesSettings settings = new(new(SeriesName, 0), PlotType.Signal, Black);
        var binding = SettingsBinding.Create(settings, nameof(ReactivePlotSeriesSettings.SeriesLabel));
        var changes = 0;
        using var watch = binding.Watch(() => changes++);

        settings.LineWidth++;
        var afterAnotherSetting = changes;
        settings.SeriesLabel = "Renamed";

        await Assert.That(afterAnotherSetting).IsEqualTo(0);
        await Assert.That(changes).IsEqualTo(1);
    }

    /// <summary>Checks every setting of the chart itself is read, written and watched through its accessors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
    public async Task Create_ReachesEverySettingOfTheChart()
    {
        LiveChart chart = new();
        var title = SettingsBinding.Create(chart, nameof(LiveChart.TitleContent));
        var position = SettingsBinding.Create(chart, nameof(LiveChart.LegendPosition));
        var limited = SettingsBinding.Create(chart, nameof(LiveChart.UseFixedNumberOfPoints));
        var points = SettingsBinding.Create(chart, nameof(LiveChart.NumberPointsPlotted));
        var titleChanges = 0;
        var watch = title.Watch(() => titleChanges++);

        title.Write("Renamed");
        position.Write(LegendPosition.Right);
        limited.Write(true);
        points.Write(Count);
        watch.Dispose();
        chart.TitleContent = "Unwatched";

        await Assert.That(title.Kind).IsEqualTo(SettingKind.Text);
        await Assert.That(position.Kind).IsEqualTo(SettingKind.Choice);
        await Assert.That(limited.Kind).IsEqualTo(SettingKind.Flag);
        await Assert.That(points.Kind).IsEqualTo(SettingKind.Count);
        await Assert.That(title.Read()).IsEqualTo("Unwatched");
        await Assert.That(position.Read()).IsEqualTo(LegendPosition.Right);
        await Assert.That(chart.UseFixedNumberOfPoints).IsTrue();
        await Assert.That(limited.Read() is true).IsTrue();
        await Assert.That(points.Read()).IsEqualTo(Count);
        await Assert.That(titleChanges).IsEqualTo(1);
        await Assert.That(() => SettingsBinding.Create(chart, nameof(LiveChart.Frequency))).Throws<ArgumentException>();
    }

    /// <summary>Checks a source or a property that has no editor is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_RefusesWhatHasNoEditor()
    {
        ReactivePlotSeriesSettings settings = new(new(SeriesName, 0), PlotType.Signal, Black);
        using ChartObjects item = new(SeriesName);
        object neither = new();

        await Assert.That(() => SettingsBinding.Create(neither, nameof(ChartObjects.Color))).Throws<ArgumentException>();
        await Assert.That(() => SettingsBinding.Create(settings, nameof(ReactivePlotSeriesSettings.Key))).Throws<ArgumentException>();
        await Assert.That(() => SettingsBinding.Create(item, nameof(ChartObjects.ColorText))).Throws<ArgumentException>();
        await Assert.That(static () => SettingsBinding.Create(null!, nameof(ChartObjects.Color))).Throws<ArgumentNullException>();
        await Assert.That(() => SettingsBinding.Create(item, null!)).Throws<ArgumentNullException>();
    }
}
