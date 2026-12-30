// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FixedDataArea</c>.</summary>
public sealed class FixedDataAreaPropertyTests
{
    /// <summary>Checks the data area is the one given, whatever the size of the figure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLayout_KeepsTheDataWhereAsked()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[Ten, Reach], Gen.Int[Ten, Reach], static (a, b) => new Pixel(a, b)), static input =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            var wanted = new PixelRect(input.X, input.X + input.Y, input.X + input.Y, input.X);
            var layout = new FixedDataArea(wanted).GetLayout(new(0, PictureSide * Two, PictureSide, 0), plot, paint);
            return layout.DataRect.Equals(wanted) && Exactly.Same(layout.FigureRect.Width, PictureSide * Two);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
