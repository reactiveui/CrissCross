// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Globalization;
using Microsoft.UI.Xaml;
#if REACTIVELIST_REACTIVE
using Series = CrissCross.Reactive.WinUI.Plot.ReactivePlotSeriesSettings;
#else
using Series = CrissCross.WinUI.Plot.ReactivePlotSeriesSettings;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>
/// One setting of a chart, a series or a chart item, reached through typed accessors. A WinUI binding to a plain
/// object finds its property by name at run time, which trimming and Native AOT cannot follow, so the settings
/// editors read, write and watch their setting through this instead.
/// </summary>
/// <param name="Kind">The kind of value the setting holds.</param>
/// <param name="Read">Reads the value.</param>
/// <param name="Write">Writes a value of the type of the setting.</param>
/// <param name="Watch">Calls an action each time the value changes, until the result is disposed.</param>
internal sealed record SettingsBinding(SettingKind Kind, Func<object?> Read, Action<object?> Write, Func<Action, IDisposable> Watch)
{
    /// <summary>The settings of the chart itself, by property name.</summary>
    private static readonly Dictionary<string, Func<LiveChart, SettingsBinding>> ChartSettings = new(StringComparer.Ordinal)
    {
        [nameof(LiveChart.TitleContent)] = static source =>
            OfChart(source, SettingKind.Text, LiveChart.TitleProperty, static item => item.TitleContent, static (item, value) => item.TitleContent = (string)value!),
        [nameof(LiveChart.LegendPosition)] = static source =>
            OfChart(source, SettingKind.Choice, LiveChart.LegendPositionProperty, static item => item.LegendPosition, static (item, value) => item.LegendPosition = (LegendPosition)value!),
        [nameof(LiveChart.UseFixedNumberOfPoints)] = static source =>
            OfChart(
                source,
                SettingKind.Flag,
                LiveChart.UseFixedNumberOfPointsProperty,
                static item => item.UseFixedNumberOfPoints,
                static (item, value) => item.UseFixedNumberOfPoints = (bool)value!),
        [nameof(LiveChart.NumberPointsPlotted)] = static source =>
            OfChart(
                source,
                SettingKind.Count,
                LiveChart.NumberPointsPlottedProperty,
                static item => item.NumberPointsPlotted,
                static (item, value) => item.NumberPointsPlotted = (int)value!),
    };

    /// <summary>The settings of a reactive series, by property name.</summary>
    private static readonly Dictionary<string, Func<Series, SettingsBinding>> SeriesSettings = new(StringComparer.Ordinal)
    {
        [nameof(Series.SeriesLabel)] = static source =>
            OfObject(source, nameof(Series.SeriesLabel), SettingKind.Text, static item => item.SeriesLabel, static (item, value) => item.SeriesLabel = (string)value!),
        [nameof(Series.IsVisible)] = static source =>
            OfObject(source, nameof(Series.IsVisible), SettingKind.Flag, static item => item.IsVisible, static (item, value) => item.IsVisible = (bool)value!),
        [nameof(Series.IsPaused)] = static source =>
            OfObject(source, nameof(Series.IsPaused), SettingKind.Flag, static item => item.IsPaused, static (item, value) => item.IsPaused = (bool)value!),
        [nameof(Series.IsCrossHairVisible)] = static source =>
            OfObject(
                source,
                nameof(Series.IsCrossHairVisible),
                SettingKind.Flag,
                static item => item.IsCrossHairVisible,
                static (item, value) => item.IsCrossHairVisible = (bool)value!),
        [nameof(Series.ShowInLegend)] = static source =>
            OfObject(source, nameof(Series.ShowInLegend), SettingKind.Flag, static item => item.ShowInLegend, static (item, value) => item.ShowInLegend = (bool)value!),
        [nameof(Series.Color)] = static source =>
            OfObject(source, nameof(Series.Color), SettingKind.Text, static item => item.Color, static (item, value) => item.Color = (string)value!),
        [nameof(Series.LineWidth)] = static source =>
            OfObject(source, nameof(Series.LineWidth), SettingKind.Size, static item => item.LineWidth, static (item, value) => item.LineWidth = (double)value!),
        [nameof(Series.StreamerViewMode)] = static source =>
            OfObject(
                source,
                nameof(Series.StreamerViewMode),
                SettingKind.Choice,
                static item => item.StreamerViewMode,
                static (item, value) => item.StreamerViewMode = (StreamerViewMode)value!),
        [nameof(Series.SamplePeriod)] = static source =>
            OfObject(source, nameof(Series.SamplePeriod), SettingKind.Number, static item => item.SamplePeriod, static (item, value) => item.SamplePeriod = (double)value!),
        [nameof(Series.MarkerSize)] = static source =>
            OfObject(source, nameof(Series.MarkerSize), SettingKind.Size, static item => item.MarkerSize, static (item, value) => item.MarkerSize = (double)value!),
        [nameof(Series.LineMode)] = static source =>
            OfObject(source, nameof(Series.LineMode), SettingKind.Choice, static item => item.LineMode, static (item, value) => item.LineMode = (PlotLineMode)value!),
        [nameof(Series.BaselineMode)] = static source =>
            OfObject(
                source,
                nameof(Series.BaselineMode),
                SettingKind.Choice,
                static item => item.BaselineMode,
                static (item, value) => item.BaselineMode = (PlotBaselineMode)value!),
        [nameof(Series.Baseline)] = static source =>
            OfObject(source, nameof(Series.Baseline), SettingKind.Number, static item => item.Baseline, static (item, value) => item.Baseline = (double)value!),
        [nameof(Series.MaxPoints)] = static source =>
            OfObject(source, nameof(Series.MaxPoints), SettingKind.OptionalCount, static item => item.MaxPoints, static (item, value) => item.MaxPoints = (int?)value),
    };

