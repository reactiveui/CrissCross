// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks moving items to generated places.</summary>
public sealed class PlottablePositionsPropertyTests
{
    /// <summary>The values of the data that a scatter holds.</summary>
    private static readonly double[] _values = [0, 1];

    /// <summary>Verifies an item reads back the place that it was moved to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_AnyItem_ReadsWhereItWasMoved()
    {
        var coordinate = Gen.Int[-1000, 1000];
        var inputs = Gen.Select(Gen.Int[0, 1 + 1 + 1], coordinate, coordinate, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (kind, x, y) = input;
            using var plot = new Plot();
            IPlottable item = kind switch
            {
                0 => plot.Add.Marker(0, 0),
                1 => plot.Add.Text("a", 0, 0),
                1 + 1 => plot.Add.Ellipse(Coordinates.Origin, 1, 1),
                _ => plot.Add.Scatter(_values, _values),
            };
            var accessors = PlottablePositions.Find(item)!.Value;
            Coordinates place = new(x, y);

            accessors.Set(place);

            return accessors.Get() == place;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
