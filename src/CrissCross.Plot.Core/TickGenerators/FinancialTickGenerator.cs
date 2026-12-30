// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Buffers;

namespace CrissCross.Plot.TickGenerators;

/// <summary>
/// Experimental tick generator designed for displaying financial time series data
/// where values are evenly spaced visually despite having DateTimes which may contain gaps.
/// </summary>
/// <param name="dates">The dates represented by the financial series.</param>
[System.Diagnostics.DebuggerDisplay("FinancialTickGenerator: {Ticks}")]
public class FinancialTickGenerator(DateTimeOffset[] dates) : ITickGenerator
{
    /// <summary>A view shorter than this many days is labelled by day.</summary>
    private const int ShortRangeThresholdDays = 45;

    /// <summary>A view shorter than this many days is labelled by month, and a longer one by year.</summary>
    private const int LongRangeThresholdDays = 730;

    /// <summary>The fewest days in a month that has to leave room before the next month's label.</summary>
    private const int DaysInShortMonth = 30;

    /// <summary>The most days in a month.</summary>
    private const int DaysInLongMonth = 31;

    /// <summary>The space kept between two labels, in pixels.</summary>
    private const float LabelGap = 6;

    /// <summary>The numbers of days between day ticks, from the closest.</summary>
    private static readonly int[] _daySteps = [1, 2, 5, 10, 31];

    /// <summary>The numbers of months between month ticks, from the closest.</summary>
    private static readonly int[] _monthSteps = [1, 2, 3, 6, 12];

    /// <summary>The numbers of years between year ticks, from the closest.</summary>
    private static readonly int[] _yearSteps = [1, 2, 5, 10, 20, 25, 50, 100, 200, 500, 1000, 2000, 5000, 10_000];

    /// <summary>
    /// The names of months and years made so far for the kind of label last asked for, each with its width,
    /// by the index of its date and what it marks.
    /// </summary>
    private readonly Dictionary<long, MeasuredLabel> _names = [];

    /// <summary>The days of the month made so far for the kind of label last asked for, each with its width, by the day.</summary>
    private readonly MeasuredLabel[] _days = new MeasuredLabel[DaysInLongMonth + 1];

    /// <summary>The ticks picked the last time, and what was asked for.</summary>
    private Picked _state = Picked.None;

    /// <summary>Initializes a new instance of the <see cref="FinancialTickGenerator"/> class from clock times.</summary>
    /// <param name="dates">The date of each value on the axis.</param>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public FinancialTickGenerator(DateTime[] dates)
        : this(dates.ToDateTimeOffsets())
    {
    }

#if NET
    /// <summary>Initializes a new instance of the <see cref="FinancialTickGenerator"/> class from days, one for each value on the axis.</summary>
    /// <param name="dates">The day of each value on the axis.</param>
    public FinancialTickGenerator(DateOnly[] dates)
        : this(dates.ToDateTimeOffsets())
    {
    }
#endif

    /// <summary>What a tick marks the start of.</summary>
    private enum TickPeriod
    {
        /// <summary>A new day.</summary>
        Day = 0,

        /// <summary>A new month.</summary>
        Month = 1,

        /// <summary>A new year.</summary>
        Year = 2,
    }

    /// <summary>Gets the generated ticks.</summary>
    public Tick[] Ticks => _state.Ticks;

    /// <summary>Gets or sets the maximum number of ticks to generate.</summary>
    public int MaxTickCount { get; set; } = 1000;

    /// <summary>
    /// Gets nOTE: Using a tick generator like this for financial charting is probably not the best solution.
    /// Tick generators are for things like tick marks and grid lines.
    /// Tick marks strictly have a single text label, but financial charts may benefit
    /// from stacked labels like month on top and day on bottom.
    /// A custom plottable may be ideal for displaying DateTime labels outside the data area.
    /// This class works somewhat, but is limited in how much it can do.
    /// </summary>
    private DateTimeOffset[] Dates { get; } = dates;

