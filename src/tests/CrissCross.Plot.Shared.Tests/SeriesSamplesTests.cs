// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="SeriesSamples"/>.</summary>
public sealed class SeriesSamplesTests
{
    /// <summary>Where the largest of <see cref="Values"/> is.</summary>
    private const int LargestValueIndex = 3;

    /// <summary>Some positions out of order, with a repeat and a gap.</summary>
    private static readonly double[] Unordered = [3, double.NaN, 1, 3, 2];

    /// <summary>The values that match <see cref="Unordered"/>.</summary>
    private static readonly double[] Values = [30, 40, 10, 50, 20];

    /// <summary>The distinct positions of <see cref="Unordered"/>, in order.</summary>
    private static readonly double[] Ordered = [1, 2, 3];

    /// <summary>The first value given for each of <see cref="Ordered"/>.</summary>
    private static readonly double[] OrderedValues = [10, 20, 30];

    /// <summary>Verifies that the colors start with green and repeat.</summary>
    /// <param name="index">The series position.</param>
    /// <param name="expected">The color name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, "Green")]
    [Arguments(1, "Blue")]
    [Arguments(15, "Red")]
    [Arguments(16, "Green")]
    public async Task SeriesColor_GivesTheColorsInTurn(int index, string expected) =>
        await Assert.That(SeriesSamples.SeriesColor(index)).IsEqualTo(expected);

    /// <summary>Verifies how many points are beyond a limit.</summary>
    /// <param name="count">The points held.</param>
    /// <param name="limit">The limit.</param>
    /// <param name="expected">The number to remove.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(5, 3, 2)]
    [Arguments(3, 5, 0)]
    [Arguments(5, 0, 5)]
    [Arguments(5, -1, 5)]
    public async Task ExcessCount_CountsThePointsBeyondTheLimit(int count, int limit, int expected) =>
        await Assert.That(SeriesSamples.ExcessCount(count, limit)).IsEqualTo(expected);

    /// <summary>Verifies which points a limit keeps.</summary>
    /// <param name="limit">The limit, or null for none.</param>
    /// <param name="keepsOldest">Whether the oldest are kept.</param>
    /// <param name="first">The X value of the first point left.</param>
    /// <param name="count">The number of points left.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, false, 1D, 3)]
    [Arguments(0, false, 1D, 3)]
    [Arguments(-1, false, 1D, 3)]
    [Arguments(5, false, 1D, 3)]
    [Arguments(2, false, 2D, 2)]
    [Arguments(2, true, 1D, 2)]
    public async Task TrimSeries_KeepsToAPositiveLimit(int? limit, bool keepsOldest, double first, int count)
    {
        List<Coordinates> points = [new(Ordered[0], 0), new(Ordered[1], 0), new(Ordered[^1], 0)];

        SeriesSamples.TrimSeries(points, limit, keepsOldest);

        await Assert.That(points.Count).IsEqualTo(count);
        await Assert.That(points[0].X).IsEqualTo(first);
    }

    /// <summary>Verifies that the nearest point is found, and the first of two equally near ones.</summary>
    /// <param name="x">The position.</param>
    /// <param name="expected">The X value of the point found.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D, 1D)]
    [Arguments(2.2, 2D)]
    [Arguments(2.5, 2D)]
    [Arguments(9D, 3D)]
    public async Task FindClosestByX_FindsTheNearestPoint(double x, double expected)
    {
        Coordinates[] points = [new(Ordered[0], 0), new(Ordered[1], 0), new(Ordered[^1], 0)];

        await Assert.That(SeriesSamples.FindClosestByX(points, x).X).IsEqualTo(expected);
    }

    /// <summary>Verifies that every number is collected when nothing is plotted, sorted and once each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollectNew_WithNothingPlotted_CollectsEveryPosition()
    {
        List<double> positions = [0];
        List<double> values = [0];

        SeriesSamples.CollectNew(Values, Unordered, null, positions, values);

        await Assert.That(positions.SequenceEqual(Ordered)).IsTrue();
        await Assert.That(values.SequenceEqual(OrderedValues)).IsTrue();
    }

    /// <summary>Verifies that positions at or before the newest plotted one are left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollectNew_LeavesOutPlottedPositions()
    {
        List<double> positions = [];
        List<double> values = [];

        SeriesSamples.CollectNew(Values, Unordered, Ordered[1], positions, values);

        await Assert.That(positions.Count).IsEqualTo(1);
        await Assert.That(positions[0]).IsEqualTo(Ordered[^1]);
        await Assert.That(values[0]).IsEqualTo(OrderedValues[^1]);
    }

