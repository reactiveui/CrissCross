// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PlottableAdder</c>.</summary>
public sealed partial class PlottableAdderPropertyTests
{
    /// <summary>Checks each added item is listed with what it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SectorsCrosshairStreamerAndSignal_AreAddedAsAsked()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 20], Gen.Int[1, 20], Gen.Int[0, FullTurn], static (a, b, c) => new AddCase(a, b, c)), static input =>
        {
            using var plot = new Plot();
            var center = new Coordinates(input.Size, input.Count);
            var outer = new EllipseRadii(input.Size + input.Count, input.Size + input.Count);
            var inner = new EllipseRadii(input.Count, input.Count);
            var start = Angle.FromDegrees(input.Degrees);
            var sweep = Angle.FromDegrees(input.Size);
            var oval = plot.Add.AnnularEllipticalSector(center, outer, inner, start, sweep);
            var whole = plot.Add.AnnularEllipticalSector(input.Size, input.Count, outer, inner, start, sweep);
            var ring = plot.Add.AnnularSector(center, input.Size + input.Count, input.Count, start, sweep);
            var wholeRing = plot.Add.AnnularSector(input.Size, input.Count, input.Size + input.Count, input.Count, start, sweep);
            var cross = plot.Add.Crosshair(input.Size, input.Count);
            var streamer = plot.Add.DataStreamer(input.Size);
            var spaced = plot.Add.DataStreamer(input.Size, input.Count);
            var signal = plot.Add.SignalConst(new double[input.Size]);
            var spacedSignal = plot.Add.SignalConst(new double[input.Size], input.Count);
            var custom = new Plottables.HorizontalLine { Y = input.Size };
            var added = plot.Add.Plottable(custom);
            var right = plot.PlottableList.Count == 10 && ReferenceEquals(added, custom) && ReferenceEquals(plot.PlottableList[9], custom);
            foreach (var sector in (Plottables.Ellipse[])[oval, whole, ring, wholeRing])
            {
                right &= sector.Center == center && Exactly.Same(sector.RadiusX, outer.X) && Exactly.Same(sector.RadiusY, outer.Y)
                    && Exactly.Same(sector.StartAngle.Degrees, start.Degrees) && Exactly.Same(sector.SweepAngle.Degrees, sweep.Degrees);
            }

            return right && cross.Position == center && streamer.Data.Length == input.Size && Exactly.Same(spaced.Period, input.Count)
                && signal.Data.GetYs().Count == input.Size && Exactly.Same(spacedSignal.Data.Period, input.Count);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sizes for added items.</summary>
    /// <param name="Size">The first size.</param>
    /// <param name="Count">The second size.</param>
    /// <param name="Degrees">The starting angle.</param>
    private readonly record struct AddCase(int Size, int Count, int Degrees);
}
