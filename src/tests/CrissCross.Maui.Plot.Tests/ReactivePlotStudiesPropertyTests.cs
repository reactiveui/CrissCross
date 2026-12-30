// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks a study of a stream is the study of the points that the stream leaves the series with.</summary>
public sealed class ReactivePlotStudiesPropertyTests
{
    /// <summary>How many appends are drawn for each replace and each clear.</summary>
    private const int AppendWeight = 6;

    /// <summary>The axis of the source series.</summary>
    private const int SourceAxis = 2;

    /// <summary>How much longer the slow MACD period is than the fast one.</summary>
    private const int SlowerBy = 3;

    /// <summary>The conventional RSI period.</summary>
    private const int StrengthPeriod = 14;

    /// <summary>The conventional fast MACD period.</summary>
    private const int FastPeriod = 12;

    /// <summary>The conventional slow MACD period.</summary>
    private const int SlowPeriod = 26;

    /// <summary>The conventional signal period.</summary>
    private const int SignalPeriod = 9;

    /// <summary>The conventional Bollinger period.</summary>
    private const int BandPeriod = 20;

    /// <summary>The conventional number of standard deviations.</summary>
    private const double BandWidth = 2;

    /// <summary>A number of standard deviations that is not the conventional one.</summary>
    private const double OtherWidth = 1.5;

