// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the color that <c>ReplacedColorComponent</c> gives for each replaced component.</summary>
public sealed class ReplacedColorComponentTests
{
    /// <summary>The allowed difference between two conversions of one color.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>The degrees in a turn of the color wheel.</summary>
    private const double FullTurn = 360D;

    /// <summary>The red of the color used by the examples.</summary>
    private const double Red = 0.2D;

    /// <summary>The green of the color used by the examples.</summary>
    private const double Green = 0.4D;

    /// <summary>The blue of the color used by the examples.</summary>
    private const double Blue = 0.6D;

    /// <summary>Generates any channel intensity.</summary>
    private static readonly Gen<double> Channel = Gen.Byte.Select(static value => value / (double)byte.MaxValue);

    /// <summary>Generates a color set from its RGB channels.</summary>
    private static readonly Gen<ColorState> States = Gen.Select(Channel, Channel, Channel, static (r, g, b) =>
    {
        ColorState state = default;
        state.SetARGB(1D, r, g, b);
        return state;
    });

    /// <summary>A name that is no component leaves the current color.</summary>
    /// <param name="isHsl">Whether the components are those of HSL.</param>
    /// <param name="component">A name the model does not have.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, "V")]
    [Arguments(false, "L")]
    [Arguments(true, "")]
    public async Task ToRgb_AnotherName_GivesTheCurrentColor(bool isHsl, string component)
    {
        ColorState state = default;
        state.SetARGB(1D, Red, Green, Blue);

        var rgb = ReplacedColorComponent.ToRgb(state, isHsl, component, FullTurn, 1D);

        await Assert.That(rgb).IsEqualTo(new(Red, Green, Blue));
    }

    /// <summary>Each component name replaces that component alone, in HSL and in HSV.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToRgb_AComponent_ReplacesThatComponentAlone()
    {
        const int lastComponent = 2;
        Gen.Select(States, Gen.Bool, Gen.Int[0, lastComponent], Gen.Double[0D, 1D], Drawn.Of).Sample(
            static (state, isHsl, index, fraction) =>
            {
                string[] names = isHsl ? ["H", "S", "L"] : ["H", "S", "V"];
                double[] values = isHsl ? [state.HSL_H, state.HSL_S, state.HSL_L] : [state.HSV_H, state.HSV_S, state.HSV_V];
                var hue = fraction * FullTurn;
                values[index] = index == 0 ? hue : fraction;
                var first = values[0];
                var second = values[1];
                var third = values[^1];
                var model = isHsl ? ColorSpaceHelper.HslToRgb(first, second, third) : ColorSpaceHelper.HsvToRgb(first, second, third);

                var actual = ReplacedColorComponent.ToRgb(state, isHsl, names[index], hue, fraction);

                return Math.Abs(actual.First - model.First) < Tolerance
                    && Math.Abs(actual.Second - model.Second) < Tolerance
                    && Math.Abs(actual.Third - model.Third) < Tolerance;
            });

        await Task.CompletedTask;
    }
}
