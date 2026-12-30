// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalXYSourceDoubleArray</c>.</summary>
public sealed partial class SignalXYSourceDoubleArrayPropertyTests
{
    /// <summary>The largest rounding error in the edge of a row or column. Values are whole numbers, so no other point is this close.</summary>
    private const double EdgeRounding = 1e-9;

    /// <summary>The largest rounding error allowed in a pixel position.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The part of a pixel by which rows overlap.</summary>
    private const double RowOverlap = 0.01;

    /// <summary>Checks the other questions a source answers: the range between two points, the nearest one, a function's range and a cache of extremes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Sources_AnswerForPartOfTheirData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DataSourceContractCases.Heights, Gen.Int[0, DataSourceContractCases.Maximum - 1], Drawn.Of), static input =>
        {
            var (ys, chosen) = input;
            var index = chosen % ys.Length;
            var xs = DataSourceContractCases.Counting(ys.Length);
            var (low, high) = DataSourceContractCases.Extremes(ys, index, ys.Length - 1);
            using var plot = new Plot();
            plot.Axes.SetLimits(0, ys.Length, -DataSourceContractCases.Largest, DataSourceContractCases.Largest);
            _ = plot.GetImage(DataSourceContractCases.Size, DataSourceContractCases.Size);
            var details = plot.RenderManager.LastRender;
            Coordinates at = new(index, ys[index]);

            var sorted = new SignalXYSourceDoubleArray(xs, ys);
            var between = sorted.GetRangeY(index, ys.Length - 1);
            var near = sorted.GetNearest(at, details, DataSourceContractCases.Size).Index == index && sorted.GetNearestX(at, details, DataSourceContractCases.Size).Index == index;

            var vectors = new RootedCoordinateVector[ys.Length];
            for (var item = 0; item < ys.Length; item++)
            {
                vectors[item] = new(new(item, ys[item]), default);
            }

            var field = new VectorFieldDataSourceCoordinatesList(vectors);
            var rooted = field.GetNearest(at, details, DataSourceContractCases.Size).Index == index && field.GetNearestX(at, details, DataSourceContractCases.Size).Index == index
                && ((IDataSource)field).Length == ys.Length && ((IDataSource)field).PreferCoordinates;

            var cache = new MinMaxCache(ys).GetMinMax(index, ys.Length);
            var function = new FunctionSource(static x => x + x);
            var unknown = function.GetRangeY(new(0, 1)).Equals(CoordinateRange.NotSet);
            function.GetRangeYFunc = static range => new(range.Min + range.Min, range.Max + range.Max);
            var empty = new DataLoggerSource([]);
            var range = new SignalRangeY(low, high);
            return DataSourceContractCases.Near(between.Min, low) && DataSourceContractCases.Near(between.Max, high) && near && rooted
                && DataSourceContractCases.Near(cache.Min, low) && DataSourceContractCases.Near(cache.Max, high)
                && unknown && DataSourceContractCases.Near(function.GetRangeY(new(0, index)).Max, index + index) && DataSourceContractCases.Near(function.Get(index), index + index)
                && empty.CalculateRangeX().Equals(CoordinateRange.NoLimits) && empty.GetRangeY(new(0, 1)).Equals(CoordinateRange.NoLimits)
                && range.ToString() == $"Range [{low}, {high}]";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each pixel column spans exactly the points behind it, starting and ending at the first and last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EachLine_SpansThePointsBehindIt()
    {
        var checks = PropertyCheck.Holds(SignalScene.Create().Where(static scene => scene.Last >= scene.First), static scene =>
        {
            var source = scene.Configure(new SignalXYSourceDoubleArray(scene.Xs, scene.Ys));
            var shown = new IndexRange(scene.First, scene.Last);
            return scene.Draw((pack, axes) =>
            {
                var length = scene.Rotated ? pack.DataRect.Height : pack.DataRect.Width;
                for (var line = 0; line < length; line++)
                {
                    Pixel[] pixels = [.. scene.Rotated ? source.GetColumnPixelsY(line, shown, pack, axes) : source.GetColumnPixelsX(line, shown, pack, axes)];
                    if (!SpansPoints(scene, axes, line, length, pixels))
                    {
                        return false;
                    }
                }

                return true;
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares the pixels of one line with the points that belong to it. A point exactly on an edge may round to either side of it.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="line">The column or row.</param>
    /// <param name="length">The number of columns or rows.</param>
    /// <param name="pixels">The pixels drawn.</param>
    /// <returns>Whether they show the points.</returns>
    private static bool SpansPoints(SignalScene scene, IAxes axes, int line, float length, Pixel[] pixels) =>
        IsSpan(scene, GetPositionsBehind(scene, axes, line, length, EdgeRounding, EdgeRounding), pixels)
        || IsSpan(scene, GetPositionsBehind(scene, axes, line, length, EdgeRounding, -EdgeRounding), pixels)
        || IsSpan(scene, GetPositionsBehind(scene, axes, line, length, -EdgeRounding, EdgeRounding), pixels)
        || IsSpan(scene, GetPositionsBehind(scene, axes, line, length, -EdgeRounding, -EdgeRounding), pixels);

    /// <summary>Checks pixels start, end and spread like the positions they stand for.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="behind">The positions, in the order they are drawn.</param>
    /// <param name="pixels">The pixels drawn.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsSpan(SignalScene scene, float[] behind, Pixel[] pixels)
    {
        var drawn = Array.ConvertAll(pixels, pixel => scene.Rotated ? pixel.X : pixel.Y);
        if (behind.Length == 0 || drawn.Length == 0)
        {
            return behind.Length == drawn.Length;
        }

        var startsAndEndsTogether = Math.Abs(drawn[0] - behind[0]) < Tolerance && Math.Abs(drawn[^1] - behind[^1]) < Tolerance;
        Array.Sort(drawn);
        Array.Sort(behind);
        return startsAndEndsTogether
            && Math.Abs(drawn[0] - behind[0]) < Tolerance
            && Math.Abs(drawn[^1] - behind[^1]) < Tolerance;
    }

    /// <summary>Looks at every point to find those that belong to one line.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="line">The column or row.</param>
    /// <param name="length">The number of columns or rows.</param>
    /// <param name="lowRounding">How far to move the lower edge.</param>
    /// <param name="highRounding">How far to move the higher edge.</param>
    /// <returns>The pixel position of each Y value, in the order they are drawn.</returns>
    private static float[] GetPositionsBehind(SignalScene scene, IAxes axes, int line, float length, double lowRounding, double highRounding)
    {
        var unit = (scene.End - scene.Start) / length;
        var from = scene.Start + (unit * line);
        var to = from + unit + (scene.Rotated ? unit * RowOverlap : 0);
        var lowest = Math.Min(from, to) + lowRounding;
        var highest = Math.Max(from, to) + highRounding;
        var behind = new List<float>();
        for (var index = scene.First; index <= scene.Last; index++)
        {
            var x = (scene.Xs[index] * scene.Scale) + scene.Offset;
            var y = (scene.Ys[index] * scene.Scale) - scene.Offset;
            if (x >= lowest && x < highest)
            {
                behind.Add(scene.Rotated ? axes.GetPixelX(y) : axes.GetPixelY(y));
            }
        }

        if (unit < 0)
        {
            behind.Reverse();
        }

        return [.. behind];
    }
}
