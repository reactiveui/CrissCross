// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks the plot data records, options and factories keep what they are given.</summary>
public sealed class PlotSeriesDataPropertyTests
{
    /// <summary>The longest generated series.</summary>
    private const int LongestSeries = 20;

    /// <summary>The series name.</summary>
    private const string Name = "Series";

    /// <summary>The color of the styled series.</summary>
    private const string SeriesColor = "#010203";

    /// <summary>The length of # and six digits.</summary>
    private const int OpaqueLength = 7;

    /// <summary>The length of # and eight digits.</summary>
    private const int TransparentLength = 9;

    /// <summary>The line width of a new series.</summary>
    private const double DefaultWidth = 2;

    /// <summary>The marker size of a new series.</summary>
    private const double DefaultMarker = 5;

    /// <summary>The axis of the styled series.</summary>
    private const int Axis = 2;

    /// <summary>The position that all dates come after.</summary>
    private const double BeforeFirstDate = -657_435;

    /// <summary>More ticks than separate two neighbouring doubles near the last date.</summary>
    private const long TickSpacing = 1024;

    /// <summary>The first generated date.</summary>
    private static readonly DateTime First = new(1900, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>The last generated date.</summary>
    private static readonly DateTime Last = new(2200, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Generates keys.</summary>
    private static readonly Gen<PlotSeriesKey> Keys = Gen.Select(Gen.String[0, 5], Gen.Int[-2, 3], static (name, axis) => new PlotSeriesKey(name, axis));

    /// <summary>Generates paired values.</summary>
    private static readonly Gen<XAndY[]> Points = Gen.Select(Gen.Double, Gen.Double, static (first, second) => new XAndY(first, second)).Array[0, LongestSeries];

    /// <summary>Generates a style.</summary>
    private static readonly Gen<ReactivePlotSeriesStyle?> Styles = Gen.Select(
        Gen.Float[0, 10],
        Gen.Enum<PlotLineMode>(),
        Gen.Bool,
        static (width, mode, legend) => new ReactivePlotSeriesStyle { LineWidth = width, LineMode = mode, ShowInLegend = legend }).Null();

    /// <summary>Verifies a series keeps its values, and each update made from it replaces with exactly those values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToUpdate_CarriesTheSeries()
    {
        Gen.Select(Keys, Points, Gen.Enum<PlotType>(), Gen.Long, Styles, Drawn.Of).Sample(static (key, points, type, sequence, style) =>
        {
            var x = Sequences.Map(points, static (p, _) => p.X);
            var y = Sequences.Map(points, static (p, _) => p.Y);
            var series = new PlotSeriesData(key, x, y);
            var named = PlotSeriesData.Numeric(key.Name, key.Axis, x, y);
            var derived = series.Derive(new(Name, 0), x);
            var full = new ReactivePlotUpdate(key, type, ReactivePlotUpdateKind.Replace, x, y, PlotXAxisKind.Numeric, sequence, null, style);
            return named == series
                && series.ToUpdate(type, sequence, style) == full
                && series.ToUpdate(type, sequence) == full with { Style = null }
                && series.ToUpdate(type, style) == full with { Sequence = 0 }
                && series.ToUpdate(type) == full with { Sequence = 0, Style = null }
                && derived.Key == new PlotSeriesKey(Name, 0) && ReferenceEquals(derived.X, x) && ReferenceEquals(derived.Y, x)
                && derived.XAxisKind == series.XAxisKind;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a series needs as many X values as Y values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_AcceptsOnlyPairedValues()
    {
        Gen.Select(Gen.Int[0, 4], Gen.Int[0, 4], Drawn.Of).Sample(static (xs, ys) =>
        {
            try
            {
                var series = new PlotSeriesData(new(Name, 0), new double[xs], new double[ys], PlotXAxisKind.Ticks);
                return xs == ys && series.XAxisKind == PlotXAxisKind.Ticks;
            }
            catch (ArgumentException)
            {
                return xs != ys;
            }
        });

        await Assert.That(static () => new PlotSeriesData(new(Name, 0), null!, [])).Throws<ArgumentNullException>();
        await Assert.That(static () => new PlotSeriesData(new(Name, 0), [], null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => PlotSeriesData.DateTime(Name, 0, (IReadOnlyList<DateTime>)null!, [])).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies dates become the positions that a date axis reads back as the same date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_KeepsTheDatesToTheMillisecond()
    {
        Gen.DateTime[First, Last].Array[0, LongestSeries].Sample(static dates =>
        {
            var series = PlotSeriesData.DateTime(Name, 1, dates, new double[dates.Length]);
            return series.XAxisKind == PlotXAxisKind.OADate
                && series.Key == new PlotSeriesKey(Name, 1)
                && Sequences.All(
                    Sequences.Map(dates, (date, i) => (DateTime.FromOADate(series.X[i]) - date).Duration()),
                    static error => error <= TimeSpan.FromMilliseconds(1));
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the small value types compare by every member.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueRecords_CompareEveryMember()
    {
        Keys.Equality(static f => f
            .Compared(static (key, name) => key with { Name = name }, Gen.String[0, 5])
            .Compared(static (key, axis) => key with { Axis = axis }, Gen.Int));
        Gen.Select(Gen.Double, Gen.Double, static (x, y) => new PlotDataPoint(x, y)).Equality(static f => f
            .Compared(static (point, x) => point with { X = x }, Gen.Double)
            .Compared(static (point, y) => point with { Y = y }, Gen.Double));
        Gen.Const(static () => new ReactivePlotSeriesStyle { Color = null }).Equality(static f => f
            .Compared(static (style, v) => style with { Color = v }, Gen.String[0, 5])
            .Compared(static (style, v) => style with { LineWidth = v }, Gen.Float)
            .Compared(static (style, v) => style with { MarkerSize = v }, Gen.Float)
            .Compared(static (style, v) => style with { LineMode = v }, Gen.Enum<PlotLineMode>())
            .Compared(static (style, v) => style with { BaselineMode = v }, Gen.Enum<PlotBaselineMode>())
            .Compared(static (style, v) => style with { Baseline = v }, Gen.Double)
            .Compared(static (style, v) => style with { ShowInLegend = v }, Gen.Bool));
        Gen.Const(static () => new ReactivePlotTheme()).Equality(static f => f
            .Compared(static (theme, v) => theme with { FigureBackground = v }, Gen.String[0, 5])
            .Compared(static (theme, v) => theme with { DataBackground = v }, Gen.String[0, 5])
            .Compared(static (theme, v) => theme with { Axis = v }, Gen.String[0, 5])
            .Compared(static (theme, v) => theme with { Grid = v }, Gen.String[0, 5])
            .Compared(static (theme, v) => theme with { LegendBackground = v }, Gen.String[0, 5])
            .Compared(static (theme, v) => theme with { LegendForeground = v }, Gen.String[0, 5]));
        Gen.Const(static () => new ReactivePlotBindingOptions()).Equality(static f => f
            .Compared(static (options, v) => options with { BatchWindow = v }, Gen.TimeSpan)
            .Compared(static (options, v) => options with { MaxBatchSize = v }, Gen.Int)
            .Compared(static (options, v) => options with { MaxVisiblePoints = v }, Gen.Int)
            .Compared(static (options, v) => options with { MaxAxisCount = v }, Gen.Int)
            .Compared(static (options, v) => options with { OverflowStrategy = v }, Gen.Enum<ReactivePlotOverflowStrategy>())
            .Compared(static (options, v) => options with { ErrorMode = v }, Gen.Enum<ReactivePlotErrorMode>())
            .Compared(static (options, v) => options with { SourceScheduler = v ? ImmediateScheduler.Instance : null }, Gen.Bool)
            .Compared(static (options, v) => options with { UiScheduler = v ? ImmediateScheduler.Instance : null }, Gen.Bool));

        await Assert.That(ReactivePlotTheme.Light).IsNotEqualTo(ReactivePlotTheme.Dark);
        await Assert.That(ReactivePlotTheme.Dark).IsEqualTo(new());
        await Assert.That(new ReactivePlotBindingOptions().ErrorMode).IsEqualTo(ReactivePlotErrorMode.SurfaceAndStopSeries);
    }

    /// <summary>Verifies every option holder returns what it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UiOptions_KeepTheirValues()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (first, second, third) =>
        {
            var crosshair = new CrosshairUIOptions(first, second, third, null, TimeProvider.System);
            var signal = new SignalUIOptions { AutoScale = first, ManualScale = second, Ticks = third };
            var streamer = new StreamerUIOptions { AutoScale = first, ManualScale = second, FixedPoints = third };
            return crosshair is { CoordinatesObservable: null }
                && new FirstSecondAndThird(crosshair.IsXAxisDateTime, crosshair.AutoScale, crosshair.ManualScale) == new FirstSecondAndThird(first, second, third)
                && ReferenceEquals(crosshair.TimeProvider, TimeProvider.System)
                && new FirstSecondAndThird(signal.AutoScale, signal.ManualScale, signal.Ticks) == new FirstSecondAndThird(first, second, third)
                && signal is { FixedPoints: null, NumberPointsPlotted: null }
                && new FirstSecondAndThird(streamer.AutoScale, streamer.ManualScale, streamer.FixedPoints) == new FirstSecondAndThird(first, second, third);
        });

        await Assert.That(static () => new CrosshairUIOptions(true, true, true, null, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a color is a known name, or # with six or eight hexadecimal digits, and anything else draws white.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorNames_AcceptNamesAndHexadecimal()
    {
        var hex = Gen.Select(Gen.Int[0, 10], Gen.Char["0123456789abcdefABCDEFg "], static (length, c) => $"#{new string(c, length)}");
        var names = Gen.OneOf("red", "Blue", "TRANSPARENT", "notAColor", string.Empty);
        Gen.OneOf(hex, names, Gen.String[0, 9]).Sample(static text =>
        {
            var expected = text.StartsWith('#')
                ? text.Length is OpaqueLength or TransparentLength && IsHex(text.AsSpan(1))
                : System.Drawing.Color.FromName(text).IsKnownColor;
            var resolved = ColorNames.Resolve(text);
            return ColorNames.IsColor(text) == expected && (expected || resolved == CrissCross.Plot.Color.FromHex("#808080"));
        });

        await Assert.That(ColorNames.Resolve(null)).IsEqualTo(CrissCross.Plot.Color.FromHex("#808080"));
    }

    /// <summary>Verifies a setting is taken exactly when it is usable, and left unchanged when it is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesSettings_RefuseUnusableNumbers()
    {
        var numbers = Gen.OneOf(Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity, 0, -1, double.MaxValue), Gen.Double[-10, 10]);
        Gen.Select(numbers, Gen.Int[-2, 3], Drawn.Of).Sample(static (value, points) =>
        {
            using var settings = new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, "red");
            var size = double.IsFinite(value) && value >= 0 && value <= float.MaxValue;
            return Takes(() => settings.LineWidth = value) == size && settings.LineWidth.CompareTo(size ? value : DefaultWidth) == 0
                && Takes(() => settings.MarkerSize = value) == size && settings.MarkerSize.CompareTo(size ? value : DefaultMarker) == 0
                && Takes(() => settings.Baseline = value) == double.IsFinite(value) && settings.Baseline.CompareTo(double.IsFinite(value) ? value : 0) == 0
                && Takes(() => settings.SamplePeriod = value) == (double.IsFinite(value) && value > 0)
                && settings.SamplePeriod.CompareTo(double.IsFinite(value) && value > 0 ? value : 1) == 0
                && Takes(() => settings.MaxPoints = points) == (points > 0) && settings.MaxPoints == (points > 0 ? points : null);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the choices of a series are kept and turned into its style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesSettings_MakeTheStyleTheyHold()
    {
        Gen.Select(
            Gen.Enum<PlotType>(),
            Gen.Enum<PlotLineMode>(),
            Gen.Enum<PlotBaselineMode>(),
            Gen.Enum<StreamerViewMode>(),
            Gen.Bool,
            Gen.Bool,
            Gen.String[0, 5],
            Drawn.Of).Sample(static (type, line, baseline, view, visible, flag, label) =>
        {
            using var settings = new ReactivePlotSeriesSettings(new(Name, Axis), type, SeriesColor);
            var startsAsPoints = settings.LineMode == (type == PlotType.Points ? PlotLineMode.MarkersOnly : PlotLineMode.LineOnly);
            settings.LineMode = line;
            settings.BaselineMode = baseline;
            settings.StreamerViewMode = view;
            settings.IsVisible = visible;
            settings.ShowInLegend = flag;
            settings.IsPaused = flag;
            settings.IsCrossHairVisible = flag;
            settings.SeriesLabel = label;
            var style = settings.CreateStyle();
            return startsAsPoints
                && style.LineMode == (visible ? line : PlotLineMode.Hidden)
                && style.BaselineMode == baseline
                && style.ShowInLegend == flag
                && style.Color == SeriesColor
                && new SeriesSettingsMakeTheStyleTheyHoldObservation(
                    settings.StreamerViewMode,
                    settings.IsPaused,
                    settings.IsCrossHairVisible) == new SeriesSettingsMakeTheStyleTheyHoldObservation(view, flag, flag)
                && new SeriesSettingsMakeTheStyleTheyHoldKeyObservationSecond(
                    settings.Key,
                    settings.SeriesName,
                    settings.SeriesLabel,
                    settings.PlotType) == new SeriesSettingsMakeTheStyleTheyHoldKeyObservationSecond(new PlotSeriesKey(Name, Axis), Name, label, type);
        });

        using var checkedSettings = new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, "red");
        await Assert.That(() => checkedSettings.Color = "nope").Throws<ArgumentException>();
        await Assert.That(() => checkedSettings.Color = null!).Throws<ArgumentNullException>();
        await Assert.That(() => checkedSettings.SeriesLabel = null!).Throws<ArgumentNullException>();
        await Assert.That(static () => new ReactivePlotSeriesSettings(new(Name, 0), PlotType.Line, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies the style stays the same one until a setting that it holds changes, and then holds the new value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesSettings_KeepTheStyleUntilASettingChanges()
    {
        Action<ReactivePlotSeriesSettings>[] changes =
        [
            static settings => settings.Color = "Red",
            static settings => settings.LineWidth++,
            static settings => settings.MarkerSize++,
            static settings => settings.LineMode = PlotLineMode.LineAndMarkers,
            static settings => settings.IsVisible = false,
            static settings => settings.BaselineMode = PlotBaselineMode.Custom,
            static settings => settings.Baseline++,
            static settings => settings.ShowInLegend = false,
        ];
        Gen.Int[0, changes.Length - 1].Array[1, changes.Length].Sample(picks =>
        {
            using var settings = new ReactivePlotSeriesSettings(new(Name, Axis), PlotType.Line, SeriesColor);
            foreach (var pick in picks)
            {
                var before = settings.CreateStyle();
                var isKept = ReferenceEquals(settings.CreateStyle(), before);
                changes[pick](settings);
                var after = settings.CreateStyle();
                if (!isKept || ReferenceEquals(after, before) != (after == before))
                {
                    return false;
                }
            }

            return true;
        });
        using var changed = new ReactivePlotSeriesSettings(new(Name, Axis), PlotType.Line, SeriesColor);
        var first = changed.CreateStyle();
        foreach (var change in changes)
        {
            change(changed);
        }

        await Assert.That(changed.CreateStyle()).IsNotEqualTo(first);
        await Assert.That(changed.CreateStyle().Color).IsEqualTo("Red");
    }

    /// <summary>Verifies positions that are dates read as dates, and all others as numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AxisDates_WriteEveryPosition()
    {
        var positions = Gen.OneOf(Gen.Double[-700_000, 3_000_000], Gen.Double.Special);
        positions.Sample(static position =>
        {
            var supported = position > BeforeFirstDate && position <= DateTime.MaxValue.ToOADate();
            var text = AxisDates.ToText(position, "yyyy");
            return AxisDates.IsSupported(position) == supported
                && text == (supported
                    ? DateLabels.Format(new(DateTime.FromOADate(position), TimeSpan.Zero), "yyyy")
                    : position.ToString("F2", System.Globalization.CultureInfo.CurrentCulture));
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies ticks the axis can show become their date, and all others become a gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClockTicks_GiveAPositionOrAGap()
    {
        var first = new DateTime(100, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).Ticks;
        var ticks = Gen.OneOf(Gen.Long[first, DateTime.MaxValue.Ticks - TickSpacing].Select(static t => (double)t), Gen.Double.Special, Gen.Double[-1e19, 1e19]);
        ticks.Sample(value =>
        {
            var position = ClockTicks.ToAxisPosition(value);
            return value >= first && value < DateTime.MaxValue.Ticks
                ? position.CompareTo(new DateTime(Convert.ToInt64(value), DateTimeKind.Local).ToOADate()) == 0
                : double.IsNaN(position);
        });

        await Task.CompletedTask;
    }

    /// <summary>Checks every character is a hexadecimal digit.</summary>
    /// <param name="text">The characters.</param>
    /// <returns>Whether all are.</returns>
    private static bool IsHex(ReadOnlySpan<char> text)
    {
        foreach (var c in text)
        {
            if (!Uri.IsHexDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Runs a setter, telling whether it accepted the value.</summary>
    /// <param name="set">The setter.</param>
    /// <returns>Whether no range error was thrown.</returns>
    private static bool Takes(Action set)
    {
        try
        {
            set();
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }
}