    /// <summary>Gets a generator of updates of each kind, some with a point limit.</summary>
    private static Gen<Change[]> Changes { get; } = Gen.Select(
        Weighted.Choose(
            Weighted.Of(AppendWeight, Gen.Const(ReactivePlotUpdateKind.Append)),
            Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Replace)),
            Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Clear))),
        PlotGenerators.Value.Array[1, 20],
        Gen.OneOf(Gen.Const((int?)null), Gen.Int[-1, 40].Select(static limit => (int?)limit)),
        static (kind, y, limit) => new Change(kind, y, limit)).Array[1, 6];

    /// <summary>Checks every study, however it is asked for, gives the calculation over the retained points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Studies_FollowTheRetainedPoints()
    {
        Gen.Select(Changes, Gen.OneOf("Speed", string.Empty, " "), Gen.Int[0, 3].Nullable(), Gen.Int[1, 8], Drawn.Of).Sample(
            static (changes, name, axis, period) => Follows(changes, new(name, SourceAxis), axis, period));

        await Assert.That(static () => ReactivePlotStudies.SimpleMovingAverage(null!, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotStudies.ExponentialMovingAverage(null!, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotStudies.RelativeStrengthIndex(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotStudies.MovingAverageConvergenceDivergence(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotStudies.BollingerBands(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotStudies.Ichimoku(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Sends changes to a source and checks every study of it after each one.</summary>
    /// <param name="changes">The changes.</param>
    /// <param name="key">The key of the source.</param>
    /// <param name="axis">The axis asked for.</param>
    /// <param name="period">The period asked for.</param>
    /// <returns>Whether every study was right every time.</returns>
    private static bool Follows(Change[] changes, PlotSeriesKey key, int? axis, int period)
    {
        using var updates = new Signal<ReactivePlotUpdate>();
        var source = ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates, PlotXAxisKind.Ticks);
        var studies = Studies(source, period, axis);
        var received = new List<ReactivePlotUpdate>[studies.Count];
        var subscriptions = new IDisposable[studies.Count];
        for (var i = 0; i < studies.Count; i++)
        {
            received[i] = [];
            subscriptions[i] = studies[i].Source.Updates.Subscribe(received[i].Add);
        }

        List<double> retained = [];
        var isRight = true;
        for (var step = 0; step < changes.Length; step++)
        {
            var (kind, y, limit) = changes[step];
            updates.OnNext(new(key, PlotType.Signal, kind, IndicatorModels.Positions(y.Length), y, PlotXAxisKind.Ticks, step, limit));
            Retain(retained, changes[step]);
            isRight &= AreRight(studies, received, new(key, axis, step, kind, retained));
        }

        foreach (var subscription in subscriptions)
        {
            subscription.Dispose();
        }

        return isRight;
    }

    /// <summary>Checks the latest update of every study.</summary>
    /// <param name="studies">The studies.</param>
    /// <param name="received">The updates of each study.</param>
    /// <param name="step">What was sent to the source.</param>
    /// <returns>Whether every study sent the right update.</returns>
    private static bool AreRight(List<Study> studies, List<ReactivePlotUpdate>[] received, Step step)
    {
        var isRight = true;
        for (var i = 0; i < studies.Count; i++)
        {
            isRight &= received[i].Count == step.Sequence + 1
                && IsDescribed(received[i][step.Sequence], studies[i], step.Key, step.Axis, step.Sequence)
                && HasStudyValues(received[i][step.Sequence], studies[i], step.Kind, step.Retained);
        }

        return isRight;
    }

    /// <summary>Applies one change to the points a series keeps.</summary>
    /// <param name="retained">The Y values kept.</param>
    /// <param name="change">The change.</param>
    private static void Retain(List<double> retained, Change change)
    {
        if (change.Kind != ReactivePlotUpdateKind.Append)
        {
            retained.Clear();
        }

        if (change.Kind == ReactivePlotUpdateKind.Clear)
        {
            return;
        }

        retained.AddRange(change.Y);
        while (change.MaxPoints > 0 && retained.Count > change.MaxPoints)
        {
            retained.RemoveAt(0);
        }
    }

    /// <summary>Checks the names, type and style of one study update.</summary>
    /// <param name="actual">The update of the study.</param>
    /// <param name="study">The study.</param>
    /// <param name="key">The key of the source.</param>
    /// <param name="axis">The axis asked for.</param>
    /// <param name="step">The sequence of the source update.</param>
    /// <returns>Whether they are right.</returns>
    private static bool IsDescribed(ReactivePlotUpdate actual, Study study, PlotSeriesKey key, int? axis, int step)
    {
        var name = string.IsNullOrWhiteSpace(key.Name) ? study.Suffix : $"{key.Name} {study.Suffix}";
        var expected = new PlotSeriesKey(name, axis ?? key.Axis);
        var isUpdate = actual.Key == expected && actual.PlotType == study.Type && actual.Sequence == step;
        var isPlain = actual.XAxisKind == PlotXAxisKind.Ticks && actual.MaxPoints is null;
        return IsSource(study, expected) && isUpdate && isPlain && (actual.Style?.Color is null) != study.IsColored;
    }

    /// <summary>Checks what a study source says about itself.</summary>
    /// <param name="study">The study.</param>
    /// <param name="expected">The key it should have.</param>
    /// <returns>Whether it is right.</returns>
    private static bool IsSource(Study study, PlotSeriesKey expected) =>
        study.Source.Key == expected && study.Source.PlotType == study.Type
        && ((ReactivePlotSource)study.Source).XAxisKind == PlotXAxisKind.Ticks;

    /// <summary>Checks the kind and values of one study update.</summary>
    /// <param name="actual">The update of the study.</param>
    /// <param name="study">The study.</param>
    /// <param name="kind">The kind of the source update.</param>
    /// <param name="retained">The Y values the series keeps.</param>
    /// <returns>Whether they are right.</returns>
    private static bool HasStudyValues(ReactivePlotUpdate actual, Study study, ReactivePlotUpdateKind kind, List<double> retained)
    {
        if (kind == ReactivePlotUpdateKind.Clear)
        {
            return actual.Kind == ReactivePlotUpdateKind.Clear && actual.X.Count == 0 && actual.Y.Count == 0;
        }

        // The X values are the positions within each source update, so only their number is fixed.
        var input = new PlotSeriesData(default, IndicatorModels.Positions(retained.Count), [.. retained]);
        return actual.Kind == ReactivePlotUpdateKind.Replace && actual.X.Count == retained.Count
            && IndicatorModels.Close(actual.Y, study.Calculate(input).Y);
    }

    /// <summary>Lists every way of asking for a study, with what it should give.</summary>
    /// <param name="source">The source.</param>
    /// <param name="period">The period.</param>
    /// <param name="axis">The axis.</param>
    /// <returns>The studies. Those made without an axis are only listed when no axis is asked for.</returns>
    private static List<Study> Studies(IReactivePlotSource source, int period, int? axis)
    {
        List<Study> studies = [];
        AddWithAxis(studies, source, period, axis);
        if (axis is null)
        {
            AddWithoutAxis(studies, source, period);
        }

        return studies;
    }

    /// <summary>Adds the studies that are asked for with an axis.</summary>
    /// <param name="studies">The list to add to.</param>
    /// <param name="source">The source.</param>
    /// <param name="period">The period.</param>
    /// <param name="axis">The axis.</param>
    private static void AddWithAxis(List<Study> studies, IReactivePlotSource source, int period, int? axis)
    {
        var slow = period + SlowerBy;
        var style = new ReactivePlotSeriesStyle { Color = "Red" };
        studies.Add(Average(ReactivePlotStudies.SimpleMovingAverage(source, period, axis, style), period, true));
        studies.Add(Exponential(ReactivePlotStudies.ExponentialMovingAverage(source, period, axis, style), period, true));
        studies.Add(Strength(ReactivePlotStudies.RelativeStrengthIndex(source, period, axis, style), period, true));
        AddMacd(studies, ReactivePlotStudies.MovingAverageConvergenceDivergence(source, period, slow, period, axis), new(period, slow, period));
        AddMacd(studies, ReactivePlotStudies.MovingAverageConvergenceDivergence(source, axis), new(FastPeriod, SlowPeriod, SignalPeriod));
        AddBands(studies, ReactivePlotStudies.BollingerBands(source, period, OtherWidth, axis), period, OtherWidth);
        AddBands(studies, ReactivePlotStudies.BollingerBands(source, axis), BandPeriod, BandWidth);
        AddCloud(studies, ReactivePlotStudies.Ichimoku(source, axis));
    }

    /// <summary>Adds the studies that are asked for without an axis.</summary>
    /// <param name="studies">The list to add to.</param>
    /// <param name="source">The source.</param>
    /// <param name="period">The period.</param>
    private static void AddWithoutAxis(List<Study> studies, IReactivePlotSource source, int period)
    {
        studies.Add(Average(ReactivePlotStudies.SimpleMovingAverage(source, period), period, false));
        studies.Add(Exponential(ReactivePlotStudies.ExponentialMovingAverage(source, period), period, false));
        studies.Add(Strength(ReactivePlotStudies.RelativeStrengthIndex(source, period), period, false));
        studies.Add(Strength(ReactivePlotStudies.RelativeStrengthIndex(source), StrengthPeriod, false));
        AddMacd(studies, ReactivePlotStudies.MovingAverageConvergenceDivergence(source), new(FastPeriod, SlowPeriod, SignalPeriod));
        AddBands(studies, ReactivePlotStudies.BollingerBands(source), BandPeriod, BandWidth);
        AddCloud(studies, ReactivePlotStudies.Ichimoku(source));
    }

    /// <summary>Describes a simple moving average study.</summary>
    /// <param name="source">The study source.</param>
    /// <param name="period">The period.</param>
    /// <param name="isStyled">Whether a color was given.</param>
    /// <returns>The study.</returns>
    private static Study Average(IReactivePlotSource source, int period, bool isStyled) =>
        new(source, $"SMA({period})", data => TechnicalIndicators.SimpleMovingAverage(data, period), isStyled);

    /// <summary>Describes an exponential moving average study.</summary>
    /// <param name="source">The study source.</param>
    /// <param name="period">The period.</param>
    /// <param name="isStyled">Whether a color was given.</param>
    /// <returns>The study.</returns>
    private static Study Exponential(IReactivePlotSource source, int period, bool isStyled) =>
        new(source, $"EMA({period})", data => TechnicalIndicators.ExponentialMovingAverage(data, period), isStyled);

    /// <summary>Describes a Relative Strength Index study.</summary>
    /// <param name="source">The study source.</param>
    /// <param name="period">The period.</param>
    /// <param name="isStyled">Whether a color was given.</param>
    /// <returns>The study.</returns>
    private static Study Strength(IReactivePlotSource source, int period, bool isStyled) =>
        new(source, $"RSI({period})", data => TechnicalIndicators.RelativeStrengthIndex(data, period), isStyled);

    /// <summary>Adds the three MACD studies.</summary>
    /// <param name="studies">The list to add to.</param>
    /// <param name="sources">The study sources.</param>
    /// <param name="periods">The fast, slow and signal periods.</param>
    private static void AddMacd(List<Study> studies, IReadOnlyList<IReactivePlotSource> sources, FastSlowAndSignal periods)
    {
        var (fast, slow, signal) = periods;
        studies.Add(new(sources[0], "MACD", data => Calculate(data).Macd, true));
        studies.Add(new(sources[1], "MACD Signal", data => Calculate(data).Signal, true));
        studies.Add(new(sources[^1], "MACD Histogram", data => Calculate(data).Histogram, true, PlotType.Bar));

        MacdResult Calculate(PlotSeriesData data) => TechnicalIndicators.MovingAverageConvergenceDivergence(data, fast, slow, signal);
    }

    /// <summary>Adds the three Bollinger Band studies.</summary>
    /// <param name="studies">The list to add to.</param>
    /// <param name="sources">The study sources.</param>
    /// <param name="period">The period.</param>
    /// <param name="width">The number of standard deviations.</param>
    private static void AddBands(List<Study> studies, IReadOnlyList<IReactivePlotSource> sources, int period, double width)
    {
        studies.Add(new(sources[0], "Bollinger Middle", data => Calculate(data).Middle, true));
        studies.Add(new(sources[1], "Bollinger Upper", data => Calculate(data).Upper, true));
        studies.Add(new(sources[^1], "Bollinger Lower", data => Calculate(data).Lower, true));

        BollingerBandsResult Calculate(PlotSeriesData data) => TechnicalIndicators.BollingerBands(data, period, width);
    }

    /// <summary>Adds the five Ichimoku studies.</summary>
    /// <param name="studies">The list to add to.</param>
    /// <param name="sources">The study sources.</param>
    private static void AddCloud(List<Study> studies, IReadOnlyList<IReactivePlotSource> sources)
    {
        SuffixAndCalculate[] lines =
        [
            new SuffixAndCalculate("Ichimoku Conversion", static data => TechnicalIndicators.Ichimoku(data).Conversion),
            new SuffixAndCalculate("Ichimoku Base", static data => TechnicalIndicators.Ichimoku(data).Base),
            new SuffixAndCalculate("Ichimoku Span A", static data => TechnicalIndicators.Ichimoku(data).LeadingSpanA),
            new SuffixAndCalculate("Ichimoku Span B", static data => TechnicalIndicators.Ichimoku(data).LeadingSpanB),
            new SuffixAndCalculate("Ichimoku Lagging", static data => TechnicalIndicators.Ichimoku(data).Lagging),
        ];
        for (var i = 0; i < lines.Length; i++)
        {
            studies.Add(new(sources[i], lines[i].Suffix, lines[i].Calculate, true));
        }
    }

    /// <summary>One change that has been sent, and what it leaves.</summary>
    /// <param name="Key">The key of the source.</param>
    /// <param name="Axis">The axis asked for.</param>
    /// <param name="Sequence">The position of the change.</param>
    /// <param name="Kind">The kind of the change.</param>
    /// <param name="Retained">The Y values the series keeps.</param>
    private sealed record Step(PlotSeriesKey Key, int? Axis, int Sequence, ReactivePlotUpdateKind Kind, List<double> Retained);

    /// <summary>One change sent by a source.</summary>
    /// <param name="Kind">The kind of update.</param>
    /// <param name="Y">The Y values.</param>
    /// <param name="MaxPoints">The point limit.</param>
    private sealed record Change(ReactivePlotUpdateKind Kind, double[] Y, int? MaxPoints);

    /// <summary>One study and what it should give.</summary>
    /// <param name="Source">The study source.</param>
    /// <param name="Suffix">The text added to the series name.</param>
    /// <param name="Calculate">The calculation.</param>
    /// <param name="IsColored">Whether the study has a color of its own.</param>
    /// <param name="Type">The way it is drawn.</param>
    private sealed record Study(
        IReactivePlotSource Source,
        string Suffix,
        Func<PlotSeriesData, PlotSeriesData> Calculate,
        bool IsColored,
        PlotType Type = PlotType.Line);
}
