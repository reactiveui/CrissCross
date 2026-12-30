// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.UI;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks properties of the work of the value converters.</summary>
public sealed class ConverterValuesPropertyTests
{
    /// <summary>What a height is divided by.</summary>
    private const double Divisor = 8D;

    /// <summary>The thickness for a height that is not usable.</summary>
    private const double Fallback = 12D;

    /// <summary>The rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>A thickness is always a number that layout accepts when the fallback is one.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ThicknessForHeight_IsAlwaysUsable()
    {
        Gen.Double.Sample(static height =>
        {
            var thickness = ConverterValues.ThicknessForHeight(height, Divisor, Fallback);
            return double.IsFinite(thickness) && thickness >= 0D;
        });

        await Task.CompletedTask;
    }

    /// <summary>A value made for the available size is not changed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Proportion_AtTheDesignSize_KeepsTheValue()
    {
        Gen.Select(Gen.Int[-10_000, 10_000], Gen.Int[1, 10_000], Drawn.Of).Sample(static (value, size) =>
            Math.Abs(ConverterValues.Proportion((double)value, (double)size, (double)size) - value) < Tolerance);

        await Task.CompletedTask;
    }

    /// <summary>The color of the brush made for a color is that color.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ColorOf_ReversesBrushOf() =>
        await Assert.That(static () => Gen.Byte.Array[4].Sample(
                static parts =>
                {
                    var color = Color.FromArgb(parts[0], parts[1], parts[2], parts[3]);
                    return (Color)ConverterValues.ColorOf(ConverterValues.BrushOf(color)) == color;
                },
                iter: 25,
                threads: 1)).ThrowsNothing();
}
