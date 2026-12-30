// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Markers</c>.</summary>
public sealed class MarkersTests
{
    /// <summary>Checks each marker shape is drawn in its color round its place, and larger when asked.</summary>
    /// <param name="shape">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnStyleCases), nameof(DrawnStyleCases.Shapes))]
    public async Task Markers_AreDrawnRoundTheirPlace(MarkerShape shape)
    {
        using var small = Picture.Blank();
        using var large = Picture.Blank();
        small.Add.Marker(0, 0, shape, DrawnStyleCases.Small, DrawnStyleCases.Ink).MarkerStyle.LineWidth = DrawnStyleCases.Thick;
        large.Add.Marker(0, 0, shape, DrawnStyleCases.Large, DrawnStyleCases.Ink).MarkerStyle.LineWidth = DrawnStyleCases.Thick;
        var first = Picture.Of(small).Find(DrawnStyleCases.Ink);
        var second = Picture.Of(large).Find(DrawnStyleCases.Ink);
        const int middle = Picture.Side / 2;
        await Assert.That(first.First).IsGreaterThan(0);
        await Assert.That(second.First).IsGreaterThan(first.First);
        await Assert.That(second.Second).IsGreaterThanOrEqualTo(middle - (int)DrawnStyleCases.Large);
        await Assert.That(second.Third).IsLessThanOrEqualTo(middle + (int)DrawnStyleCases.Large);
        await Assert.That(second.Fourth).IsGreaterThanOrEqualTo(middle - (int)DrawnStyleCases.Large);
        await Assert.That(second.Fifth).IsLessThanOrEqualTo(middle + (int)DrawnStyleCases.Large);
    }

    /// <summary>Checks markers have the default size unless one is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_ShortFormsFillInTheSize()
    {
        using var plot = new Plot();
        Coordinates[] points = [new(1, SharedShortFormCases.Value), new(SharedShortFormCases.Value, Higher)];
        List<Coordinates> listed = [.. points];
        List<double> xs = [.. SharedShortFormCases.SampleValues];
        const MarkerShape shape = MarkerShape.FilledDiamond;

        Marker[] single =
        [
            plot.Add.Marker(SharedShortFormCases.Value, Higher, shape, SharedShortFormCases.Pixels),
            plot.Add.Marker(new(SharedShortFormCases.Value, Higher), shape, SharedShortFormCases.Pixels),
        ];
        var plain = plot.Add.Marker(new(SharedShortFormCases.Value, Higher), shape);
        Plottables.Markers[] sized =
        [
            plot.Add.Markers(SharedShortFormCases.SampleValues, SharedShortFormCases.SampleValues, shape, SharedShortFormCases.Pixels),
            plot.Add.Markers(listed, shape, SharedShortFormCases.Pixels),
            plot.Add.Markers<double, double>(SharedShortFormCases.SampleValues, SharedShortFormCases.SampleValues, shape, SharedShortFormCases.Pixels),
            plot.Add.Markers(xs, xs, shape, SharedShortFormCases.Pixels),
        ];
        Plottables.Markers[] unsized =
        [
            plot.Add.Markers(SharedShortFormCases.SampleValues, SharedShortFormCases.SampleValues, shape),
            plot.Add.Markers(points, shape),
            plot.Add.Markers(listed, shape),
            plot.Add.Markers<double, double>(SharedShortFormCases.SampleValues, SharedShortFormCases.SampleValues, shape),
            plot.Add.Markers(xs, xs, shape),
        ];

        await Assert.That(Array.TrueForAll(single, static m => Exactly.Same(m.MarkerStyle.Size, SharedShortFormCases.Pixels))).IsTrue();
        await Assert.That(plain.MarkerStyle.Size).IsEqualTo(SharedShortFormCases.MarkerSize);
        await Assert.That(plain.MarkerStyle.Shape).IsEqualTo(shape);
        await Assert.That(Array.TrueForAll(sized, static m => Exactly.Same(m.MarkerStyle.Size, SharedShortFormCases.Pixels))).IsTrue();
        await Assert.That(Array.TrueForAll(unsized, static m => Exactly.Same(m.MarkerStyle.Size, SharedShortFormCases.MarkerSize))).IsTrue();
    }
}
