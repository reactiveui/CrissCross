// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.StarAxes;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>StarAxisDrawing</c>.</summary>
public sealed partial class StarAxisDrawingPropertyTests
{
    /// <summary>Checks the spokes are painted from the origin, none further than their length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderSpokes_ReachTheirLengthFromTheMiddle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[Two, Six], Gen.Int[Ten, Ten * Four], static (count, length) => new Pixel(count, length)), static input =>
        {
            LineStyle style = new() { Color = Colors.Black, Width = 1 };
            var origin = Pixel.Zero;
            var painted = AxisDrawingChecks.Painted(pack =>
            {
                pack.Plot.Axes.SetLimits(-1, 1, -1, 1);
                pack.CalculateLayout();
                var axes = new Axes { XAxis = pack.Plot.Axes.Bottom, YAxis = pack.Plot.Axes.Left, DataRect = pack.DataRect };
                origin = axes.GetPixel(Coordinates.Origin);
                StarAxisDrawing.RenderSpokes(pack, axes, style, input.Y, (int)input.X, 0);
            });
            var right = painted.Count > 0;
            foreach (var point in painted)
            {
                var across = point.X - origin.X;
                var up = point.Y - origin.Y;
                right &= Math.Sqrt((across * across) + (up * up)) <= input.Y + Two;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
