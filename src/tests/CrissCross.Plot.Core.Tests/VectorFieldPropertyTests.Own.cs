// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VectorField</c>.</summary>
public sealed partial class VectorFieldPropertyTests
{
    /// <summary>Checks a color map changes the colors the arrows are drawn in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colormap_ColorsTheArrows()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var vectors = new List<RootedCoordinateVector> { new(new(0, 0), new(input, 0)), new(new(0, Two), new(input * Two, 0)) };
            var field = plot.Add.VectorField(vectors);
            var first = OwnCases.Bytes(plot);
            field.Colormap = new CrissCross.Plot.Colormaps.Turbo();
            return !OwnCases.Bytes(plot).AsSpan().SequenceEqual(first);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