    /// <summary>The settings of a chart item, by property name.</summary>
    private static readonly Dictionary<string, Func<ChartObjects, SettingsBinding>> ItemSettings = new(StringComparer.Ordinal)
    {
        [nameof(ChartObjects.IsChecked)] = static source =>
            OfObject(source, nameof(ChartObjects.IsChecked), SettingKind.Flag, static item => item.IsChecked, static (item, value) => item.IsChecked = (bool)value!),
        [nameof(ChartObjects.IsPaused)] = static source =>
            OfObject(source, nameof(ChartObjects.IsPaused), SettingKind.Flag, static item => item.IsPaused, static (item, value) => item.IsPaused = (bool)value!),
        [nameof(ChartObjects.IsCrossHairVisible)] = static source =>
            OfObject(
                source,
                nameof(ChartObjects.IsCrossHairVisible),
                SettingKind.Flag,
                static item => item.IsCrossHairVisible,
                static (item, value) => item.IsCrossHairVisible = (bool)value!),
        [nameof(ChartObjects.ItemName)] = static source =>
            OfObject(source, nameof(ChartObjects.ItemName), SettingKind.Text, static item => item.ItemName, static (item, value) => item.ItemName = (string?)value),
        [nameof(ChartObjects.Color)] = static source =>
            OfObject(source, nameof(ChartObjects.Color), SettingKind.Text, static item => item.Color, static (item, value) => item.Color = (string?)value),
        [nameof(ChartObjects.LineWidth)] = static source =>
            OfObject(source, nameof(ChartObjects.LineWidth), SettingKind.Size, static item => item.LineWidth, static (item, value) => item.LineWidth = (double)value!),
    };

    /// <summary>Gets the accessors of a setting.</summary>
    /// <param name="source">The chart, series settings or chart item that holds the setting.</param>
    /// <param name="property">The name of the property.</param>
    /// <returns>The accessors.</returns>
    /// <exception cref="ArgumentException">The source or the property has no editor.</exception>
    internal static SettingsBinding Create(object source, string property)
    {
        ArgumentExceptionHelper.ThrowIfNull(source);
        ArgumentExceptionHelper.ThrowIfNull(property);
        var binding = source switch
        {
            LiveChart chart => ChartSettings.GetValueOrDefault(property)?.Invoke(chart),
            Series series => SeriesSettings.GetValueOrDefault(property)?.Invoke(series),
            ChartObjects item => ItemSettings.GetValueOrDefault(property)?.Invoke(item),
            _ => throw new ArgumentException("Unsupported settings source.", nameof(source)),
        };
        return binding ?? throw new ArgumentException("Unsupported settings property.", nameof(property));
    }

    /// <summary>Reads the text of a setting into a value of its kind.</summary>
    /// <param name="kind">The kind of value.</param>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="value">The value, when the text is valid.</param>
    /// <returns>Whether the text is a valid value of that kind.</returns>
    internal static bool TryParse(SettingKind kind, string? text, CultureInfo culture, out object? value) =>
        kind switch
        {
            SettingKind.Text => TryParseText(text, out value),
            SettingKind.Count => TryParseCount(text, culture, out value),
            SettingKind.OptionalCount => TryParseOptionalCount(text, culture, out value),
            SettingKind.Number => TryParseNumber(text, culture, false, out value),
            SettingKind.Size => TryParseNumber(text, culture, true, out value),
            _ => TryParseNothing(out value),
        };

    /// <summary>Writes a value as the text an editor shows.</summary>
    /// <param name="value">The value.</param>
    /// <param name="culture">The number format.</param>
    /// <returns>The text, which is empty for no value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string Format(object? value, CultureInfo culture) => string.Create(culture, $"{value}");

