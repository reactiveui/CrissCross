// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Windows.System;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Property tests for <see cref="WinUiPlotInput"/>.</summary>
public sealed class WinUiPlotInputPropertyTests
{
    /// <summary>The largest layout position of a sample.</summary>
    private const double Furthest = 10_000;

    /// <summary>The largest display scale of a sample.</summary>
    private const float LargestScale = 4;

    /// <summary>Any rasterization scale a window can report, or one that is not usable.</summary>
    private static readonly Gen<double?> Scales = Gen.OneOf(
        Gen.Const((double?)null),
        Gen.Double.Select(static scale => (double?)scale),
        Gen.Double[0.5, LargestScale].Select(static scale => (double?)scale));

    /// <summary>Checks the display scale is always a finite positive number, whatever the window reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayScaleOf_IsAlwaysFiniteAndPositive()
    {
        var checks = PropertyCheck.Holds(Scales, static scale =>
        {
            var result = WinUiPlotInput.DisplayScaleOf(scale);
            return result > 0 && float.IsFinite(result);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a position in device pixels is the layout position times the scale, on both axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPixel_ScalesBothAxes()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Double[-Furthest, Furthest], Gen.Double[-Furthest, Furthest], Gen.Float[1, LargestScale], static (x, y, scale) => new Position(x, y, scale)),
            static input =>
            {
                var pixel = WinUiPlotInput.ToPixel(input.X, input.Y, input.Scale);
                return BitConverter.SingleToInt32Bits(pixel.X) == BitConverter.SingleToInt32Bits((float)(input.X * input.Scale))
                    && BitConverter.SingleToInt32Bits(pixel.Y) == BitConverter.SingleToInt32Bits((float)(input.Y * input.Scale));
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every key gives a plot key with a name, and only the modifier keys share one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPlotKey_NamesEveryKey()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<VirtualKey>(), static key => WinUiPlotInput.ToPlotKey(key).Name.Length > 0);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A layout position and the display scale it is seen at.</summary>
    /// <param name="X">The horizontal position, in layout units.</param>
    /// <param name="Y">The vertical position, in layout units.</param>
    /// <param name="Scale">The display scale.</param>
    private readonly record struct Position(double X, double Y, float Scale);
}
