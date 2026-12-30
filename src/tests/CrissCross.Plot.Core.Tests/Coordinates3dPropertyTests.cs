// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.OptionCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coordinates3d</c>.</summary>
public sealed partial class Coordinates3dPropertyTests
{
    /// <summary>Checks points in two and three dimensions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Points_MeasureAndMove()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n => CoordinateMathCases.Flat(n.First, n.Second, n.Third, n.Fourth)
            && CoordinateMathCases.Solid(n.First, n.Second, n.Third, n.Fourth));

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Coordinates.Zero).IsEqualTo(Coordinates.Origin);
        await Assert.That(Coordinates.Infinity.AreReal).IsFalse();
        await Assert.That(Coordinates.NaN.AreReal).IsFalse();
        await Assert.That(Coordinates3d.Infinity.AreReal).IsFalse();
        await Assert.That(Coordinates3d.NaN.AreReal).IsFalse();
        await Assert.That(Coordinates3d.Origin.AreReal).IsTrue();
        await Assert.That(static () => Coordinates.Zip([1], [])).Throws<ArgumentException>();
    }

    /// <summary>Checks the short forms use a step of one and ten contours.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortForms_UseTheUsualNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, OptionCases.Most], static size =>
        {
            using var plot = new Plot();
            var range = Generate.Range(0, size);
            Coordinates3d[] corners = [new(0, 0, 0), new(size, 0, size), new(0, size, size)];
            Coordinates3d[][] rows = [[new(0, 0, 0), new(1, 0, size)], [new(0, 1, size), new(1, 1, 0)]];
            var scattered = plot.Add.ContourLines(corners);
            var gridded = plot.Add.ContourLines(new RectangularGrid<Coordinates3d>(rows));
            var counted = plot.Add.ContourLines(new RectangularGrid<Coordinates3d>(rows), size);
            return range.Length == size + 1 && range[^1].CompareTo(size) == 0 && scattered.ContourLineCount == UsualContours && gridded.ContourLineCount == UsualContours
                && counted.ContourLineCount == size;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
