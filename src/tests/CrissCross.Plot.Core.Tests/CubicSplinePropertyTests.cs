// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.RenderCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CubicSpline</c>.</summary>
public sealed partial class CubicSplinePropertyTests
{
    /// <summary>Checks every path strategy makes a path that reaches the first and last points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PathStrategies_JoinTheirPoints()
    {
        var checks = PropertyCheck.Holds(SampleRange, static input =>
        {
            var (low, high) = input;
            Pixel[] pixels = [new(0, low), new(low, high), new(high, low), new(high + low, high)];
            IPathStrategy[] strategies = [new PathStrategies.Straight(), new PathStrategies.QuadHalfPoint(), new PathStrategies.CubicSpline()];
            var ok = true;
            foreach (var strategy in strategies)
            {
                using var path = strategy.GetPath(pixels);
                ok &= RenderCases.Near(path.Points[0].X, 0) && RenderCases.Near(path.LastPoint.X, high + low) && RenderCases.Near(path.LastPoint.Y, high);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
