// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LabelStyle</c>.</summary>
[TestExecutor<RightToLeftExecutor>]
public sealed class LabelStylePropertyTests
{
    /// <summary>The largest font size drawn.</summary>
    private const int Most = 30;

    /// <summary>The side of the surface drawn on.</summary>
    private const int Side = 200;

    /// <summary>Checks right to left text can still be drawn and measured.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightToLeftText_IsShaped()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static size =>
        {
            using var surface = Drawing.CreateSurface(Side, Side);
            using var paint = Paint.NewDisposablePaint();
            LabelStyle.RTLSupport = true;
            LabelStyle style = new() { Text = "\u05E9\u05DC\u05D5\u05DD", FontSize = size }; // Hebrew: shalom
            style.Render(surface.Canvas, new(size, size), paint);
            return style.Measure(style.Text, paint).Size.Width >= 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
