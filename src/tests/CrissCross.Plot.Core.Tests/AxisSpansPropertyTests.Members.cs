// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisSpans</c>.</summary>
public sealed partial class AxisSpansPropertyTests
{
    /// <summary>Checks the span is filled within its rectangle and nowhere else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Draw_PaintsInsideTheRectangle()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[Ten, Ten * Four], Gen.Int[Ten, Ten * Four], static (a, b) => new Pixel(a, b)), static input =>
        {
            FillStyle fill = new() { Color = Colors.Black };
            LineStyle line = new() { Color = Colors.Black, Width = 1 };
            var rect = new PixelRect(input.X, input.X + input.Y, input.X + input.Y, input.X);
            var painted = AxisDrawingChecks.Painted(pack => AxisSpans.Draw(pack, rect, fill, line));
            var right = painted.Count >= (rect.Width - 1) * (rect.Height - 1);
            foreach (var point in painted)
            {
                right &= point.X >= rect.Left - 1 && point.X <= rect.Right + 1 && point.Y >= rect.Top - 1 && point.Y <= rect.Bottom + 1;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
