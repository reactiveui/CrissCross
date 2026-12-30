// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="LabelStyleState"/> through the style that holds it.</summary>
public sealed class LabelStyleStatePropertyTests
{
    /// <summary>The furthest a label is drawn from zero.</summary>
    private const int Reach = 100;

    /// <summary>The side of the drawing.</summary>
    private const int Side = 200;

    /// <summary>Checks the area moves with the place the label is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_RemembersTheLastPlace()
    {
        var at = Gen.Int[0, Reach];
        var checks = PropertyCheck.Holds(Gen.Select(at, at, at, Drawn.Of), static run =>
        {
            var (first, second, down) = run;
            LabelStyle style = new() { Text = "label" };
            using var surface = Drawing.CreateSurface(Side, Side);
            using var paint = Paint.NewDisposablePaint();
            style.Render(surface.Canvas, new(first, down), paint);
            var before = new LabelStyleState(style.LastRenderPixelRect);
            style.Render(surface.Canvas, new(second, down), paint);
            var after = new LabelStyleState(style.LastRenderPixelRect);
            return Math.Abs(after.LastRenderPixelRect.Left - before.LastRenderPixelRect.Left - (second - first)) < 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
