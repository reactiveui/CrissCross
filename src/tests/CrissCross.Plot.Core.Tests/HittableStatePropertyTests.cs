// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="HittableState"/> through the decorator that changes it.</summary>
public sealed class HittableStatePropertyTests
{
    /// <summary>The side of the drawing.</summary>
    private const int Side = 120;

    /// <summary>The reach of a hit test in pixels.</summary>
    private const float Reach = 4;

    /// <summary>The most changes in one run.</summary>
    private const int MostChanges = 6;

    /// <summary>Checks an item can be hit only after a drawing and never once disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHit_NeedsADrawingBeforeDisposal()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Bool.Array[1, MostChanges], static run =>
        {
            using var plot = new Plot();
            var marker = plot.Add.Marker(0, 0);
            plot.Remove(marker);
            var hittable = new HittablePlottableDecorator(marker);
            _ = plot.Add.Plottable(hittable);
            var drawn = false;
            var disposed = false;
            return Array.TrueForAll(run, draw =>
            {
                if (draw)
                {
                    plot.RenderInMemory(Side, Side);
                    drawn |= !disposed;
                }
                else
                {
                    hittable.Dispose();
                    disposed = true;
                    drawn = false;
                }

                var expected = new HittableState(null, disposed);
                var pixel = drawn ? marker.Axes.GetPixel(marker.Location) : new Pixel(0, 0);
                return hittable.IsHit(pixel, Reach) == drawn && !(expected.IsDisposed && drawn);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
