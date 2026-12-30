// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coxcomb</c>.</summary>
public sealed partial class CoxcombPropertyTests
{
    /// <summary>Checks a coxcomb with no slices draws nothing and takes no room.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coxcomb_WithNoSlicesDrawsNothing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[ReportedFaultCases.Maximum, ReportedFaultCases.Size], static size =>
        {
            using var plot = new Plot();
            List<PieSlice> none = [];
            var empty = plot.Add.Coxcomb(none);
            var image = plot.GetImage(size, size);
            return image.Width == size && empty.GetAxisLimits().Equals(AxisLimits.NoLimits);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks handles miss when the mouse is below, and shapes close and turn as asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShapesAndSwitches_GoBothWays()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, SharedTailContractCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (size, on) = input;
            using var plot = new Plot();
            CoordinateRect square = new(0, size, 0, size);
            var rect = plot.Add.InteractiveRectangle(square);
            var below = -size * SharedTailContractCases.Side;
            CoordinateRect edge = new(-1, 1, below - 1, below);
            CoordinateRect middle = new(1.0 / size, size - (1.0 / size), below - 1, below);
            var missed = rect.GetHandle(edge) is null && rect.GetHandle(middle) is null;

            double[] loopX = [0, size, size, 0];
            double[] loopY = [0, 0, size, 0];
            var smooth = plot.Add.Scatter(loopX, loopY);
            smooth.Smooth = true;
            var pie = plot.Add.Coxcomb([size, size]);
            pie.Slices[0].Fill.Hatch = on ? new Hatches.Striped() : null;
            int[] whole = [0, size];
            var shortest = plot.Add.Scatter(whole, whole, on ? Colors.Red : null);
            var flat = plot.Add.Ellipse(0, 0, double.NaN, size);
            var wide = plot.Add.Ellipse(0, 0, double.PositiveInfinity, size);
            var sector = plot.Add.AnnularSector(new(0, 0), size + size, size, Angle.FromDegrees(0), Angle.FromDegrees(size));
            var turned = plot.Add.AnnularEllipticalSector(
                new(0, 0),
                new(size + size, size + size),
                new(size, size),
                Angle.FromDegrees(0),
                Angle.FromDegrees(size),
                on ? Angle.FromDegrees(size) : null);
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);

            var rising = new Func<double, double>(static _ => double.PositiveInfinity);
            var endless = plot.Add.Function(rising);
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            return missed && shortest is not null && sector is not null && turned is not null && endless is not null && flat is not null && wide is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