    /// <summary>Gets what to tell the user when the text of a setting is not valid.</summary>
    /// <param name="kind">The kind of value.</param>
    /// <returns>The message.</returns>
    internal static string InvalidMessage(SettingKind kind) =>
        kind switch
        {
            SettingKind.Count => "Enter a positive whole number.",
            SettingKind.OptionalCount => "Enter a positive whole number, or leave it empty.",
            SettingKind.Size => "Enter a finite number that is not negative.",
            _ => "Enter a finite number.",
        };

    /// <summary>Takes any text as it is.</summary>
    /// <param name="text">The text.</param>
    /// <param name="value">The text, or an empty string for none.</param>
    /// <returns>Always <see langword="true"/>.</returns>
    private static bool TryParseText(string? text, out object? value)
    {
        value = text ?? string.Empty;
        return true;
    }

    /// <summary>Refuses text for a kind of setting that is not edited as text.</summary>
    /// <param name="value">No value.</param>
    /// <returns>Always <see langword="false"/>.</returns>
    private static bool TryParseNothing(out object? value)
    {
        value = null;
        return false;
    }

    /// <summary>Reads a whole number above zero.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="value">The number, when the text is valid.</param>
    /// <returns>Whether the text is a whole number above zero.</returns>
    private static bool TryParseCount(string? text, CultureInfo culture, out object? value)
    {
        var isCount = int.TryParse(text, NumberStyles.Integer, culture, out var count) && count > 0;
        value = isCount ? count : null;
        return isCount;
    }

    /// <summary>Reads a whole number above zero, or nothing from empty text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="value">The number, or <see langword="null"/> for empty text.</param>
    /// <returns>Whether the text is empty or a whole number above zero.</returns>
    private static bool TryParseOptionalCount(string? text, CultureInfo culture, out object? value)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            return TryParseCount(text, culture, out value);
        }

        value = null;
        return true;
    }

    /// <summary>Reads a finite number, which for a size must also not be negative and must fit a <see cref="float"/>.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="isSize">Whether the number is a size.</param>
    /// <param name="value">The number, when the text is valid.</param>
    /// <returns>Whether the text is a valid number.</returns>
    private static bool TryParseNumber(string? text, CultureInfo culture, bool isSize, out object? value)
    {
        var isNumber = ChartInputValidation.TryParseFinite(text, culture, out var number) && (!isSize || ChartInputValidation.IsSize(number));
        value = isNumber ? number : null;
        return isNumber;
    }

    /// <summary>Makes the accessors of a property of an object that announces its changes by name.</summary>
    /// <typeparam name="TSource">The type of the object.</typeparam>
    /// <param name="source">The object.</param>
    /// <param name="property">The name of the property.</param>
    /// <param name="kind">The kind of value.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <returns>The accessors.</returns>
    private static SettingsBinding OfObject<TSource>(TSource source, string property, SettingKind kind, Func<TSource, object?> getter, Action<TSource, object?> setter)
        where TSource : class, INotifyPropertyChanged =>
        new(
            kind,
            () => getter(source),
            value => setter(source, value),
            changed =>
            {
                PropertyChangedEventHandler handler = (_, e) =>
                {
                    if (e.PropertyName != property)
                    {
                        return;
                    }

                    changed();
                };
                source.PropertyChanged += handler;
                return Disposable.Create(new HandlerOf<INotifyPropertyChanged, PropertyChangedEventHandler>(source, handler), static added => added.Source.PropertyChanged -= added.Handler);
            });

    /// <summary>Makes the accessors of a dependency property of the chart.</summary>
    /// <param name="source">The chart.</param>
    /// <param name="kind">The kind of value.</param>
    /// <param name="property">The dependency property.</param>
    /// <param name="getter">Reads the property.</param>
    /// <param name="setter">Writes the property.</param>
    /// <returns>The accessors.</returns>
    private static SettingsBinding OfChart(LiveChart source, SettingKind kind, DependencyProperty property, Func<LiveChart, object?> getter, Action<LiveChart, object?> setter) =>
        new(
            kind,
            () => getter(source),
            value => setter(source, value),
            changed =>
            {
                var token = source.RegisterPropertyChangedCallback(property, (_, _) => changed());
                return Disposable.Create(new ChartCallback(source, property, token), static added => added.Chart.UnregisterPropertyChangedCallback(added.Property, added.Token));
            });

    /// <summary>A change callback added to a dependency property of a chart.</summary>
    /// <param name="Chart">The chart.</param>
    /// <param name="Property">The dependency property.</param>
    /// <param name="Token">The token the chart gave for the callback.</param>
    private readonly record struct ChartCallback(LiveChart Chart, DependencyProperty Property, long Token);
}
