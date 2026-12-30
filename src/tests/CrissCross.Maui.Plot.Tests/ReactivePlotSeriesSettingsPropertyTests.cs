// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotSeriesSettings"/>.</summary>
public sealed class ReactivePlotSeriesSettingsPropertyTests
{
    /// <summary>A series name.</summary>
    private const string Name = "Speed";

    /// <summary>Gets a generator of numbers, with those that settings refuse.</summary>
    private static Gen<double> Number { get; } = Gen.OneOf(
        PlotGenerators.Value,
        Gen.OneOf(0D, double.Epsilon, float.MaxValue, double.MaxValue, double.NaN, double.PositiveInfinity, double.NegativeInfinity));

    /// <summary>Checks a new setting takes its name, label and line mode from the series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewSettings_DescribeTheSeries()
    {
        Gen.Select(PlotGenerators.Name, Gen.Int[0, 3], Gen.Enum<PlotType>(), PlotGenerators.Color, Drawn.Of).Sample(static (name, axis, type, color) =>
        {
            var key = new PlotSeriesKey(name, axis);
            using var settings = new ReactivePlotSeriesSettings(key, type, color);
            var mode = type == PlotType.Points ? PlotLineMode.MarkersOnly : PlotLineMode.LineOnly;
            return settings.Key == key && settings.SeriesName == name && settings.SeriesLabel == name && settings.PlotType == type
                && settings.Color == color && settings.LineMode == mode && settings.IsVisible && settings.ShowInLegend
                && !settings.IsPaused && !settings.IsCrossHairVisible && settings.MaxPoints is null
                && PlotGenerators.IsNear(settings.SamplePeriod, 1);
        });

        await Assert.That(static () => new ReactivePlotSeriesSettings(default, PlotType.Line, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks each number is kept when it is usable, and otherwise refused and left as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Numbers_AreKeptOrRefused()
    {
        Gen.Select(Number, Gen.Int.Nullable(), Drawn.Of).Sample(static (value, limit) =>
        {
            using var settings = new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, "Red");
            var isSize = value >= 0 && value <= float.MaxValue;
            return Takes(() => settings.LineWidth = value, () => settings.LineWidth, value, isSize)
                && Takes(() => settings.MarkerSize = value, () => settings.MarkerSize, value, isSize)
                && Takes(() => settings.Baseline = value, () => settings.Baseline, value, double.IsFinite(value))
                && Takes(() => settings.SamplePeriod = value, () => settings.SamplePeriod, value, double.IsFinite(value) && value > 0)
                && Takes(() => settings.MaxPoints = limit, () => settings.MaxPoints, limit, limit is null or > 0);
        });

        await Assert.That(static () => new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, "Red").LineWidth = -1)
            .Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks the other settings keep what they are set to, and text that is not a color is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choices_AreKept()
    {
        var choices = Gen.Select(Gen.Enum<PlotLineMode>(), Gen.Enum<PlotBaselineMode>(), Gen.Enum<StreamerViewMode>(), Gen.Bool, Drawn.Of);

        Gen.Select(choices, PlotGenerators.Color, PlotGenerators.Name, Drawn.Of).Sample(static (choice, color, label) =>
        {
            var (line, baseline, view, flag) = choice;
            using var settings = new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, "Red")
            {
                LineMode = line,
                BaselineMode = baseline,
                StreamerViewMode = view,
                IsVisible = flag,
                IsPaused = flag,
                IsCrossHairVisible = flag,
                ShowInLegend = flag,
                SeriesLabel = label,
                Color = color,
            };
            var areFlags = settings.IsVisible == flag && settings.IsPaused == flag && settings.IsCrossHairVisible == flag && settings.ShowInLegend == flag;
            var areModes = settings.LineMode == line && settings.BaselineMode == baseline && settings.StreamerViewMode == view;
            return areFlags && areModes && settings.SeriesLabel == label && settings.SeriesName == Name && settings.Color == color
                && Takes(() => settings.Color = "no color", () => settings.Color, "no color", false);
        });

        await Assert.That(static () => new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, "Red").SeriesLabel = null!)
            .Throws<ArgumentNullException>();
    }

    /// <summary>Sets a value and checks it is kept, or refused with the old value left.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="set">Sets the value.</param>
    /// <param name="get">Reads the value.</param>
    /// <param name="value">The value.</param>
    /// <param name="isAllowed">Whether it should be taken.</param>
    /// <returns>Whether the setting behaved.</returns>
    private static bool Takes<T>(Action set, Func<T> get, T value, bool isAllowed)
    {
        var before = get();
        try
        {
            set();
            return isAllowed && EqualityComparer<T>.Default.Equals(get(), value);
        }
        catch (ArgumentException)
        {
            return !isAllowed && EqualityComparer<T>.Default.Equals(get(), before);
        }
    }
}