    /// <summary>
    /// Regenerates ticks for the visible range: at new days, months or years, depending on how much time is shown.
    /// Ticks are spaced further apart when their labels would not fit along the axis.
    /// </summary>
    /// <param name="range">The visible coordinate range.</param>
    /// <param name="edge">The axis edge.</param>
    /// <param name="size">The axis size.</param>
    /// <param name="paint">The paint settings.</param>
    /// <param name="labelStyle">The tick-label style.</param>
    public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
    {
        if (Dates.Length == 0)
        {
            // The dates cannot change, so there have never been any ticks to clear.
            return;
        }

        var first = (int)Math.Max(0, Math.Ceiling(range.Min));
        var last = (int)Math.Min(Dates.Length - 1, Math.Floor(range.Max));
        LabelRoom room = new(paint, labelStyle, size.Length, MaxTickCount, edge is Edge.Left or Edge.Right);
        TickRequest asked = new(first, last, room.Length, room.Most, new(LabelFace.Of(labelStyle), CultureInfo.CurrentCulture, room.Vertical));
        if (asked == _state.Asked)
        {
            // The dates cannot change, so the same question has the answer it had the last time.
            return;
        }

        var lineHeight = _state.LineHeight;
        if (asked.Kind != _state.Asked.Kind)
        {
            // Another font, culture or direction gives other labels and other sizes.
            _names.Clear();
            Array.Clear(_days, 0, _days.Length);
            lineHeight = float.NaN;
        }

        if (first >= last)
        {
            _state = new([], asked, lineHeight);
            return;
        }

        // Clock times are compared, as the axis shows them, so an offset that changes between the dates does not count.
        var period = (Dates[last].DateTime - Dates[first].DateTime).TotalDays switch
        {
            < ShortRangeThresholdDays => TickPeriod.Day,
            < LongRangeThresholdDays => TickPeriod.Month,
            _ => TickPeriod.Year,
        };

        // The first date of the series has nothing before it to differ from.
        var from = Math.Max(1, first);
        var most = last - from + 1;

        // One half holds the dates that can have a tick, and the other the ones kept at a wider spacing.
        var marks = ArrayPool<TickStart>.Shared.Rent(most + most);
        var count = FindStarts(period, from, last, marks);
        var ticks = count == 0 ? [] : Pick(period, marks.AsSpan(0, count), marks.AsSpan(most, most), in room, ref lineHeight);
        ArrayPool<TickStart>.Shared.Return(marks);
        _state = new(ticks, asked, lineHeight);
    }

    /// <summary>Keeps the ticks that fall on a multiple of a step.</summary>
    /// <param name="period">What the ticks mark.</param>
    /// <param name="starts">The dates that can have a tick.</param>
    /// <param name="step">The number of days, months or years between ticks.</param>
    /// <param name="kept">Where the dates kept go.</param>
    /// <returns>The number of dates kept.</returns>
    private static int Thin(TickPeriod period, ReadOnlySpan<TickStart> starts, int step, Span<TickStart> kept)
    {
        var count = 0;
        foreach (ref readonly var start in starts)
        {
            // A new month counts as day zero, so it keeps its name at every spacing.
            var number = period switch
            {
                TickPeriod.Year => start.Year,
                TickPeriod.Month => start.Month - 1,
                _ => start.NewMonth ? 0 : start.Day - 1,
            };

            // A day too near the end of its month would crowd the next month's name.
            if (number % step != 0 || (period == TickPeriod.Day && number != 0 && number + step > DaysInShortMonth))
            {
                continue;
            }

            kept[count] = start;
            count++;
        }

        return count;
    }

    /// <summary>Finds the dates that begin a new day, month or year.</summary>
    /// <param name="period">What has to change.</param>
    /// <param name="first">The first index to look at, at least one.</param>
    /// <param name="last">The last index to look at.</param>
    /// <param name="starts">Where the dates go. It has room for every index looked at.</param>
    /// <returns>The number of dates found.</returns>
    private int FindStarts(TickPeriod period, int first, int last, Span<TickStart> starts)
    {
        var count = 0;

        // Each clock time is taken apart once, because a DateTimeOffset adds its offset again every time a part of it is read.
        var before = Dates[first - 1].DateTime;
        var beforeYear = before.Year;
        var beforeMonth = before.Month;
        var beforeDay = before.Day;
        for (var index = first; index <= last; index++)
        {
            var date = Dates[index].DateTime;
            var year = date.Year;
            var month = date.Month;
            var day = date.Day;
            var newYear = year != beforeYear;
            var newMonth = newYear || month != beforeMonth;
            var isStart = period switch
            {
                TickPeriod.Year => newYear,
                TickPeriod.Month => newMonth,
                _ => newMonth || day != beforeDay,
            };
            if (isStart)
            {
                starts[count] = new(index, year, month, day, newMonth);
                count++;
            }

            beforeYear = year;
            beforeMonth = month;
            beforeDay = day;
        }

        return count;
    }

