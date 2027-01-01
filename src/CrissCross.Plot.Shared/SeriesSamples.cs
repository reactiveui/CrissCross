// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Compat;
using CrissCross.Plot;
using CrissCross.Plot.DataSources;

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

/// <summary>Calculations on the samples of a chart series.</summary>
internal static class SeriesSamples
{
    /// <summary>The colors given to series in turn.</summary>
    private static readonly string[] Palette =
    [
        "Green",
        "Blue",
        "Yellow",
        "Magenta",
        "Cyan",
        "Orange",
        "Purple",
        "White",
        "Gold",
        "Crimson",
        "DeepPink",
        "DodgerBlue",
        "GreenYellow",
        "BlueViolet",
        "Gray",
        "Red",
    ];

    /// <summary>Gets the color name for the series at a position in the chart.</summary>
    /// <param name="index">The number of series already on the chart. It must not be negative.</param>
    /// <returns>The color name. The names repeat after the last one.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string SeriesColor(int index) => Palette[index % Palette.Length];

    /// <summary>Gets how many of the oldest points to remove so that a series keeps to its limit.</summary>
    /// <param name="count">The number of points held.</param>
    /// <param name="limit">The most points to keep. A negative limit keeps none.</param>
    /// <returns>The number of points to remove.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static int ExcessCount(int count, int limit) => Math.Max(0, count - Math.Max(0, limit));

    /// <summary>Removes the points beyond a series limit.</summary>
    /// <param name="points">The points, oldest first.</param>
    /// <param name="limit">The largest number of points to keep. <see langword="null"/> or less than one keeps them all.</param>
    /// <param name="keepsOldest">Whether to keep the oldest points rather than the newest.</param>
    internal static void TrimSeries(List<Coordinates> points, int? limit, bool keepsOldest)
    {
        if (limit is not > 0)
        {
            return;
        }

        var excess = ExcessCount(points.Count, limit.Value);
        points.RemoveRange(keepsOldest ? points.Count - excess : 0, excess);
    }

    /// <summary>Finds the point whose X value is closest to a position. The first of equally close points wins.</summary>
    /// <param name="points">The points. There must be at least one.</param>
    /// <param name="x">The position.</param>
    /// <returns>The closest point.</returns>
    internal static Coordinates FindClosestByX(IReadOnlyList<Coordinates> points, double x)
    {
        var closest = points[0];
        var minimum = Math.Abs(closest.X - x);

        for (var i = 1; i < points.Count; i++)
        {
            var distance = Math.Abs(points[i].X - x);
            if (!(distance < minimum))
            {
                continue;
            }

            minimum = distance;
            closest = points[i];
        }

        return closest;
    }

    /// <summary>
    /// Collects the points of a batch that come after the newest plotted one, sorted by position, with each position once.
    /// Positions that are not numbers are left out, and the first value given for a repeated position wins.
    /// </summary>
    /// <param name="values">The Y values, matched to the positions by index.</param>
    /// <param name="positions">The X positions.</param>
    /// <param name="newest">The position of the newest plotted point, or null when nothing is plotted.</param>
    /// <param name="newPositions">Receives the new positions. It is emptied first.</param>
    /// <param name="newValues">Receives the values of the new positions. It is emptied first.</param>
    internal static void CollectNew(IList<double> values, double[] positions, double? newest, List<double> newPositions, List<double> newValues)
    {
        newPositions.Clear();
        newValues.Clear();

        for (var i = 0; i < positions.Length; i++)
        {
            var position = positions[i];
            if (double.IsNaN(position) || position <= newest)
            {
                continue;
            }

            newPositions.Add(position);
            newValues.Add(values[i]);
        }

        SortByPosition(newPositions, newValues);
        RemoveRepeats(newPositions, newValues);
    }

    /// <summary>
    /// Collects the points of a bound batch that come after the newest plotted one, sorted by their place on the chart, with each place once.
    /// Positions that have no place are left out, and the first value given for a repeated place wins.
    /// </summary>
    /// <param name="values">The Y values, matched to the positions by index.</param>
    /// <param name="positions">The source X values.</param>
    /// <param name="isTicks">Whether the X values are tick values, which are placed as dates.</param>
    /// <param name="newest">The place of the newest plotted point, or null when nothing is plotted.</param>
    /// <param name="newPositions">Receives the new places. It is emptied first.</param>
    /// <param name="newValues">Receives the values of the new places. It is emptied first.</param>
    internal static void CollectNew(
        IReadOnlyList<double> values,
        IReadOnlyList<double> positions,
        bool isTicks,
        double? newest,
        List<double> newPositions,
        List<double> newValues)
    {
        newPositions.Clear();
        newValues.Clear();

        for (var i = 0; i < positions.Count; i++)
        {
            var position = isTicks ? ClockTicks.ToAxisPosition(positions[i]) : positions[i];
            if (double.IsNaN(position) || position <= newest)
            {
                continue;
            }

            newPositions.Add(position);
            newValues.Add(values[i]);
        }

        SortByPosition(newPositions, newValues);
        RemoveRepeats(newPositions, newValues);
    }

