// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks pixels held in a shared buffer.</summary>
public sealed class RentedPixelsPropertyTests
{
    /// <summary>The most pixels.</summary>
    private const int Most = 40;

    /// <summary>The furthest a value is from nought.</summary>
    private const int Reach = 500;

    /// <summary>Checks a copy holds the same pixels, and exactly as many.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyOf_HoldsTheSamePixels()
    {
        var pixels = Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[-Reach, Reach], static (x, y) => new Pixel(x, y));
        var checks = PropertyCheck.Holds(pixels.Array[0, Most], static source =>
        {
            using var copy = RentedPixels.CopyOf(source);
            return copy.Count == source.Length && copy.Pixels.SequenceEqual(source);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each coordinate gets the pixel the axes give it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Place_AsksTheAxes()
    {
        var points = Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[-Reach, Reach], static (x, y) => new Coordinates(x, y));
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SignalScene.Create(), points.Array[0, Most], Drawn.Of), static input =>
        {
            var (scene, places) = input;
            return scene.Draw((_, axes) =>
            {
                using var placed = RentedPixels.Place(places, axes);
                return placed.Pixels.SequenceEqual(Array.ConvertAll(places, axes.GetPixel));
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every source of a sorted signal gives the same pixels in a shared buffer as in an array of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RentPixels_GivesThePixelsToDraw()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create(), static scene => scene.Draw((pack, axes) =>
            GivesTheSame(scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys)), pack, axes, scene.Style)
            && GivesTheSame(scene.Configure(new SignalXYSourceGenericArray<double, double>(scene.Xs, scene.Ys)), pack, axes, scene.Style)
            && GivesTheSame(scene.Configure(new SignalXYSourceGenericList<double, double>([.. scene.Xs], [.. scene.Ys])), pack, axes, scene.Style)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logger gives the same pixels in a shared buffer as in an array of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataLoggerSource_GivesThePixelsToDraw()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create(), static scene => scene.Draw((pack, axes) =>
        {
            DataLoggerSource source = new([]);
            for (var index = 0; index < scene.Xs.Length; index++)
            {
                source.Add(new(scene.Xs[index], scene.Ys[index]));
            }

            using var shared = source.RentPixels(pack, axes, scene.Style, scene.Rotated);
            var own = scene.Rotated
                ? source.GetPixelsToDrawVertically(pack, axes, scene.Style)
                : source.GetPixelsToDrawHorizontally(pack, axes, scene.Style);
            return shared.Pixels.SequenceEqual(own);
        }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks both ways a source gives its pixels.</summary>
    /// <typeparam name="TSource">The kind of source.</typeparam>
    /// <param name="source">The source.</param>
    /// <param name="pack">The render context.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="style">How the points are joined.</param>
    /// <returns>Whether they give the same pixels.</returns>
    private static bool GivesTheSame<TSource>(TSource source, RenderPack pack, IAxes axes, ConnectStyle style)
        where TSource : ISignalXYSource, IRentsPixels
    {
        using var shared = source.RentPixels(pack, axes, style);
        Pixel[] own = [.. source.GetPixelsToDraw(pack, axes, style)];
        return shared.Pixels.SequenceEqual(own);
    }
}
