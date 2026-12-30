// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DataSourceCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalXYSourceGenericArray</c>.</summary>
public sealed partial class SignalXYSourceGenericArrayPropertyTests
{
    /// <summary>Checks the same values draw the same pixels from arrays, lists, whole numbers and a logger.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EverySource_DrawsTheSamePixels()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create(), static scene =>
        {
            var wholeXs = Array.ConvertAll(scene.Xs, static value => (int)value);
            var wholeYs = Array.ConvertAll(scene.Ys, static value => (short)value);
            var doubles = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
            var array = scene.Configure(new SignalXYSourceGenericArray<int, short>(wholeXs, wholeYs));
            var list = scene.Configure(new SignalXYSourceGenericList<int, short>(wholeXs, wholeYs));
            return scene.Draw((pack, axes) =>
            {
                var pixels = doubles.GetPixelsToDraw(pack, axes, scene.Style);
                return pixels.SequenceEqual(array.GetPixelsToDraw(pack, axes, scene.Style))
                    && pixels.SequenceEqual(list.GetPixelsToDraw(pack, axes, scene.Style))
                    && pixels.SequenceEqual(scene.Rotated ? doubles.GetPixelsToDrawVertically(pack, axes, scene.Style) : doubles.GetPixelsToDrawHorizontally(pack, axes, scene.Style))
                    && doubles.GetAxisLimits() == array.GetAxisLimits()
                    && doubles.GetAxisLimits() == list.GetAxisLimits()
                    && LoggerMatches(scene, pack, axes);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks sorted pair sources scale their points, and swap them when turned on their side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalPairSources_SwapAxesWhenTurned()
    {
        var inputs = Gen.Select(DataSourceCases.Sorted, Gen.Int[1, DataSourceCases.Maximum], Gen.Int[-DataSourceCases.Maximum, DataSourceCases.Maximum], Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var ((points, _, _), scale, offset, rotated) = input;
            var xs = Array.ConvertAll(points, static point => point.X);
            var ys = Array.ConvertAll(points, static point => point.Y);
            ISignalXYSource[] sources =
            [
                new SignalXYSourceDoubleArray(xs, ys),
                new SignalXYSourceGenericArray<double, double>(xs, ys),
                new SignalXYSourceGenericList<double, double>(xs, ys),
            ];
            var matches = true;
            foreach (var source in sources)
            {
                source.XScale = scale;
                source.YScale = scale;
                source.XOffset = offset;
                source.YOffset = offset;
                source.Rotated = rotated;
                matches &= ReadsTurned(source, points, scale, offset);
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logger draws the same pixels as a source, when both show every point.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="pack">The render.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>Whether the pixels match.</returns>
    private static bool LoggerMatches(SignalScene scene, RenderPack pack, IAxes axes)
    {
        var points = new List<Coordinates>();
        for (var index = 0; index < scene.Xs.Length; index++)
        {
            points.Add(new(scene.Xs[index] * scene.Scale, scene.Ys[index]));
        }

        var logger = new DataLoggerSource(points) { XOffset = scene.Offset, YOffset = -scene.Offset, YScale = scene.Scale };
        var source = (scene with { First = 0, Last = scene.Xs.Length - 1 }).Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
        var expected = source.GetPixelsToDraw(pack, axes, scene.Style);
        return expected.SequenceEqual(scene.Rotated ? logger.GetPixelsToDrawVertically(pack, axes, scene.Style) : logger.GetPixelsToDrawHorizontally(pack, axes, scene.Style));
    }
}
