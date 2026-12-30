// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A plain model of an evenly sampled signal, and the checks every sampled signal source keeps.</summary>
internal static class SampledSignalChecks
{
    /// <summary>The largest sample or offset.</summary>
    private const int Reach = 100;

    /// <summary>The most samples.</summary>
    private const int Most = 40;

    /// <summary>The side of the picture drawn on.</summary>
    private const int Side = 200;

    /// <summary>A short period.</summary>
    private const double Short = 0.25;

    /// <summary>A long period.</summary>
    private const double Long = 4;

    /// <summary>A scale that shrinks the samples.</summary>
    private const double Shrink = 0.5;

    /// <summary>A scale that grows the samples.</summary>
    private const double Grow = 3;

    /// <summary>The steps in a period a position can take.</summary>
    private const int Steps = 2;

    /// <summary>The rounding allowed.</summary>
    private const double Close = 1e-3;

    /// <summary>Gets samples, where they sit, which of them are shown and a position near them.</summary>
    internal static Gen<Scene> Scenes => Gen.Select(
        Gen.Select(Gen.Int[-Reach, Reach].Select(static value => (double)value).Array[1, Most], Gen.OneOf(Short, 1D, Long), Gen.Int[-Reach, Reach], Drawn.Of),
        Gen.Select(Gen.OneOf(Shrink, 1D, Grow), Gen.Int[-Reach, Reach], Drawn.Of),
        Gen.Select(Gen.Int[0, Most], Gen.Int[0, Most], Gen.Int[-Reach, Reach], Drawn.Of),
        static (data, up, shown) =>
        {
            var (ys, period, offset) = data;
            var minimum = shown.First % ys.Length;
            var maximum = shown.Second < minimum ? int.MaxValue : shown.Second;
            return new Scene(ys, period, offset, up.First, up.Second, minimum, maximum, offset + (shown.Third * period / Steps));
        });

    /// <summary>Checks a source places each sample and answers for the samples it shows, as the plain model does.</summary>
    /// <param name="source">A source made from the samples and period of the scene.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether the source agrees with the model.</returns>
    internal static bool MatchesModel(ISampledSignalSource source, in Scene scene)
    {
        Place(source, scene);
        return Places(source, scene) && Shows(source, scene) && Bounds(source, scene);
    }

    /// <summary>Checks a column of pixels holds the lowest, highest, first and last sample that falls in it.</summary>
    /// <param name="source">A source made from the samples and period of the scene.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether every column agrees with the model.</returns>
    internal static bool DrawsColumns(ISampledSignalSource source, in Scene scene)
    {
        var (ys, period, offset, scale, rise, _, _, _) = scene;
        Place(source, scene);
        using var plot = new Plot();
        var limits = source.GetLimits();
        plot.Axes.SetLimits(limits.Left - period, limits.Right + period, limits.Bottom - 1, limits.Top + 1);
        plot.RenderInMemory(Side, Side);
        var data = plot.LastRender.DataRect;
        Axes axes = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = data };
        var matches = true;
        for (var column = 0; column < (int)data.Width; column++)
        {
            var left = axes.GetCoordinateX(data.Left + column);
            var right = axes.GetCoordinateX(data.Left + column + 1);
            var start = (int)Math.Floor((left - offset) / period);
            var end = (int)Math.Floor((right - offset) / period);
            var drawn = source.GetPixelColumn(axes, column);
            if (end < source.MinRenderIndex || start > source.MaxRenderIndex)
            {
                matches &= drawn == PixelColumn.WithoutData(data.Left + column);
                continue;
            }

            start = Math.Max(start, source.MinRenderIndex);
            end = Math.Min(end, source.MaxRenderIndex);
            var (low, high) = Extent(ys, start, end);
            matches &= drawn == new PixelColumn(
                data.Left + column,
                Up(ys[start]),
                Up(ys[end]),
                Up(low),
                Up(high));
        }

        return matches;

