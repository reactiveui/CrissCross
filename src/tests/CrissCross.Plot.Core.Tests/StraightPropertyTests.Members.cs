// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Straight</c>.</summary>
public sealed class StraightPropertyTests
{
    /// <summary>Checks the path visits each pixel in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPath_GoesThroughEveryPoint()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Pixel(a, b)).Array[Two, Six], static input =>
        {
            using var path = new CrissCross.Plot.PathStrategies.Straight().GetPath(input);
            var points = path.Points;
            var right = points.Length == input.Length;
            for (var i = 0; right && i < input.Length; i++)
            {
                right = Exactly.Same(points[i].X, input[i].X) && Exactly.Same(points[i].Y, input[i].Y);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