    /// <summary>Verifies that both lists are sorted together and ties keep their order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortByPosition_MovesEachValueWithItsPosition()
    {
        List<double> positions = [Ordered[^1], Ordered[0], Ordered[^1]];
        List<double> values = [Values[0], Values[1], Values[^1]];

        SeriesSamples.SortByPosition(positions, values);

        await Assert.That(positions.SequenceEqual([Ordered[0], Ordered[^1], Ordered[^1]])).IsTrue();
        await Assert.That(values.SequenceEqual([Values[1], Values[0], Values[^1]])).IsTrue();
    }

    /// <summary>Verifies that only the first of a run of equal positions is kept, and that empty lists stay empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveRepeats_KeepsTheFirstOfARun()
    {
        List<double> positions = [Ordered[0], Ordered[0], Ordered[1]];
        List<double> values = [Values[0], Values[1], Values[^1]];
        List<double> none = [];

        SeriesSamples.RemoveRepeats(positions, values);
        SeriesSamples.RemoveRepeats(none, []);

        await Assert.That(positions.SequenceEqual([Ordered[0], Ordered[1]])).IsTrue();
        await Assert.That(values.SequenceEqual([Values[0], Values[^1]])).IsTrue();
        await Assert.That(none.Count).IsEqualTo(0);
    }

    /// <summary>Verifies the smallest and largest values are found wherever they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinMax_FindsBothEnds()
    {
        var (min, max) = SeriesSamples.MinMax(Values);

        await Assert.That(min).IsEqualTo(OrderedValues[0]);
        await Assert.That(max).IsEqualTo(Values[LargestValueIndex]);
    }

    /// <summary>Verifies missing values are passed over wherever they are, in every kind of list.</summary>
    /// <param name="source">The values, from 1 to 3 with a gap.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(new[] { 3, double.NaN, 1, 3, 2 })]
    [Arguments(new[] { 2, 1, double.NaN, 3 })]
    [Arguments(new[] { double.NaN, 2, 1, 3 })]
    [Arguments(new[] { double.NaN, double.NaN, 3, 1 })]
    public async Task MinMax_PassesOverMissingValues(double[] source)
    {
        SortedList<int, double> sorted = [];
        foreach (var value in source)
        {
            sorted.Add(sorted.Count, value);
        }

        // An array, a view of an array and the values of a sorted list are each read in a different way.
        foreach (var values in new[] { source, new ArraySegment<double>(source), sorted.Values })
        {
            var (min, max) = SeriesSamples.MinMax(values);

            await Assert.That(min).IsEqualTo(Ordered[0]);
            await Assert.That(max).IsEqualTo(Ordered[^1]);
        }
    }

    /// <summary>Verifies there is no smallest or largest value when every value is missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinMax_OfOnlyMissingValues_IsMissing()
    {
        var (min, max) = SeriesSamples.MinMax([double.NaN, double.NaN]);

        await Assert.That(min).IsNaN();
        await Assert.That(max).IsNaN();
    }

    /// <summary>Verifies that the newest values are copied, into a new buffer only when the old one is too small.</summary>
    /// <param name="capacity">The most values to copy.</param>
    /// <param name="size">The length of the buffer.</param>
    /// <param name="count">The number copied.</param>
    /// <param name="replaced">Whether a new buffer is made.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(2, 4, 2, false)]
    [Arguments(9, 8, 5, false)]
    [Arguments(3, 1, 3, true)]
    public async Task CopyNewest_CopiesTheNewestValues(int capacity, int size, int count, bool replaced)
    {
        var buffer = new double[size];
        var original = buffer;

        var copied = SeriesSamples.CopyNewest(Values, capacity, ref buffer);

        await Assert.That(copied).IsEqualTo(count);
        await Assert.That(ReferenceEquals(buffer, original)).IsEqualTo(!replaced);
        await Assert.That(buffer[count - 1]).IsEqualTo(Values[^1]);
        await Assert.That(buffer[0]).IsEqualTo(Values[^count]);
    }

    /// <summary>Verifies the label of a point on a numeric axis and on a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PointerLabel_ShowsTheYValueAboveTheXValue()
    {
        var point = new Coordinates(Ordered[0], Ordered[1]);
        var up = point.Y.ToString("0.##", CultureInfo.CurrentCulture);

        var numeric = SeriesSamples.PointerLabel(point, null);
        var dated = SeriesSamples.PointerLabel(point, "G");

        await Assert.That(numeric).IsEqualTo($"{up}\n{point.X.ToString("0.##", CultureInfo.CurrentCulture)}");
        await Assert.That(dated).IsEqualTo($"{up}\n{AxisDates.ToText(point.X, "G")}");
    }

    /// <summary>Verifies the items that the second list lacks are returned in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Removed_GivesTheItemsNotKept()
    {
        var removed = SeriesSamples.Removed(Ordered, [Ordered[1]]);

        await Assert.That(removed.SequenceEqual([Ordered[0], Ordered[^1]])).IsTrue();
    }
}
