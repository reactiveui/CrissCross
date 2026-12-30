// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Composes technical-study sources over static, historic, or live reactive plot updates.</summary>
public static class ReactivePlotStudies
{
    /// <summary>Provides the conventional RSI period.</summary>
    private const int DefaultRelativeStrengthIndexPeriod = 14;

    /// <summary>Provides the conventional fast MACD period.</summary>
    private const int DefaultMacdFastPeriod = 12;

    /// <summary>Provides the conventional slow MACD period.</summary>
    private const int DefaultMacdSlowPeriod = 26;

    /// <summary>Provides the conventional MACD signal period.</summary>
    private const int DefaultMacdSignalPeriod = 9;

    /// <summary>Provides the conventional Bollinger Band period.</summary>
    private const int DefaultBollingerBandPeriod = 20;

    /// <summary>Provides the conventional Bollinger Band deviation multiplier.</summary>
    private const double DefaultBollingerBandDeviations = 2;

    /// <summary>Creates a reactive simple-moving-average overlay.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The rolling period.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource SimpleMovingAverage(IReactivePlotSource source, int period) =>
        SimpleMovingAverage(source, period, null, null);

    /// <summary>Creates a reactive simple-moving-average overlay.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The rolling period.</param>
    /// <param name="axis">An optional output Y-axis index.</param>
    /// <param name="style">Optional overlay styling.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource SimpleMovingAverage(
        IReactivePlotSource source,
        int period,
        int? axis,
        ReactivePlotSeriesStyle? style) =>
        CreateStudy(
            source,
            $"SMA({period})",
            data => TechnicalIndicators.SimpleMovingAverage(data, period),
            axis,
            PlotType.Line,
            style);

    /// <summary>Creates a reactive exponential-moving-average overlay.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The smoothing period.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource ExponentialMovingAverage(IReactivePlotSource source, int period) =>
        ExponentialMovingAverage(source, period, null, null);

    /// <summary>Creates a reactive exponential-moving-average overlay.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The smoothing period.</param>
    /// <param name="axis">An optional output Y-axis index.</param>
    /// <param name="style">Optional overlay styling.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource ExponentialMovingAverage(
        IReactivePlotSource source,
        int period,
        int? axis,
        ReactivePlotSeriesStyle? style) =>
        CreateStudy(
            source,
            $"EMA({period})",
            data => TechnicalIndicators.ExponentialMovingAverage(data, period),
            axis,
            PlotType.Line,
            style);

    /// <summary>Creates a reactive RSI study using its conventional period.</summary>
    /// <param name="source">The source to study.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource RelativeStrengthIndex(IReactivePlotSource source) =>
        RelativeStrengthIndex(source, DefaultRelativeStrengthIndexPeriod, null, null);

    /// <summary>Creates a reactive RSI study with a selected period.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The RSI period.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource RelativeStrengthIndex(IReactivePlotSource source, int period) =>
        RelativeStrengthIndex(source, period, null, null);

    /// <summary>Creates a reactive Relative Strength Index study.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The RSI period.</param>
    /// <param name="axis">An optional output Y-axis index.</param>
    /// <param name="style">Optional study styling.</param>
    /// <returns>The derived plot source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource RelativeStrengthIndex(
        IReactivePlotSource source,
        int period,
        int? axis,
        ReactivePlotSeriesStyle? style) =>
        CreateStudy(
            source,
            $"RSI({period})",
            data => TechnicalIndicators.RelativeStrengthIndex(data, period),
            axis,
            PlotType.Line,
            style);

    /// <summary>Creates reactive MACD studies using conventional periods.</summary>
    /// <param name="source">The source to study.</param>
    /// <returns>The MACD line, signal line, and histogram sources.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<IReactivePlotSource> MovingAverageConvergenceDivergence(IReactivePlotSource source) =>
        MovingAverageConvergenceDivergence(
            source,
            DefaultMacdFastPeriod,
            DefaultMacdSlowPeriod,
            DefaultMacdSignalPeriod,
            null);

    /// <summary>Creates reactive MACD studies on a selected output axis.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="axis">The output Y-axis index.</param>
    /// <returns>The MACD line, signal line, and histogram sources.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<IReactivePlotSource> MovingAverageConvergenceDivergence(
        IReactivePlotSource source,
        int? axis) =>
        MovingAverageConvergenceDivergence(
            source,
            DefaultMacdFastPeriod,
            DefaultMacdSlowPeriod,
            DefaultMacdSignalPeriod,
            axis);

    /// <summary>Creates reactive MACD, signal, and histogram studies.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="fastPeriod">The fast EMA period.</param>
    /// <param name="slowPeriod">The slow EMA period.</param>
    /// <param name="signalPeriod">The signal EMA period.</param>
    /// <param name="axis">An optional output Y-axis index.</param>
    /// <returns>The MACD line, signal line, and histogram sources.</returns>
    public static IReadOnlyList<IReactivePlotSource> MovingAverageConvergenceDivergence(
        IReactivePlotSource source,
        int fastPeriod,
        int slowPeriod,
        int signalPeriod,
        int? axis)
    {
        var shared = Share(source);
        return (IReactivePlotSource[])
        [
            CreateStudy(
                source,
                shared,
                new(
                    "MACD",
                    data =>
                        TechnicalIndicators
                            .MovingAverageConvergenceDivergence(data, fastPeriod, slowPeriod, signalPeriod)
                            .Macd,
                    axis,
                    PlotType.Line,
                    new() { Color = "#7E57C2" })),
            CreateStudy(
                source,
                shared,
                new(
                    "MACD Signal",
                    data =>
                        TechnicalIndicators
                            .MovingAverageConvergenceDivergence(data, fastPeriod, slowPeriod, signalPeriod)
                            .Signal,
                    axis,
                    PlotType.Line,
                    new() { Color = "#FFA726" })),
            CreateStudy(
                source,
                shared,
                new(
                    "MACD Histogram",
                    data =>
                        TechnicalIndicators
                            .MovingAverageConvergenceDivergence(data, fastPeriod, slowPeriod, signalPeriod)
                            .Histogram,
                    axis,
                    PlotType.Bar,
                    new() { Color = "#66BB6A" })),];
    }

    /// <summary>Creates reactive Bollinger Bands using conventional settings.</summary>
    /// <param name="source">The source to study.</param>
    /// <returns>The three band sources.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<IReactivePlotSource> BollingerBands(IReactivePlotSource source) =>
        BollingerBands(source, DefaultBollingerBandPeriod, DefaultBollingerBandDeviations, null);

    /// <summary>Creates reactive Bollinger Bands on a selected output axis.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="axis">The output Y-axis index.</param>
    /// <returns>The three band sources.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<IReactivePlotSource> BollingerBands(IReactivePlotSource source, int? axis) =>
        BollingerBands(source, DefaultBollingerBandPeriod, DefaultBollingerBandDeviations, axis);

    /// <summary>Creates reactive middle, upper, and lower Bollinger Band studies.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="period">The rolling period.</param>
    /// <param name="standardDeviations">The standard-deviation multiplier.</param>
    /// <param name="axis">An optional output Y-axis index.</param>
    /// <returns>The three band sources.</returns>
    public static IReadOnlyList<IReactivePlotSource> BollingerBands(
        IReactivePlotSource source,
        int period,
        double standardDeviations,
        int? axis)
    {
        var shared = Share(source);
        return (IReactivePlotSource[])
        [
            CreateStudy(
                source,
                shared,
                new(
                    "Bollinger Middle",
                    data => TechnicalIndicators.BollingerBands(data, period, standardDeviations).Middle,
                    axis,
                    PlotType.Line,
                    new() { Color = "#42A5F5" })),
            CreateStudy(
                source,
                shared,
                new(
                    "Bollinger Upper",
                    data => TechnicalIndicators.BollingerBands(data, period, standardDeviations).Upper,
                    axis,
                    PlotType.Line,
                    new() { Color = "#90CAF9" })),
            CreateStudy(
                source,
                shared,
                new(
                    "Bollinger Lower",
                    data => TechnicalIndicators.BollingerBands(data, period, standardDeviations).Lower,
                    axis,
                    PlotType.Line,
                    new() { Color = "#90CAF9" })),];
    }

    /// <summary>Creates the five reactive Ichimoku study sources.</summary>
    /// <param name="source">The source to study.</param>
    /// <returns>The conversion, base, leading-span, and lagging sources.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<IReactivePlotSource> Ichimoku(IReactivePlotSource source) => Ichimoku(source, null);

    /// <summary>Creates the five reactive Ichimoku study sources.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="axis">An optional output Y-axis index.</param>
    /// <returns>The conversion, base, leading-span, and lagging sources.</returns>
    public static IReadOnlyList<IReactivePlotSource> Ichimoku(IReactivePlotSource source, int? axis)
    {
        var shared = Share(source);
        return (IReactivePlotSource[])
        [
            CreateStudy(
                source,
                shared,
                new(
                    "Ichimoku Conversion",
                    static data => TechnicalIndicators.Ichimoku(data).Conversion,
                    axis,
                    PlotType.Line,
                    new() { Color = "#EF5350" })),
            CreateStudy(
                source,
                shared,
                new(
                    "Ichimoku Base",
                    static data => TechnicalIndicators.Ichimoku(data).Base,
                    axis,
                    PlotType.Line,
                    new() { Color = "#42A5F5" })),
            CreateStudy(
                source,
                shared,
                new(
                    "Ichimoku Span A",
                    static data => TechnicalIndicators.Ichimoku(data).LeadingSpanA,
                    axis,
                    PlotType.Line,
                    new() { Color = "#66BB6A" })),
            CreateStudy(
                source,
                shared,
                new(
                    "Ichimoku Span B",
                    static data => TechnicalIndicators.Ichimoku(data).LeadingSpanB,
                    axis,
                    PlotType.Line,
                    new() { Color = "#EF5350" })),
            CreateStudy(
                source,
                shared,
                new(
                    "Ichimoku Lagging",
                    static data => TechnicalIndicators.Ichimoku(data).Lagging,
                    axis,
                    PlotType.Line,
                    new() { Color = "#AB47BC" })),];
    }

    /// <summary>Creates one stateful derived source.</summary>
    /// <param name="source">The source to study.</param>
    /// <param name="suffix">The output series suffix.</param>
    /// <param name="calculate">The pure study calculation.</param>
    /// <param name="axis">The optional output axis.</param>
    /// <param name="plotType">The output plot type.</param>
    /// <param name="style">Optional output styling.</param>
    /// <returns>The derived source.</returns>
    private static ReactivePlotSource CreateStudy(
        IReactivePlotSource source,
        string suffix,
        Func<PlotSeriesData, PlotSeriesData> calculate,
        int? axis,
        PlotType plotType,
        ReactivePlotSeriesStyle? style)
    {
        ArgumentExceptionHelper.ThrowIfNull(source);

        return CreateStudy(source, Accumulate(source), new(suffix, calculate, axis, plotType, style));
    }

    /// <summary>Creates one derived source over accumulated input.</summary>
    /// <param name="source">The source that is studied.</param>
    /// <param name="inputs">The accumulated input of that source.</param>
    /// <param name="definition">The immutable study definition.</param>
    /// <returns>The derived source.</returns>
    private static ReactivePlotSource CreateStudy(
        IReactivePlotSource source,
        IObservable<StudyInput> inputs,
        StudyDefinition definition) =>
        new(CreateKey(source.Key, definition.Suffix, definition.Axis), definition.PlotType, inputs.Select(input => Transform(input, definition))) { XAxisKind = source.XAxisKind };

    /// <summary>Collects the points that each source update leaves the series with.</summary>
    /// <param name="source">The source to study.</param>
    /// <returns>One snapshot of the series for each update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<StudyInput> Accumulate(IReactivePlotSource source) =>
        Observable.Defer(() =>
        {
            var x = new List<double>();
            var y = new List<double>();
            return source.Updates.Select(update => Accumulate(update, x, y));
        });

    /// <summary>Adds one update to the retained points.</summary>
    /// <param name="update">The source update.</param>
    /// <param name="x">Retained X values.</param>
    /// <param name="y">Retained Y values.</param>
    /// <returns>A snapshot of the retained points.</returns>
    private static StudyInput Accumulate(ReactivePlotUpdate update, List<double> x, List<double> y)
    {
        if (update.Kind != ReactivePlotUpdateKind.Append)
        {
            x.Clear();
            y.Clear();
        }

        if (update.Kind == ReactivePlotUpdateKind.Clear)
        {
            return new(update, [], []);
        }

        x.AddRange(update.X);
        y.AddRange(update.Y);
        TrimToLimit(x, y, update.MaxPoints);
        return new(update, x.ToArray(), y.ToArray());
    }

    /// <summary>Transforms one snapshot of the source into a derived replacement update.</summary>
    /// <param name="input">The snapshot.</param>
    /// <param name="definition">The immutable study definition.</param>
    /// <returns>The derived update.</returns>
    private static ReactivePlotUpdate Transform(StudyInput input, in StudyDefinition definition)
    {
        var update = input.Update;
        var key = CreateKey(update.Key, definition.Suffix, definition.Axis);
        if (update.Kind == ReactivePlotUpdateKind.Clear)
        {
            return new(
                key,
                definition.PlotType,
                ReactivePlotUpdateKind.Clear,
                [],
                [],
                update.XAxisKind,
                update.Sequence,
                Style: definition.Style);
        }

        var calculated = definition.Calculate(new(update.Key, input.X, input.Y, update.XAxisKind));
        return calculated.Derive(key, calculated.Y).ToUpdate(definition.PlotType, update.Sequence, definition.Style);
    }

    /// <summary>Creates an output series key.</summary>
    /// <param name="sourceKey">The input key.</param>
    /// <param name="suffix">The output suffix.</param>
    /// <param name="axis">The optional output axis.</param>
    /// <returns>The output key.</returns>
    private static PlotSeriesKey CreateKey(PlotSeriesKey sourceKey, string suffix, int? axis) =>
        new(string.IsNullOrWhiteSpace(sourceKey.Name) ? suffix : $"{sourceKey.Name} {suffix}", axis ?? sourceKey.Axis);

    /// <summary>Shares one accumulated input between a related group of studies.</summary>
    /// <param name="source">The source to share.</param>
    /// <returns>The shared snapshots. A later subscriber receives the latest one, which holds every retained point.</returns>
    private static IObservable<StudyInput> Share(IReactivePlotSource source)
    {
        ArgumentExceptionHelper.ThrowIfNull(source);

        return Accumulate(source).Replay(1).RefCount();
    }

    /// <summary>Applies a rolling point limit to retained study data.</summary>
    /// <param name="x">Retained X values.</param>
    /// <param name="y">Retained Y values.</param>
    /// <param name="maxPoints">The optional point limit.</param>
    private static void TrimToLimit(List<double> x, List<double> y, int? maxPoints)
    {
        if (maxPoints is not { } limit || limit <= 0 || x.Count <= limit)
        {
            return;
        }

        var removeCount = x.Count - limit;
        x.RemoveRange(0, removeCount);
        y.RemoveRange(0, removeCount);
    }

    /// <summary>Groups one source update with the points retained after it.</summary>
    /// <param name="Update">The source update.</param>
    /// <param name="X">The retained X values.</param>
    /// <param name="Y">The retained Y values.</param>
    private readonly record struct StudyInput(ReactivePlotUpdate Update, double[] X, double[] Y);

    /// <summary>Groups the immutable definition used by a derived study.</summary>
    /// <param name="Suffix">The output suffix.</param>
    /// <param name="Calculate">The pure study calculation.</param>
    /// <param name="Axis">The optional output axis.</param>
    /// <param name="PlotType">The output plot type.</param>
    /// <param name="Style">Optional output styling.</param>
    private readonly record struct StudyDefinition(
        string Suffix,
        Func<PlotSeriesData, PlotSeriesData> Calculate,
        int? Axis,
        PlotType PlotType,
        ReactivePlotSeriesStyle? Style);
}
