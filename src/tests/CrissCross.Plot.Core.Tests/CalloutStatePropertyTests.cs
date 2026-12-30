// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CalloutState</c>.</summary>
public sealed class CalloutStatePropertyTests
{
    /// <summary>The side of the drawing.</summary>
    private const int Side = 120;

    /// <summary>Checks both places are those of the last drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_RemembersBothPlaces()
    {
        var coordinate = Gen.Int[-9, 9];
        var place = Gen.Select(coordinate, coordinate, Drawn.Of);

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(place, place, Drawn.Of), static run =>
        {
            var (text, tip) = run;
            using var plot = new Plot();
            var callout = plot.Add.Callout("call", new(text.First, text.Second), new(tip.First, tip.Second));
            plot.RenderInMemory(Side, Side);
            var state = new CalloutState(callout.TextPixel, callout.TipPixel);
            return state.TextPixel == callout.Axes.GetPixel(callout.TextCoordinates)
                && state.TipPixel == callout.Axes.GetPixel(callout.TipCoordinates);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
