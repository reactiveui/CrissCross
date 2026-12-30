// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImageRect</c>.</summary>
public sealed partial class ImageRectPropertyTests
{
    /// <summary>Checks the limits are the rectangle and moving it redraws the picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rect_IsWhereThePictureGoes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var image = new ImageRect { Image = new(Ten, Ten, Colors.Black), Rect = new(0, input, 0, input) };
            _ = plot.Add.Plottable(image);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var limits = image.GetAxisLimits();
            var before = OwnCases.Bytes(plot);
            image.Rect = new(-input, 0, -input, 0);
            return Exactly.Same(limits.Right, input) && Exactly.Same(limits.Top, input) && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
