// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SharedRemainingContractCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImageDiff</c>.</summary>
public sealed class ImageDiffPropertyTests
{
    /// <summary>The largest side of a picture.</summary>
    private const int MaximumSide = 12;

    /// <summary>Makes solid colors.</summary>
    private static readonly Gen<Color> _colors = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (red, green, blue) => new Color(red, green, blue));

    /// <summary>Makes pictures.</summary>
    private static readonly Gen<RectangularGrid<Color>> _pictures =
        from height in Gen.Int[1, MaximumSide]
        from width in Gen.Int[1, MaximumSide]
        from colors in _colors.Array[height * width]
        select ToGrid(colors, height, width);

    /// <summary>Checks gray pictures keep their shades, and comparing two finds each pixel that changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GrayPictures_CompareByPixel()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_pictures, Gen.Byte, Drawn.Of), static input =>
        {
            var (pixels, shade) = input;
            var height = pixels.GetLength(0);
            var width = pixels.GetLength(1);
            var grays = new RectangularGrid<byte>(height, width);
            var changed = 0;
            var total = 0;
            var largest = 0;
            for (var i = 0; i < height * width; i++)
            {
                var gray = pixels[i / width, i % width].Red;
                grays[i / width, i % width] = gray;
                var difference = Math.Abs(gray - shade);
                changed += difference > 0 ? 1 : 0;
                total += difference;
                largest = Math.Max(largest, difference);
            }

            using var image = new Image(grays);
            using var flat = new Image(width, height, Color.Gray(shade));
            var diff = new ImageDiff(image, flat);
            var values = image.GetArrayGrayscale();
            using var differences = diff.DifferenceImage!;
            var hasShades = true;
            for (var i = 0; i < height * width; i++)
            {
                hasShades &= values[i / width, i % width] == grays[i / width, i % width]
                    && differences.GetArrayGrayscale()[i / width, i % width] == Math.Abs(grays[i / width, i % width] - shade);
            }

            return hasShades
                && Exactly.Same(diff.NumberOfDifferentPixels, changed)
                && Exactly.Same(diff.TotalDifference, total)
                && Exactly.Same(diff.MaxDifference, largest)
                && new ImageDiff(image, image, false) is { NumberOfDifferentPixels: 0, DifferenceImage: null };
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks histograms, picture differences, render managers and hand releases.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandReleases_LeaveNothingBehind()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedRemainingContractCases.Most], static size =>
        {
            var histogram = Statistics.Histogram.WithBinCount(size, 0, size);
            var first = SampleImages.NoiseGrayscale(size, size, 0);
            var second = SampleImages.NoiseGrayscale(size, size, 0);
            ImageDiff diff = new(first, second, false);
            var same = Math.Abs(diff.PercentOfDifferencePixels) < SharedRemainingContractCases.Tolerance;
            first.Dispose();
            second.Dispose();

            var plot = new Plot();
            Rendering.RenderManager manager = new(plot);
            var paint = Paint.NewDisposablePaint();
            paint.Dispose();
            using var surface = Drawing.CreateSurface(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side);
            using (ReleasedPack pack = new(plot, new(0, SharedRemainingContractCases.Side, SharedRemainingContractCases.Side, 0), surface.Canvas))
            {
                pack.ReleaseUnmanagedOnly();
            }

            using (ReleasedBackground background = new())
            {
                background.ReleaseUnmanagedOnly();
            }

            using (ReleasedImage image = new(size))
            {
                image.ReleaseUnmanagedOnly();
            }

            ReleasedPlot released = new();
            released.ReleaseUnmanagedOnly();
            released.Dispose();
            plot.Dispose();

            DerivedAxis axis = new();
            return histogram.Bins.Length == size && same && manager.RenderActions.Count > 0 && axis.Edge == Edge.Bottom;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Puts pixels into a grid.</summary>
    /// <param name="colors">The colors, row by row.</param>
    /// <param name="height">The number of rows.</param>
    /// <param name="width">The number of columns.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<Color> ToGrid(Color[] colors, int height, int width)
    {
        var grid = new RectangularGrid<Color>(height, width);
        for (var i = 0; i < colors.Length; i++)
        {
            grid[i / width, i % width] = colors[i];
        }

        return grid;
    }
}
