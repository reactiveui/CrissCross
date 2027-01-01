// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.PathStrategies;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the paths of a <see cref="Scatter"/>.</summary>
public sealed class ScatterPathPropertyTests
{
    /// <summary>The most points of a line.</summary>
    private const int Most = 20;

    /// <summary>The furthest a point is from zero.</summary>
    private const int Reach = 100;

    /// <summary>One point in this many leaves a gap in the line.</summary>
    private const int GapEvery = 5;

    /// <summary>Gets points, some of which leave a gap in the line.</summary>
    private static Gen<Pixel[]> Lines { get; } =
        Gen.Select(Gen.Int[0, Reach], Gen.Int[0, Reach], Gen.Int[1, GapEvery], static (x, y, gap) => gap == GapEvery ? Pixel.NaN : new Pixel(x, y)).Array[0, Most];

    /// <summary>Checks the path of a line is the one its strategy makes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateLinePath_IsThePathOfTheStrategy()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Lines, Gen.Int[0, 2], Drawn.Of), static input =>
        {
            var (pixels, kind) = input;
            var strategy = Strategy(kind);
            using var path = Scatter.CreateLinePath(strategy, pixels);
            using var expected = strategy.GetPath(pixels);
            return path.ToSvgPathData() == expected.ToSvgPathData();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each part of a line without gaps is filled as if it were alone, down to the base.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateFillPath_FillsEachPart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Lines, Gen.Int[-Reach, Reach], Drawn.Of), static input =>
        {
            var (pixels, baseline) = input;
            var strategy = Strategy(0);
            using var path = Scatter.CreateFillPath(strategy, pixels, baseline);

            using SKPathBuilder parts = new();
            List<Pixel> part = [];
            Pixel[] ended = [.. pixels, Pixel.NaN];
            foreach (var pixel in ended)
            {
                if (float.IsNaN(pixel.X))
                {
                    Fill(parts, part, baseline);
                    part.Clear();
                }
                else
                {
                    part.Add(pixel);
                }
            }

            using var expected = parts.Detach();
            return path.ToSvgPathData() == expected.ToSvgPathData();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Adds the area under a part of a line.</summary>
    /// <param name="parts">Receives the area.</param>
    /// <param name="part">The points, without a gap. Fewer than two have no area.</param>
    /// <param name="baseline">The base of the area.</param>
    private static void Fill(SKPathBuilder parts, List<Pixel> part, float baseline)
    {
        if (part.Count <= 1)
        {
            return;
        }

        parts.MoveTo(part[0].ToSKPoint());
        for (var index = 1; index < part.Count; index++)
        {
            parts.LineTo(part[index].ToSKPoint());
        }

        parts.LineTo(part[^1].X, baseline);
        parts.LineTo(part[0].X, baseline);
        parts.Close();
    }

    /// <summary>Gets a way to connect points.</summary>
    /// <param name="kind">Which one.</param>
    /// <returns>The strategy.</returns>
    private static IPathStrategy Strategy(int kind) => kind switch
    {
        0 => new Straight(),
        1 => new CubicSpline(),
        _ => new QuadHalfPoint(),
    };
}
