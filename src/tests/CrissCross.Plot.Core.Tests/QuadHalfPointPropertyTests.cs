// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.PathStrategies;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>QuadHalfPoint</c>.</summary>
public sealed class QuadHalfPointPropertyTests
{
    /// <summary>The most points in a line.</summary>
    private const int MaximumCount = 8;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-3;

    /// <summary>How tightly a curve follows its points in the checks.</summary>
    private const double Tension = 0.4;

    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 20;

    /// <summary>Makes values, some of which are missing.</summary>
    private static readonly Gen<double> _values = Weighted.Choose(
        Weighted.Of(1, Gen.Const(double.NaN)),
        Weighted.Of(MaximumCount, Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value)));

    /// <summary>Checks every way to join points passes through all of them, and leaves a gap at each missing one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_JoinNeighboursOnly()
    {
        IPathStrategy[] strategies = [new Straight(), new CubicSpline(), new CubicSpline { Tension = Tension }, new QuadHalfPoint()];
        var checks = PropertyCheck.Holds(Gen.Select(_values.Array[0, MaximumCount], Gen.Int[0, strategies.Length - 1], Drawn.Of), input =>
        {
            var (ys, kind) = input;
            var pixels = new Pixel[ys.Length];
            for (var index = 0; index < pixels.Length; index++)
            {
                pixels[index] = new(index, ys[index]);
            }

            using var path = strategies[kind].GetPath(pixels);
            using var measure = new SKPathMeasure(path);
            var corners = path.Points;
            for (var index = 0; index < pixels.Length; index++)
            {
                var (joinsBefore, joinsAfter) = GetJoins(ys, index);
                var point = pixels[index].ToSKPoint();
                if ((joinsBefore || joinsAfter) && !Array.Exists(corners, corner => SKPoint.Distance(corner, point) < Tolerance))
                {
                    return false;
                }

                if (joinsAfter && !joinsBefore && SKPoint.Distance(measure.GetPosition(0), point) > Tolerance)
                {
                    return false;
                }

                if (!joinsBefore || joinsAfter)
                {
                    continue;
                }

                if (SKPoint.Distance(measure.GetPosition(measure.Length), point) > Tolerance)
                {
                    return false;
                }

                _ = measure.NextContour();
            }

            return measure.Length <= 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks which neighbours a point joins.</summary>
    /// <param name="ys">The values.</param>
    /// <param name="index">The index of the point.</param>
    /// <returns>Whether it joins the point before, and the point after.</returns>
    private static Drawn<bool, bool> GetJoins(double[] ys, int index)
    {
        var isThere = !double.IsNaN(ys[index]);
        return new(isThere && index > 0 && !double.IsNaN(ys[index - 1]), isThere && index < ys.Length - 1 && !double.IsNaN(ys[index + 1]));
    }
}