    /// <summary>Labels the closest spacing of ticks that fits along the axis, or only the first tick when none does.</summary>
    /// <param name="period">What the ticks mark.</param>
    /// <param name="starts">The dates that can have a tick. There is at least one.</param>
    /// <param name="spare">Room for the dates kept at a wider spacing, as many as there are starts.</param>
    /// <param name="room">The space for labels.</param>
    /// <param name="lineHeight">The height of a line of the labels, which is not a number until it is measured.</param>
    /// <returns>The ticks.</returns>
    private Tick[] Pick(TickPeriod period, ReadOnlySpan<TickStart> starts, Span<TickStart> spare, in LabelRoom room, ref float lineHeight)
    {
        var steps = period switch
        {
            TickPeriod.Year => _yearSteps,
            TickPeriod.Month => _monthSteps,
            _ => _daySteps,
        };

        foreach (var step in steps)
        {
            var kept = step == 1 ? starts : spare[..Thin(period, starts, step, spare)];
            if (kept.IsEmpty || kept.Length > room.Most)
            {
                continue;
            }

            // Only the spacing that fits is turned into ticks.
            if (Fits(period, kept, in room, ref lineHeight))
            {
                return Label(period, kept, in room);
            }
        }

        return Label(period, starts[..1], in room);
    }

    /// <summary>Checks whether ticks at some dates leave room between their labels.</summary>
    /// <param name="period">What the ticks mark.</param>
    /// <param name="marks">The dates. There is at least one.</param>
    /// <param name="room">The space for labels.</param>
    /// <param name="lineHeight">The height of a line of the labels, which is not a number until it is measured.</param>
    /// <returns><see langword="true"/> when they fit.</returns>
    private bool Fits(TickPeriod period, ReadOnlySpan<TickStart> marks, in LabelRoom room, ref float lineHeight)
    {
        var space = (room.Length / marks.Length) - LabelGap;

        // An image stands in for every label, and a line of text is as tall as any other, so neither depends on the labels.
        if (room.Style.Image is { } image)
        {
            return (room.Vertical ? image.Height : image.Width) <= space;
        }

        if (room.Vertical)
        {
            if (float.IsNaN(lineHeight))
            {
                room.Style.ApplyToPaint(room.Paint);
                lineHeight = room.Paint.GetFontMetrics().LineHeight;
            }

            return lineHeight <= space;
        }

        // Labels of the same number of characters differ in width, so each is looked at. A spacing that
        // does not fit is usually ruled out by its first label.
        var previous = string.Empty;
        foreach (ref readonly var mark in marks)
        {
            var label = Named(period, in mark, in room);
            var width = label.Text == previous ? room.Measure(WithYear(label.Text, mark.Index)) : label.Width;
            if (!(width <= space))
            {
                return false;
            }

            previous = label.Text;
        }

        return true;
    }

    /// <summary>Makes a tick at each date.</summary>
    /// <param name="period">What the ticks mark.</param>
    /// <param name="marks">The dates.</param>
    /// <param name="room">The space for labels.</param>
    /// <returns>The ticks.</returns>
    private Tick[] Label(TickPeriod period, ReadOnlySpan<TickStart> marks, in LabelRoom room)
    {
        var ticks = new Tick[marks.Length];
        var previous = string.Empty;
        for (var at = 0; at < ticks.Length; at++)
        {
            ref readonly var mark = ref marks[at];
            var label = Named(period, in mark, in room).Text;

            // Gaps in the dates can put the same month of two years side by side, so the second one says its year.
            ticks[at] = Tick.Major(mark.Index, label == previous ? WithYear(label, mark.Index) : label);
            previous = label;
        }

        return ticks;
    }

    /// <summary>Gets the label of the tick at a date. It is made, and measured when its width counts, only the first time.</summary>
    /// <param name="period">What the tick marks.</param>
    /// <param name="mark">The date.</param>
    /// <param name="room">The space for labels.</param>
    /// <returns>The label and its width.</returns>
    private MeasuredLabel Named(TickPeriod period, in TickStart mark, in LabelRoom room)
    {
        if (period == TickPeriod.Day && !mark.NewMonth)
        {
            // A day of the month reads the same in every month.
            ref var day = ref _days[mark.Day];
            if (day.Text is null)
            {
                day = room.Measured(mark.Day.ToString());
            }

            return day;
        }

        var key = ((long)mark.Index << 1) | (period == TickPeriod.Year ? 1L : 0L);
        if (_names.TryGetValue(key, out var known))
        {
            return known;
        }

        var made = room.Measured(DateLabels.FormatGregorianPeriod(Dates[mark.Index], period == TickPeriod.Year ? "yyyy" : "MMM"));
        _names.Add(key, made);
        return made;
    }

