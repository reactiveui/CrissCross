// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CsCheck;
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Holds the generators and helpers that the plot property tests share.</summary>
internal static class PlotGenerators
{
    /// <summary>The number of iterations of a property that builds a whole chart.</summary>
    internal const int ChartIterations = 25;

    /// <summary>The width and height of a drawn plot.</summary>
    internal const int Size = 400;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 0.000001;

    /// <summary>The name of a series.</summary>
    internal const string Series = "Speed";

    /// <summary>A color as a hexadecimal code.</summary>
    internal const string Hex = "#FF0000";

    /// <summary>A color as a name.</summary>
    internal const string Red = "Red";

    /// <summary>Gets a generator of colors, as names and hexadecimal codes.</summary>
    internal static Gen<string> Color { get; } = Gen.OneOf(Red, "Blue", "Green", "#377eb8", Hex, "#80FF00AA");

    /// <summary>Gets a generator of finite values of a modest size, with repeats.</summary>
    internal static Gen<double> Value { get; } = Gen.OneOf(Gen.Int[-5, 5].Select(static value => (double)value), Gen.Double[-1000, 1000]);

    /// <summary>Gets a generator of series names.</summary>
    internal static Gen<string> Name { get; } = Gen.OneOf(Series, "Phase", "Temperature", "Results 1.5");

    /// <summary>Gets a generator of one to eight points.</summary>
    internal static Gen<ChooseXAndY[]> Points { get; } = Gen.Select(Value, Value, static (x, y) => new ChooseXAndY(x, y)).Array[1, 8];

    /// <summary>Draws a plot control on an off-screen surface, which lays out its axes.</summary>
    /// <param name="plot">The plot control.</param>
    internal static void Draw(PlotControl plot)
    {
        var info = new SKImageInfo(Size, Size);
        using var surface = SKSurface.Create(info);
        ((ISKCanvasView)plot).OnPaintSurface(new(surface, info));
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are the same.</returns>
    internal static bool IsNear(double first, double second) => Math.Abs(first - second) <= Tolerance;

    /// <summary>Checks two sequences hold equal items in the same order.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="first">The first sequence.</param>
    /// <param name="second">The second sequence.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Matches<T>(IReadOnlyList<T> first, IReadOnlyList<T> second)
    {
        if (first.Count != second.Count)
        {
            return false;
        }

        for (var i = 0; i < first.Count; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(first[i], second[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Gets the X values of points.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The X values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double[] XsOf(ChooseXAndY[] points) => Array.ConvertAll(points, static point => point.X);

    /// <summary>Gets the Y values of points.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The Y values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double[] YsOf(ChooseXAndY[] points) => Array.ConvertAll(points, static point => point.Y);

    /// <summary>Gets the smallest value.</summary>
    /// <param name="values">The values, at least one.</param>
    /// <returns>The smallest value.</returns>
    internal static double Smallest(double[] values)
    {
        var result = values[0];
        foreach (var value in values)
        {
            result = Math.Min(result, value);
        }

        return result;
    }

    /// <summary>Gets the largest value.</summary>
    /// <param name="values">The values, at least one.</param>
    /// <returns>The largest value.</returns>
    internal static double Largest(double[] values)
    {
        var result = values[0];
        foreach (var value in values)
        {
            result = Math.Max(result, value);
        }

        return result;
    }

    /// <summary>Gets the points of a data logger.</summary>
    /// <param name="logger">The data logger.</param>
    /// <returns>The points, oldest first.</returns>
    internal static Coordinates[] PointsOf(DataLogger logger) => [.. logger.Data.Coordinates];

    /// <summary>Gets the points of a scatter series.</summary>
    /// <param name="scatter">The series.</param>
    /// <returns>The points.</returns>
    internal static Coordinates[] PointsOf(Scatter scatter) => [.. scatter.Data.GetScatterPoints()];

    /// <summary>Gets the items drawn on a plot.</summary>
    /// <param name="plot">The plot control.</param>
    /// <returns>The items.</returns>
    internal static IPlottable[] ItemsOf(PlotControl plot) => [.. plot.Plot.PlottableList];
}
