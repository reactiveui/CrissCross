// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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

/// <summary>Checks a color state keeps its three color models in step.</summary>
public sealed class ColorStatePropertyTests
{
    /// <summary>The allowed difference after a conversion and its inverse.</summary>
    private const double Tolerance = 1E-6;

    /// <summary>Generates any channel intensity.</summary>
    private static readonly Gen<double> Channel = Gen.Byte.Select(static value => value / (double)byte.MaxValue);

    /// <summary>Generates a color set from its RGB channels.</summary>
    private static readonly Gen<ColorState> States = Gen.Select(Channel, Channel, Channel, Channel, static (a, r, g, b) =>
    {
        ColorState state = default;
        state.SetARGB(a, r, g, b);
        return state;
    });

    /// <summary>Verifies setting the RGB channels keeps them as given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetARGB_KeepsTheChannels()
    {
        Gen.Select(Channel, Channel, Channel, Channel, Drawn.Of).Sample(static (a, r, g, b) =>
        {
            ColorState state = default;
            state.SetARGB(a, r, g, b);
            return DoubleComparison.AreClose(state.A, a)
                && DoubleComparison.AreClose(state.RGB_R, r)
                && DoubleComparison.AreClose(state.RGB_G, g)
                && DoubleComparison.AreClose(state.RGB_B, b);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the opacity keeps its value and leaves the channels alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues()
    {
        Gen.Select(States, Gen.Double[0D, 1D], Drawn.Of).Sample(static (state, value) =>
        {
            var changed = state;
            changed.A = value;
            return Math.Abs(changed.A - value) < Tolerance && IsNear(changed, state);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the HSV and HSL values of a color lead back to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedModels_LeadBackToTheSameColor()
    {
        States.Sample(static state =>
        {
            var fromHsv = state;
            fromHsv.HSV_H = state.HSV_H;
            var fromHsl = state;
            fromHsl.HSL_H = state.HSL_H;

            // Black and gray have undefined components, so only the channels are compared.
            return IsNear(fromHsv, state) && IsNear(fromHsl, state);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies writing one RGB channel changes only that channel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RgbChannels_AreIndependent()
    {
        Gen.Select(States, Channel, Drawn.Of).Sample(static (state, value) =>
        {
            var red = state;
            red.RGB_R = value;
            var green = state;
            green.RGB_G = value;
            var blue = state;
            blue.RGB_B = value;
            return IsNear(red, value, state.RGB_G, state.RGB_B)
                && IsNear(green, state.RGB_R, value, state.RGB_B)
                && IsNear(blue, state.RGB_R, state.RGB_G, value);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies equal states are equal and hash alike.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_FollowsEveryComponent()
    {
        Gen.Select(States, States, Drawn.Of).Sample(static (left, right) =>
        {
            var copy = left;
            var changed = left;
            changed.A = left.A + 1D;
            return left == copy
                && left.Equals((object)copy)
                && left.GetHashCode() == copy.GetHashCode()
                && left != changed
                && (left != right || IsNear(left, right));
        });

        await Task.CompletedTask;
    }

    /// <summary>The saturations and value agree with the channels they come from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HSV_VAndHSV_SAndHSL_S_FollowTheChannels()
    {
        Gen.Select(Channel, Channel, Channel, Drawn.Of).Sample(static (r, g, b) =>
        {
            ColorState state = default;
            state.SetARGB(1D, r, g, b);
            var high = Math.Max(r, Math.Max(g, b));
            var low = Math.Min(r, Math.Min(g, b));
            var spread = high - low;
            var hsvSaturation = spread > 0D ? spread / high : 0D;
            var hslSaturation = spread > 0D ? spread / (1D - Math.Abs(high + low - 1D)) : 0D;
            return Math.Abs(state.HSV_V - high) < Tolerance
                && Math.Abs(state.HSV_S - hsvSaturation) < Tolerance
                && Math.Abs(state.HSL_S - hslSaturation) < Tolerance;
        });

        await Task.CompletedTask;
    }

    /// <summary>A color state is not equal to something else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equals_WithSomethingElse_IsFalse()
    {
        object state = default(ColorState);

        await Assert.That(state.Equals("state")).IsFalse();
    }

    /// <summary>Says whether a state has these RGB channels.</summary>
    /// <param name="state">The state.</param>
    /// <param name="red">The expected red.</param>
    /// <param name="green">The expected green.</param>
    /// <param name="blue">The expected blue.</param>
    /// <returns>True when all three are near.</returns>
    private static bool IsNear(ColorState state, double red, double green, double blue) =>
        Math.Abs(state.RGB_R - red) < Tolerance && Math.Abs(state.RGB_G - green) < Tolerance && Math.Abs(state.RGB_B - blue) < Tolerance;

    /// <summary>Says whether two states have the same RGB channels.</summary>
    /// <param name="left">The first state.</param>
    /// <param name="right">The second state.</param>
    /// <returns>True when all three are near.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNear(ColorState left, ColorState right) => IsNear(left, right.RGB_R, right.RGB_G, right.RGB_B);
}