    /// <summary>Adds the year to a label that reads the same as the one before it.</summary>
    /// <param name="label">The label.</param>
    /// <param name="index">The index of the date the label names.</param>
    /// <returns>The label with its year.</returns>
    private string WithYear(string label, int index) => $"{label} {DateLabels.FormatGregorianPeriod(Dates[index], "yyyy")}";

    /// <summary>A date that can have a tick, taken apart once.</summary>
    /// <param name="Index">The index of the date.</param>
    /// <param name="Year">The year of the date.</param>
    /// <param name="Month">The month of the date.</param>
    /// <param name="Day">The day of the month of the date.</param>
    /// <param name="NewMonth">Whether the date is in another month than the date before it.</param>
    private readonly record struct TickStart(int Index, int Year, int Month, int Day, bool NewMonth);

    /// <summary>What decides how wide and how tall a label is drawn.</summary>
    /// <param name="Font">The typeface given, or null when it is found by name.</param>
    /// <param name="FontName">The name of the font.</param>
    /// <param name="Bold">Whether the text is bold.</param>
    /// <param name="Italic">Whether the text is italic.</param>
    /// <param name="FontSize">The size of the text.</param>
    /// <param name="AntiAlias">Whether the edges of the text are smoothed.</param>
    /// <param name="Subpixel">Whether the text is placed between pixels.</param>
    /// <param name="Image">The image that stands in for every label, if any.</param>
    private readonly record struct LabelFace(
        SKTypeface? Font,
        string? FontName,
        bool Bold,
        bool Italic,
        float FontSize,
        bool AntiAlias,
        bool Subpixel,
        Image? Image)
    {
        /// <summary>Reads the face of a label style.</summary>
        /// <param name="style">The style.</param>
        /// <returns>The face.</returns>
        internal static LabelFace Of(LabelStyle style) =>
            new(style.Font, style.FontName, style.Bold, style.Italic, style.FontSize, style.AntiAliasText, style.SubpixelText, style.Image);
    }

    /// <summary>What the labels made so far depend on.</summary>
    /// <param name="Face">The face the labels are drawn in.</param>
    /// <param name="Culture">The culture that names the months, or null before anything is asked.</param>
    /// <param name="Vertical">Whether the labels are stacked rather than side by side.</param>
    private readonly record struct LabelKind(LabelFace Face, CultureInfo? Culture, bool Vertical);

    /// <summary>Everything the ticks depend on, apart from the dates.</summary>
    /// <param name="First">The first index in view.</param>
    /// <param name="Last">The last index in view.</param>
    /// <param name="Length">The length of the axis in pixels.</param>
    /// <param name="Most">The most ticks allowed.</param>
    /// <param name="Kind">The kind of label.</param>
    private readonly record struct TickRequest(int First, int Last, float Length, int Most, LabelKind Kind);

    /// <summary>A label and how wide it is drawn.</summary>
    /// <param name="Text">The label.</param>
    /// <param name="Width">The width in pixels, or zero when widths do not count.</param>
    private readonly record struct MeasuredLabel(string Text, float Width);

    /// <summary>The ticks picked the last time, and what they were picked for.</summary>
    /// <param name="Ticks">The ticks.</param>
    /// <param name="Asked">What was asked for.</param>
    /// <param name="LineHeight">The height of a line of the labels, which is not a number until it is measured.</param>
    private readonly record struct Picked(Tick[] Ticks, TickRequest Asked, float LineHeight)
    {
        /// <summary>Gets the state of a generator that has not been asked.</summary>
        internal static Picked None => new([], default, float.NaN);
    }

    /// <summary>The space along an axis for tick labels.</summary>
    /// <param name="Paint">The paint labels are measured with.</param>
    /// <param name="Style">The style of the labels.</param>
    /// <param name="Length">The length of the axis in pixels.</param>
    /// <param name="Most">The most ticks allowed.</param>
    /// <param name="Vertical">Whether the labels are stacked rather than side by side.</param>
    private readonly record struct LabelRoom(Paint Paint, LabelStyle Style, float Length, int Most, bool Vertical)
    {
        /// <summary>Measures how wide a label is drawn.</summary>
        /// <param name="text">The label.</param>
        /// <returns>The width in pixels.</returns>
        internal float Measure(string text)
        {
            Style.ApplyToPaint(Paint);
            return Math.Max(0, Paint.MeasureText(text).Width);
        }

        /// <summary>Pairs a label with its width, which is measured only when the widths decide how many labels fit.</summary>
        /// <param name="text">The label.</param>
        /// <returns>The label and its width.</returns>
        internal MeasuredLabel Measured(string text) => new(text, Vertical || Style.Image is not null ? 0 : Measure(text));
    }
}
