// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="RenderPackState"/> through the pack that holds it.</summary>
public sealed class RenderPackStatePropertyTests
{
    /// <summary>The smallest side of a figure.</summary>
    private const int Smallest = 100;

    /// <summary>The largest side of a figure.</summary>
    private const int Largest = 300;

    /// <summary>Checks the data area is the one of the layout, inside the figure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CalculateLayout_SetsEveryArea()
    {
        var side = Gen.Int[Smallest, Largest];
        var checks = PropertyCheck.Holds(Gen.Select(side, side, Drawn.Of), static run =>
        {
            var (width, height) = run;
            using var plot = new Plot();
            using var surface = Drawing.CreateSurface(width, height);
            using RenderPack pack = new(plot, new(0, width, height, 0), surface.Canvas);
            pack.CalculateLayout();
            var state = new RenderPackState(pack.Layout, pack.ScaledFigureRect, pack.DataRect);
            return state.DataRect == state.Layout.DataRect && state.ScaledFigureRect.Width.CompareTo(width) == 0 && state.DataRect.Width < width;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
