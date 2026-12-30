// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="PlotInputActions"/>.</summary>
public sealed class PlotInputActionsTests
{
    /// <summary>A pointer position on the plot.</summary>
    private static readonly Pixel Pointer = new(10F, 20F);

    /// <summary>Verifies that only a turn away from the user scrolls up.</summary>
    /// <param name="delta">How far the wheel turned.</param>
    /// <param name="scrollsUp">Whether the turn scrolls up.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(120D, true)]
    [Arguments(0.5D, true)]
    [Arguments(0D, false)]
    [Arguments(-120D, false)]
    public async Task Wheel_ScrollsUpOnlyForAPositiveTurn(double delta, bool scrollsUp)
    {
        var action = PlotInputActions.Wheel(delta, Pointer);

        await Assert.That(action is MouseWheelUp).IsEqualTo(scrollsUp);
        await Assert.That(action is MouseWheelDown).IsEqualTo(!scrollsUp);
    }

    /// <summary>Verifies that the keys given replace the keys held before, whichever they were.</summary>
    /// <param name="alt">Whether Alt is held.</param>
    /// <param name="control">Whether Control is held.</param>
    /// <param name="shift">Whether Shift is held.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false, false)]
    [Arguments(true, false, false)]
    [Arguments(false, true, false)]
    [Arguments(false, false, true)]
    [Arguments(true, true, true)]
    public async Task SetModifierKeys_HoldsExactlyTheGivenKeys(bool alt, bool control, bool shift)
    {
        UserInputProcessor processor = new(MockPlotControl.Create());
        PlotInputActions.SetModifierKeys(processor, true, true, true);

        PlotInputActions.SetModifierKeys(processor, alt, control, shift);

        await Assert.That(processor.KeyState.IsPressed(StandardKeys.Alt)).IsEqualTo(alt);
        await Assert.That(processor.KeyState.IsPressed(StandardKeys.Control)).IsEqualTo(control);
        await Assert.That(processor.KeyState.IsPressed(StandardKeys.Shift)).IsEqualTo(shift);
    }

    /// <summary>Verifies that a key that is not a modifier stays held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetModifierKeys_LeavesOtherKeysHeld()
    {
        Key other = new("A");
        UserInputProcessor processor = new(MockPlotControl.Create());
        processor.KeyState.Add(other);

        PlotInputActions.SetModifierKeys(processor, false, false, false);

        await Assert.That(processor.KeyState.IsPressed(other)).IsTrue();
        await Assert.That(processor.KeyState.PressedKeyCount).IsEqualTo(1);
    }
}
#endif
