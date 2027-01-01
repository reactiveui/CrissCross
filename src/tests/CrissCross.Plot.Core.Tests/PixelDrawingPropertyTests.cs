// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks lines and markers drawn from pixels in a buffer.</summary>
public sealed class PixelDrawingPropertyTests
{
    /// <summary>The fewest markers drawn at once, which is enough to draw one of them again and again.</summary>
    private const int FewestMarkers = 8;

    /// <summary>The most markers drawn at once.</summary>
    private const int MostMarkers = 12;

    /// <summary>The largest size of a marker.</summary>
    private const int LargestMarker = 20;

    /// <summary>The widest line of a marker.</summary>
    private const int WidestLine = 4;

    /// <summary>The room around the markers, so that the edge of the picture does not cut them off.</summary>
    private const int Margin = 26;

    /// <summary>The shades a rounded position can change a color by, out of 255.</summary>
    private const int Shades = 2;

    /// <summary>Gets places on the scratch surface.</summary>
    private static Gen<Pixel> Places { get; } = Gen.Select(Gen.Int[0, ScratchSurface.Side], Gen.Int[0, ScratchSurface.Side], static (x, y) => new Pixel(x, y));

    /// <summary>Checks many markers drawn at once look like the same markers drawn one after the other, whatever their shape.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawMarkers_ManyAtOnce_LookLikeEachOnItsOwn()
    {
        var along = Gen.Int[Margin, ScratchSurface.Side - Margin];
        var inside = Gen.Select(along, along, static (x, y) => new Pixel(x, y));
        var inputs = Gen.Select(Gen.Enum<MarkerShape>(), Gen.Int[1, LargestMarker], Gen.Int[0, WidestLine], Gen.Int[0, WidestLine], Gen.Bool, inside.Array[FewestMarkers, MostMarkers], Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (shape, size, line, outline, hairline, places) = input;
            MarkerStyle style = new(shape, size, Colors.Red) { LineWidth = line, OutlineWidth = outline, OutlineColor = Colors.Blue };
            style.LineStyle.Hairline = hairline;

            var together = ScratchSurface.Draw((canvas, paint) => PixelDrawing.DrawMarkers(canvas, paint, places, style));
            var apart = ScratchSurface.Draw((canvas, paint) =>
            {
                for (var index = 0; index < places.Length; index++)
                {
                    PixelDrawing.DrawMarkers(canvas, paint, places.AsSpan(index, 1), style);
                }
            });

            return LooksTheSame(together, apart);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the corners of a step line are the ones <see cref="Scatter.GetStepDisplayPixels"/> gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteSteps_GivesTheStepsOfAScatter()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Places.Array[1, MostMarkers], Gen.Bool, Drawn.Of), static input =>
        {
            var (places, right) = input;
            var steps = new Pixel[places.Length + places.Length - 1];
            PixelDrawing.WriteSteps(places, right, steps);
            Pixel[] expected = [.. Scatter.GetStepDisplayPixels(places, right)];
            return steps.AsSpan().SequenceEqual(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares two pictures. Positions are rounded at another step when a marker is moved, which can change a color by a shade.</summary>
    /// <param name="first">The first picture.</param>
    /// <param name="second">The second picture.</param>
    /// <returns>Whether they look the same.</returns>
    private static bool LooksTheSame(SKColor[] first, SKColor[] second)
    {
        for (var index = 0; index < first.Length; index++)
        {
            var (one, other) = Drawn.Of(first[index], second[index]);
            if (Math.Abs(one.Red - other.Red) > Shades || Math.Abs(one.Green - other.Green) > Shades || Math.Abs(one.Blue - other.Blue) > Shades)
            {
                return false;
            }
        }

        return true;
    }
}