        float Up(double value) => axes.GetPixelY((value * scale) + rise);
    }

    /// <summary>Checks a source places each sample at its period from the offset.</summary>
    /// <param name="source">The placed source.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether it does.</returns>
    private static bool Places(ISampledSignalSource source, in Scene scene)
    {
        var placed = source.Length == scene.Ys.Length
            && Same(source.Period, scene.Period)
            && Same(source.XOffset, scene.Offset)
            && Same(source.YOffset, scene.Rise)
            && Same(source.YScale, scene.Scale);
        for (var i = 0; i < scene.Ys.Length; i++)
        {
            placed &= Same(source.GetX(i), (i * scene.Period) + scene.Offset) && Same(source.GetY(i), scene.Ys[i]);
        }

        return placed;
    }

    /// <summary>Checks a source answers for the samples it shows.</summary>
    /// <param name="source">The placed source.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether it does.</returns>
    private static bool Shows(ISampledSignalSource source, in Scene scene)
    {
        var ys = scene.Ys;
        var first = scene.Minimum;
        var last = Math.Min(ys.Length - 1, scene.Maximum);
        var index = (int)Math.Floor((scene.Query - scene.Offset) / scene.Period);
        return source.MinimumIndex == scene.Minimum
            && source.MaximumIndex == scene.Maximum
            && source.MinRenderIndex == first
            && source.MaxRenderIndex == last
            && source.GetIndex(scene.Query, false) == index
            && source.GetIndex(scene.Query, true) == Math.Min(Math.Max(index, first), last)
            && source.GetYs().SequenceEqual(ys)
            && source.GetYs(-1, ys.Length).SequenceEqual(ys[first..(last + 1)]);
    }

    /// <summary>Checks the limits of a source cover the samples it shows.</summary>
    /// <param name="source">The placed source.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether they do.</returns>
    private static bool Bounds(ISampledSignalSource source, in Scene scene)
    {
        var first = scene.Minimum;
        var last = Math.Min(scene.Ys.Length - 1, scene.Maximum);
        var (low, high) = Extent(scene.Ys, first, last);
        var limits = source.GetLimits();
        var range = source.GetLimitsY(first, last);
        return Same(range.Min, low)
            && Same(range.Max, high)
            && Same(limits.Left, scene.Offset + (first * scene.Period))
            && Same(limits.Right, scene.Offset + (last * scene.Period))
            && Same(limits.Bottom, (low * scene.Scale) + scene.Rise)
            && Same(limits.Top, (high * scene.Scale) + scene.Rise)
            && source.GetLimitsX() == limits.Rect.XRange
            && source.GetLimitsY() == limits.Rect.YRange;
    }

    /// <summary>Gets the lowest and highest of a run of samples.</summary>
    /// <param name="ys">The samples.</param>
    /// <param name="first">The first of the run.</param>
    /// <param name="last">The last of the run.</param>
    /// <returns>The lowest and highest.</returns>
    private static Drawn<double, double> Extent(double[] ys, int first, int last)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        for (var i = first; i <= last; i++)
        {
            low = Math.Min(low, ys[i]);
            high = Math.Max(high, ys[i]);
        }

        return new(low, high);
    }

    /// <summary>Sets a source to sit where the scene says.</summary>
    /// <param name="source">The source.</param>
    /// <param name="scene">The scene.</param>
    private static void Place(ISampledSignalSource source, in Scene scene)
    {
        source.Period = scene.Period;
        source.XOffset = scene.Offset;
        source.YOffset = scene.Rise;
        source.YScale = scene.Scale;
        source.MinimumIndex = scene.Minimum;
        source.MaximumIndex = scene.Maximum;
    }

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when close.</returns>
    private static bool Same(double first, double second) => Math.Abs(first - second) <= Close;

    /// <summary>Samples, where they sit, which are shown and a position near them.</summary>
    /// <param name="Ys">The samples.</param>
    /// <param name="Period">The distance between samples.</param>
    /// <param name="Offset">The position of the first sample.</param>
    /// <param name="Scale">What each sample is multiplied by.</param>
    /// <param name="Rise">What is added to each sample.</param>
    /// <param name="Minimum">The first sample shown.</param>
    /// <param name="Maximum">The last sample shown.</param>
    /// <param name="Query">A position near the samples.</param>
    internal readonly record struct Scene(double[] Ys, double Period, double Offset, double Scale, double Rise, int Minimum, int Maximum, double Query);
}
