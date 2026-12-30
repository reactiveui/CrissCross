// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
using Color = System.Windows.Media.Color;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>ColorExtensions</c> that need WPF.</summary>
public sealed partial class ColorExtensionsPropertyTests
{
    /// <summary>Verifies an adjustment past 100 points is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_OutsideTheRange_Throws()
    {
        Gen.Select(
                Gen.OneOf(Gen.Float[Percent + Tolerance, Percent * Percent], Gen.Float[-Percent * Percent, -Percent - Tolerance]),
                Gen.Int[0, AdjustmentCount - 1],
                Drawn.Of)
            .Sample(static (factor, which) =>
            {
                try
                {
                    Adjust(Colors.Teal, factor, which);
                    return false;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return true;
                }
            });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a brush keeps the color and the asked opacity.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToBrush_KeepsTheColor()
    {
        Gen.Select(AnyColor, Gen.Double[0D, 1D], Drawn.Of).Sample(static (color, opacity) =>
            color.ToBrush().Color == color
            && color.ToBrush(opacity) is { } brush
            && brush.Color == color
            && DoubleComparison.AreClose(brush.Opacity, opacity));

        await Task.CompletedTask;
    }

    /// <summary>Calls one of the adjustment members with the factor.</summary>
    /// <param name="color">The color.</param>
    /// <param name="factor">The factor.</param>
    /// <param name="which">Which member and argument to use.</param>
    private static void Adjust(Color color, float factor, int which)
    {
        Func<Color>[] adjustments =
        [
            () => color.UpdateLuminance(factor),
            () => color.UpdateSaturation(factor),
            () => color.UpdateBrightness(factor),
            () => color.Update(factor, 0F, 0F),
            () => color.Update(0F, factor, 0F),
            () => color.Update(0F, 0F, factor),
        ];
        _ = adjustments[which]();
    }
}