    /// <summary>Makes a list hold one bar for each point. Bars that are already there move to their new places.</summary>
    /// <param name="bars">The bars.</param>
    /// <param name="points">The points: where each bar stands and the value it shows.</param>
    internal static void PlaceBars(List<Bar> bars, List<Coordinates> points)
    {
        bars.RemoveRange(0, ExcessCount(bars.Count, points.Count));
        for (var i = 0; i < points.Count; i++)
        {
            if (i == bars.Count)
            {
                bars.Add(new());
            }

            var bar = bars[i];
            bar.Position = points[i].X;
            bar.Value = points[i].Y;
        }
    }

    /// <summary>Makes a list hold the newest kept points of a series. Points that the list already holds stay where they are.</summary>
    /// <param name="shown">The list, which holds the points shown before.</param>
    /// <param name="x">The kept X values, oldest first.</param>
    /// <param name="y">The kept Y values, one for each X value.</param>
    /// <param name="count">The number of points to show. It is not more than the number kept.</param>
    /// <param name="added">The number of kept points that are newer than the ones shown before.</param>
    /// <param name="isTicks">Whether the X values are tick values, which are placed as dates.</param>
    internal static void ShowNewest(List<Coordinates> shown, List<double> x, List<double> y, int count, int added, bool isTicks)
    {
        var held = count - added;
        if (held < 0 || held > shown.Count)
        {
            held = 0;
        }

        shown.RemoveRange(0, shown.Count - held);
        for (var i = x.Count - count + held; i < x.Count; i++)
        {
            shown.Add(new(isTicks ? ClockTicks.ToAxisPosition(x[i]) : x[i], y[i]));
        }
    }

    /// <summary>Sorts two matched lists by position. It is fast for lists that are already nearly in order.</summary>
    /// <param name="positions">The X positions.</param>
    /// <param name="values">The Y values, matched to the positions by index.</param>
    internal static void SortByPosition(List<double> positions, List<double> values)
    {
        for (var i = 1; i < positions.Count; i++)
        {
            var position = positions[i];
            var value = values[i];
            var j = i - 1;

            while (j >= 0 && positions[j] > position)
            {
                positions[j + 1] = positions[j];
                values[j + 1] = values[j];
                j--;
            }

            positions[j + 1] = position;
            values[j + 1] = value;
        }
    }

    /// <summary>Keeps the first of each run of equal positions, with its value.</summary>
    /// <param name="positions">The X positions, sorted.</param>
    /// <param name="values">The Y values, matched to the positions by index.</param>
    internal static void RemoveRepeats(List<double> positions, List<double> values)
    {
        if (positions.Count == 0)
        {
            return;
        }

        var kept = 1;
        for (var i = 1; i < positions.Count; i++)
        {
            if (positions[i].CompareTo(positions[kept - 1]) == 0)
            {
                continue;
            }

            positions[kept] = positions[i];
            values[kept] = values[i];
            kept++;
        }

        positions.RemoveRange(kept, positions.Count - kept);
        values.RemoveRange(kept, values.Count - kept);
    }

    /// <summary>Gets the smallest and largest of some values, passing over NaN.</summary>
    /// <param name="values">The values. There must be at least one.</param>
    /// <returns>The smallest and largest values, or NaN for both when every value is NaN.</returns>
    internal static ValueRange MinMax(IList<double> values)
    {
        if (values is IReadOnlyList<double> list && ListSpans.TryGetSpan(list, out var held) && NumberRanges.Of(held) is { Min: not double.NaN } range)
        {
            return new(range.Min, range.Max);
        }

        var min = values[0];
        var max = values[0];

        for (var i = 1; i < values.Count; i++)
        {
            var value = values[i];
            if (value < min || double.IsNaN(min))
            {
                min = value;
            }

            if (value > max || double.IsNaN(max))
            {
                max = value;
            }
        }

        return new(min, max);
    }

    /// <summary>Copies the newest values to the start of a buffer.</summary>
    /// <param name="source">The values, oldest first.</param>
    /// <param name="capacity">The most values to copy.</param>
    /// <param name="buffer">The buffer. A larger one replaces it if it is too small.</param>
    /// <returns>The number of values copied.</returns>
    internal static int CopyNewest(IList<double> source, int capacity, ref double[] buffer)
    {
        var count = Math.Min(source.Count, capacity);
        if (buffer.Length < count)
        {
            buffer = new double[count];
        }

        var first = source.Count - count;
        for (var i = 0; i < count; i++)
        {
            buffer[i] = source[first + i];
        }

        return count;
    }

    /// <summary>Gets the label that shows the point under the pointer: the Y value above the X value.</summary>
    /// <param name="point">The point.</param>
    /// <param name="dateFormat">The format of the X value on a date and time axis, or null on a numeric axis.</param>
    /// <returns>The label text in the current culture.</returns>
    internal static string PointerLabel(Coordinates point, string? dateFormat) =>
        dateFormat is null
            ? $"{point.Y:0.##}\n{point.X:0.##}"
            : $"{point.Y:0.##}\n{AxisDates.ToText(point.X, dateFormat)}";

    /// <summary>Gets the items of one list that are not in another.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="current">The items to check.</param>
    /// <param name="next">The items to leave out.</param>
    /// <returns>The items of <paramref name="current"/> that <paramref name="next"/> does not contain.</returns>
    internal static List<T> Removed<T>(IEnumerable<T> current, ICollection<T> next)
    {
        List<T> removed = [];
        foreach (var item in current)
        {
            if (!next.Contains(item))
            {
                removed.Add(item);
            }
        }

        return removed;
    }
}
