// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the rules of <see cref="PlotInputActions"/> over generated input.</summary>
public sealed class PlotInputActionsPropertyTests
{
    /// <summary>The largest wheel turn tried.</summary>
    private const double LargestTurn = 1_000;

    /// <summary>The most key states applied in one run.</summary>
    private const int MostStates = 8;

    /// <summary>The number of inputs tried.</summary>
    private const int Iterations = 500;

    /// <summary>Checks that the sign of a wheel turn alone chooses the scroll direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_DependsOnlyOnTheSign()
    {
        var tried = 0;

        Gen.Double[-LargestTurn, LargestTurn].Sample(
            delta =>
            {
                _ = Interlocked.Increment(ref tried);
                return PlotInputActions.Wheel(delta, default) is MouseWheelUp == delta > 0;
            },
            iter: Iterations);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>Checks that any run of key states leaves exactly the last one held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetModifierKeys_KeepsOnlyTheLastState()
    {
        var tried = 0;

        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, static (alt, control, shift) => new HeldKeys(alt, control, shift)).Array[1, MostStates].Sample(
            states =>
            {
                _ = Interlocked.Increment(ref tried);
                UserInputProcessor processor = new(MockPlotControl.Create());
                foreach (var state in states)
                {
                    PlotInputActions.SetModifierKeys(processor, state.Alt, state.Control, state.Shift);
                }

                var last = states[^1];
                return processor.KeyState.IsPressed(StandardKeys.Alt) == last.Alt
                    && processor.KeyState.IsPressed(StandardKeys.Control) == last.Control
                    && processor.KeyState.IsPressed(StandardKeys.Shift) == last.Shift;
            },
            iter: Iterations);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>The modifier keys held at one moment.</summary>
    /// <param name="Alt">Whether Alt is held.</param>
    /// <param name="Control">Whether Control is held.</param>
    /// <param name="Shift">Whether Shift is held.</param>
    private readonly record struct HeldKeys(bool Alt, bool Control, bool Shift);
}
#endif
