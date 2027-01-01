// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Properties of the calculations on series samples, each against a plain model.</summary>
public sealed class SeriesSamplesPropertyTests
{
    /// <summary>The number of colors before they repeat.</summary>
    private const int PaletteSize = 16;

    /// <summary>The largest index, position or list length tried.</summary>
    private const int Largest = 40;

    /// <summary>Positions drawn from a small range, so that equal ones are common.</summary>
    private static readonly Gen<double> Position = Gen.Int[0, Largest].Select(static i => (double)i);

    /// <summary>Some positions, possibly none.</summary>
    private static readonly Gen<double[]> Positions = Position.Array[0, Largest];

    /// <summary>Verifies the colors repeat every sixteen series and each one can be seen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesColor_RepeatsAndIsVisible()
    {
        Gen.Int[0, Largest].Sample(static index =>
            string.Equals(SeriesSamples.SeriesColor(index), SeriesSamples.SeriesColor(index + PaletteSize), StringComparison.Ordinal)
            && ColorNames.Resolve(SeriesSamples.SeriesColor(index)).A == byte.MaxValue);
        var distinct = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < PaletteSize; i++)
        {
            _ = distinct.Add(SeriesSamples.SeriesColor(i));
        }

        await Assert.That(distinct.Count).IsEqualTo(PaletteSize);
    }

    /// <summary>Verifies removing the excess leaves no more than the limit, and never removes more than is held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExcessCount_KeepsToTheLimit()
    {
        Gen.Select(Gen.Int[0, Largest], Gen.Int[-Largest, Largest], Drawn.Of).Sample(static (count, limit) =>
        {
            var kept = count - SeriesSamples.ExcessCount(count, limit);
            return kept == Math.Min(count, Math.Max(0, limit));
        });
        await Assert.That(SeriesSamples.ExcessCount(1, int.MinValue)).IsEqualTo(1);
    }

    /// <summary>Verifies the closest point is the first of those nearest to the position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindClosestByX_GivesTheFirstNearestPoint()
    {
        Gen.Select(Position.Array[1, Largest], Position, Drawn.Of).Sample(static (xs, target) =>
        {
            var points = new Coordinates[xs.Length];
            var best = 0;
            for (var i = 0; i < xs.Length; i++)
            {
                points[i] = new(xs[i], i);
                best = Math.Abs(xs[i] - target) < Math.Abs(xs[best] - target) ? i : best;
            }

            return SeriesSamples.FindClosestByX(points, target) == points[best];
        });
        await Assert.That(SeriesSamples.FindClosestByX([new(1, Largest)], 0).Y).IsEqualTo((double)Largest);
    }

    /// <summary>Verifies only the positions after the newest plotted one are collected, sorted, once each, with their first value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollectNew_KeepsFirstSightingsAfterTheNewest()
    {
        var positionsAndGaps = Gen.OneOf(Position, Gen.Const(double.NaN), Gen.Const(double.NegativeInfinity)).Array[0, Largest];
        Gen.Select(positionsAndGaps, Gen.Bool, Position, Drawn.Of).Sample(static (positions, plotted, last) =>
        {
            double? newest = plotted ? last : null;
            var values = new double[positions.Length];
            var model = new SortedDictionary<double, double>();
            for (var i = 0; i < positions.Length; i++)
            {
                values[i] = i;
                if (!double.IsNaN(positions[i]) && (!plotted || positions[i] > last))
                {
                    _ = model.TryAdd(positions[i], i);
                }
            }

            List<double> newPositions = [-1];
            List<double> newValues = [-1];
            SeriesSamples.CollectNew(values, positions, newest, newPositions, newValues);

            return Same(newPositions, [.. model.Keys]) && Same(newValues, [.. model.Values]);
        });
        await Assert.That(static () => SeriesSamples.CollectNew([], [1], null, [], [])).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Verifies a bound batch is collected as its converted copy would be, for numbers and for tick values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollectNew_OfABoundBatch_MatchesItsConvertedCopy()
    {
        Gen.Select(Positions, Gen.Bool, Gen.Bool, Position, Drawn.Of).Sample(static (source, isTicks, plotted, last) =>
        {
            var first = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Local).Ticks;
            var positions = Array.ConvertAll(source, position => isTicks ? first + (position * TimeSpan.TicksPerDay) : position);
            var places = Array.ConvertAll(positions, position => isTicks ? ClockTicks.ToAxisPosition(position) : position);
            double? newest = plotted && places.Length > 0 ? places[0] : last;

            List<double> newPlaces = [-1];
            List<double> newValues = [-1];
            SeriesSamples.CollectNew(source, positions, isTicks, newest, newPlaces, newValues);
            List<double> expectedPlaces = [];
            List<double> expectedValues = [];
            SeriesSamples.CollectNew(source, places, newest, expectedPlaces, expectedValues);

            return Same(newPlaces, expectedPlaces) && Same(newValues, expectedValues);
        });
        List<double> left = [];
        SeriesSamples.CollectNew([1], [double.NaN], isTicks: false, null, left, []);

        await Assert.That(left.Count).IsEqualTo(0);
    }

    /// <summary>Verifies the list shows the newest kept points after any run of additions and limits, wherever it stood before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowNewest_FollowsTheKeptPoints()
    {
        Gen.Select(Gen.Int[0, Largest], Gen.Int[0, Largest], Drawn.Of).Array[1, PaletteSize].Sample(static steps =>
        {
            List<Coordinates> shown = [];
            List<double> x = [];
            List<double> y = [];
            foreach (var (added, limit) in steps)
            {
                for (var i = 0; i < added; i++)
                {
                    x.Add(x.Count);
                    y.Add(-x.Count);
                }

                var count = Math.Min(x.Count, limit);
                SeriesSamples.ShowNewest(shown, x, y, count, added, isTicks: false);
                if (!IsTail(shown, x, y, count))
                {
                    return false;
                }
            }

            return true;
        });
        List<Coordinates> dates = [];
        SeriesSamples.ShowNewest(dates, [double.NaN], [1], 1, 1, isTicks: true);

        await Assert.That(double.IsNaN(dates[0].X)).IsTrue();
    }

    /// <summary>Verifies there is one bar for each point, at its place, and that bars are used again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceBars_GivesEachPointOneBar()
    {
        Positions.Array[1, PaletteSize].Sample(static batches =>
        {
            List<Bar> bars = [];
            foreach (var batch in batches)
            {
                var points = new List<Coordinates>(batch.Length);
                foreach (var position in batch)
                {
                    points.Add(new(position, -position));
                }

                HashSet<Bar> earlier = [.. bars];
                SeriesSamples.PlaceBars(bars, points);
                var reused = bars.FindAll(earlier.Contains).Count;
                if (bars.Count != points.Count
                    || reused != Math.Min(earlier.Count, points.Count)
                    || !points.TrueForAll(point => bars.Exists(bar => point == new Coordinates(bar.Position, bar.Value))))
                {
                    return false;
                }
            }

            return true;
        });
        List<Bar> none = [new()];
        SeriesSamples.PlaceBars(none, []);

        await Assert.That(none.Count).IsEqualTo(0);
    }

    /// <summary>Verifies sorting orders the positions, keeps each value with its position and keeps ties in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortByPosition_IsAStableSortOfPairs()
    {
        Positions.Sample(static source =>
        {
            var positions = new List<double>(source);
            var values = new List<double>(source.Length);
            for (var i = 0; i < source.Length; i++)
            {
                values.Add(i);
            }

            SeriesSamples.SortByPosition(positions, values);
            for (var i = 0; i < source.Length; i++)
            {
                if (source[(int)values[i]].CompareTo(positions[i]) != 0)
                {
                    return false;
                }

                if (i > 0 && (positions[i] < positions[i - 1] || (positions[i].CompareTo(positions[i - 1]) == 0 && values[i] < values[i - 1])))
                {
                    return false;
                }
            }

            return positions.Count == source.Length;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies each sorted position is kept once, with the value that came first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveRepeats_KeepsTheFirstOfEachPosition()
    {
        Positions.Sample(static source =>
        {
            Array.Sort(source);
            var positions = new List<double>(source);
            var values = new List<double>(source.Length);
            var model = new SortedDictionary<double, double>();
            for (var i = 0; i < source.Length; i++)
            {
                values.Add(i);
                _ = model.TryAdd(source[i], i);
            }

            SeriesSamples.RemoveRepeats(positions, values);
            return Same(positions, [.. model.Keys]) && Same(values, [.. model.Values]);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the smallest and largest values are found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinMax_AgreesWithSorting()
    {
        Position.Array[1, Largest].Sample(static source =>
        {
            var (min, max) = SeriesSamples.MinMax(source);
            var sorted = (double[])source.Clone();
            Array.Sort(sorted);
            return min.CompareTo(sorted[0]) == 0 && max.CompareTo(sorted[^1]) == 0;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the newest values are copied in order, growing the buffer only when it is too small.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyNewest_CopiesTheTail()
    {
        Gen.Select(Positions, Gen.Int[0, Largest], Gen.Int[0, Largest], Drawn.Of).Sample(static (source, capacity, size) =>
        {
            var buffer = new double[size];
            var original = buffer;
            var count = SeriesSamples.CopyNewest(source, capacity, ref buffer);
            var matched = count == Math.Min(source.Length, capacity) && ReferenceEquals(buffer, original) == (size >= count);
            for (var i = 0; matched && i < count; i++)
            {
                matched = buffer[i].CompareTo(source[source.Length - count + i]) == 0;
            }

            return matched;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the label shows the Y value above the X value, as a number or as a date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerLabel_ShowsBothValues()
    {
        Gen.Select(Position, Position, Drawn.Of).Sample(static (x, y) =>
        {
            var first = y.ToString("0.##", CultureInfo.CurrentCulture);
            var numeric = SeriesSamples.PointerLabel(new(x, y), null);
            var dated = SeriesSamples.PointerLabel(new(x, y), "G");
            return string.Equals(numeric, $"{first}\n{x.ToString("0.##", CultureInfo.CurrentCulture)}", StringComparison.Ordinal)
                && string.Equals(dated, $"{first}\n{AxisDates.ToText(x, "G")}", StringComparison.Ordinal);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the removed items are those of the first list that the second lacks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Removed_IsTheDifference()
    {
        Gen.Select(Positions, Positions, Drawn.Of).Sample(static (current, next) =>
        {
            var keep = new HashSet<double>(next);
            var expected = new List<double>();
            foreach (var item in current)
            {
                if (!keep.Contains(item))
                {
                    expected.Add(item);
                }
            }

            return Same(SeriesSamples.Removed(current, next), expected);
        });
        await Task.CompletedTask;
    }

    /// <summary>Compares two lists item by item.</summary>
    /// <param name="actual">The list found.</param>
    /// <param name="expected">The list wanted.</param>
    /// <returns>Whether they hold the same values in the same order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Same(List<double> actual, List<double> expected) =>
        CollectionsMarshal.AsSpan(actual).SequenceEqual(CollectionsMarshal.AsSpan(expected));

    /// <summary>Tells whether a list holds the newest points of a series.</summary>
    /// <param name="shown">The list.</param>
    /// <param name="x">The X values, oldest first.</param>
    /// <param name="y">The Y values, oldest first.</param>
    /// <param name="count">The number of points it must hold.</param>
    /// <returns>Whether it holds those points in order.</returns>
    private static bool IsTail(List<Coordinates> shown, List<double> x, List<double> y, int count)
    {
        for (var i = 0; i < shown.Count; i++)
        {
            if (shown[i] != new Coordinates(x[x.Count - count + i], y[y.Count - count + i]))
            {
                return false;
            }
        }

        return shown.Count == count;
    }
}
