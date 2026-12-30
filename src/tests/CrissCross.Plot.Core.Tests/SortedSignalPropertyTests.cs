// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how sorted signals are drawn, whichever way their values are stored.</summary>
public sealed class SortedSignalPropertyTests
{
    /// <summary>The largest rounding error allowed in a pixel position.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The largest pixel position in a generated line.</summary>
    private const int MaximumPosition = 50;

    /// <summary>Checks a point in view is drawn by one column, even when it sits exactly between two. Rows overlap, so two may draw it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryPointInView_IsDrawnOnce()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create().Where(static scene => scene.Last >= scene.First), static scene =>
        {
            var source = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
            var x = (scene.Xs[scene.First] * scene.Scale) + scene.Offset;
            var isInView = x > Math.Min(scene.Start, scene.End) && x < Math.Max(scene.Start, scene.End);
            var shown = new IndexRange(scene.First, scene.First);
            return scene.Draw((pack, axes) =>
            {
                var length = scene.Rotated ? pack.DataRect.Height : pack.DataRect.Width;
                var drawn = 0;
                for (var line = 0; line < length; line++)
                {
                    Pixel[] pixels = [.. scene.Rotated ? source.GetColumnPixelsY(line, shown, pack, axes) : source.GetColumnPixelsX(line, shown, pack, axes)];
                    drawn += pixels.Length;
                }

                return !isInView || drawn == 1 || (scene.Rotated && drawn > 1);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a point moved to the edge of the plot stays on the line it came from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OutsidePoints_StayOnTheirLine()
    {
        var position = Gen.Int[1, MaximumPosition - 1];
        var distance = Gen.Int[MaximumPosition + 1, MaximumPosition * MaximumPosition];
        var inputs = Gen.Select(position, position, distance, Gen.Int[-MaximumPosition, MaximumPosition], Gen.Enum<ConnectStyle>(), Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (along, across, distance, outsideAcross, style, (rotated, before)) = input;
            var plot = new PixelRect(0, MaximumPosition, MaximumPosition, 0);

            // Vertical pixels count from the top, so a line that rises starts below the plot.
            var outsideAlong = before == rotated ? distance : MaximumPosition - distance;
            var inside = rotated ? new Pixel(across, along) : new Pixel(along, across);
            var outside = rotated ? new Pixel(outsideAcross, outsideAlong) : new Pixel(outsideAlong, outsideAcross);
            Pixel[] pixels = before ? [outside, inside, inside] : [inside, inside, outside];
            SignalInterpolation.InterpolateOutside(plot, pixels, style, rotated, before, !before);

            var moved = before ? pixels[0] : pixels[^1];
            var (first, second) = before ? Drawn.Of(outside, inside) : Drawn.Of(inside, outside);
            var corner = style == ConnectStyle.StepHorizontal ? new Pixel(second.X, first.Y) : new Pixel(first.X, second.Y);
            var edge = rotated ? moved.Y : moved.X;
            return (Math.Abs(edge + 1) < Tolerance || Math.Abs(edge - MaximumPosition - 1) < Tolerance)
                && (style == ConnectStyle.Straight ? IsBetween(first, moved, second) : IsBetween(first, moved, corner) || IsBetween(corner, moved, second));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks lines that are too short, or that run along the edge, are left alone, and unknown styles are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Interpolation_LeavesOtherLinesAlone()
    {
        var plot = new PixelRect(0, MaximumPosition, MaximumPosition, 0);
        Pixel[] shortLine = [new(-MaximumPosition, 0), new(1, 1)];
        Pixel[] along = [new(1, -MaximumPosition), new(1, 1), new(1, MaximumPosition)];
        Pixel[] expected = [.. along];
        Pixel[] unknown = [new(-MaximumPosition, 0), new(1, 1), new(MaximumPosition, 1)];

        SignalInterpolation.InterpolateOutside(plot, shortLine, ConnectStyle.Straight, rotated: false, hasBefore: true, hasAfter: true);
        SignalInterpolation.InterpolateOutside(plot, along, ConnectStyle.Straight, rotated: false, hasBefore: true, hasAfter: true);

        await Assert.That(shortLine[0].X).IsEqualTo(-MaximumPosition);
        await Assert.That(along.SequenceEqual(expected)).IsTrue();
        await Assert.That(() => SignalInterpolation.InterpolateOutside(plot, unknown, (ConnectStyle)(-1), rotated: false, hasBefore: true, hasAfter: false)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a list source shows points added later, and ignores a value whose partner has not arrived.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListSource_FollowsItsLists()
    {
        List<double> xs = [0];
        List<double> ys = [0];
        var source = new SignalXYSourceGenericList<double, double>(xs, ys);

        xs.Add(1);
        await Assert.That(source.Count).IsEqualTo(1);
        await Assert.That(source.MaximumIndex).IsEqualTo(0);

        ys.Add(1);
        await Assert.That(source.Count).IsEqualTo(xs.Count);
        await Assert.That(source.MaximumIndex).IsEqualTo(1);
        await Assert.That(source.GetIndex(1)).IsEqualTo(1);
    }

    /// <summary>Checks turning a signal swaps the values that its data source reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rotated_SwapsReportedValues()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create().Where(static scene => scene.Last >= scene.First), static scene =>
        {
            IDataSource source = scene.Configure(new SignalXYSourceGenericArray<double, double>(scene.Xs, scene.Ys));
            IDataSource list = scene.Configure(new SignalXYSourceGenericList<double, double>(scene.Xs, scene.Ys));
            var stored = new Coordinates(scene.Xs[scene.Last], scene.Ys[scene.Last]);
            var scaled = new Coordinates((stored.X * scene.Scale) + scene.Offset, (stored.Y * scene.Scale) - scene.Offset);
            var reported = new Coordinates(source.GetX(scene.Last), source.GetY(scene.Last));
            var reportedScaled = new Coordinates(source.GetXScaled(scene.Last), source.GetYScaled(scene.Last));
            return source.GetCoordinate(scene.Last) == stored
                && list.GetCoordinate(scene.Last) == stored
                && source.GetCoordinateScaled(scene.Last) == scaled
                && reported == (scene.Rotated ? new(stored.Y, stored.X) : stored)
                && reportedScaled == (scene.Rotated ? new(scaled.Y, scaled.X) : scaled)
                && source.GetXClosestIndex(scene.Rotated ? new(0, scaled.X) : new(scaled.X, 0)) == scene.Last
                && source.IsSorted()
                && !source.PreferCoordinates;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a pixel lies on the straight line between two others.</summary>
    /// <param name="start">One end.</param>
    /// <param name="pixel">The pixel.</param>
    /// <param name="end">The other end.</param>
    /// <returns>Whether it lies on the line.</returns>
    private static bool IsBetween(Pixel start, Pixel pixel, Pixel end)
    {
        var direct = start.DistanceFrom(end);
        var through = start.DistanceFrom(pixel) + pixel.DistanceFrom(end);
        return through - direct < Tolerance;
    }
}
