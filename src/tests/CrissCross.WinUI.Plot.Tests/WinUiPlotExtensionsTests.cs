// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Interactivity;
using Microsoft.UI.Input;
using Windows.System;
using PlotKeys = CrissCross.Plot.Interactivity.StandardKeys;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="WinUiPlotExtensions"/>.</summary>
public sealed class WinUiPlotExtensionsTests
{
    /// <summary>One notch of a mouse wheel.</summary>
    private const int Notch = 120;

    /// <summary>Every modifier key at once.</summary>
    private const VirtualKeyModifiers Every = VirtualKeyModifiers.Menu | VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift;

    /// <summary>The position of the sample pointer.</summary>
    private static readonly Pixel Pointer = new(1F, 1F);

    /// <summary>Checks the processor holds exactly the modifier keys an event reports.</summary>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(VirtualKeyModifiers.None)]
    [Arguments(VirtualKeyModifiers.Menu)]
    [Arguments(VirtualKeyModifiers.Control)]
    [Arguments(VirtualKeyModifiers.Shift)]
    [Arguments(VirtualKeyModifiers.Menu | VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift)]
    public async Task SetModifierKeys_HoldsTheGivenKeys(VirtualKeyModifiers modifiers)
    {
        UserInputProcessor processor = new(CrissCross.Plot.Testing.MockPlotControl.Create());
        processor.SetModifierKeys(Every);
        processor.SetModifierKeys(modifiers);

        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Alt)).IsEqualTo((modifiers & VirtualKeyModifiers.Menu) != 0);
        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Control)).IsEqualTo((modifiers & VirtualKeyModifiers.Control) != 0);
        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Shift)).IsEqualTo((modifiers & VirtualKeyModifiers.Shift) != 0);
    }

    /// <summary>Checks each kind of pointer input sets the modifier keys it carries before it is processed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerInput_CarriesItsModifierKeys()
    {
        UserInputProcessor processor = new(CrissCross.Plot.Testing.MockPlotControl.Create());

        processor.ProcessPointerPressed(Pointer, PointerUpdateKind.LeftButtonPressed, VirtualKeyModifiers.Control);
        var afterPress = processor.KeyState.IsPressed(PlotKeys.Control);
        processor.ProcessPointerMoved(Pointer, VirtualKeyModifiers.Shift);
        var afterMove = processor.KeyState.IsPressed(PlotKeys.Shift) && !processor.KeyState.IsPressed(PlotKeys.Control);
        processor.ProcessPointerReleased(Pointer, PointerUpdateKind.LeftButtonReleased, VirtualKeyModifiers.Menu);
        var afterRelease = processor.KeyState.IsPressed(PlotKeys.Alt) && !processor.KeyState.IsPressed(PlotKeys.Shift);
        processor.ProcessPointerWheel(Pointer, Notch, VirtualKeyModifiers.None);
        var afterWheelUp = !processor.KeyState.IsPressed(PlotKeys.Alt);
        processor.ProcessPointerWheel(Pointer, -Notch, VirtualKeyModifiers.Control);
        var afterWheelDown = processor.KeyState.IsPressed(PlotKeys.Control);

        await Assert.That(afterPress).IsTrue();
        await Assert.That(afterMove).IsTrue();
        await Assert.That(afterRelease).IsTrue();
        await Assert.That(afterWheelUp).IsTrue();
        await Assert.That(afterWheelDown).IsTrue();
    }

    /// <summary>Checks a wheel event that did not turn is ignored, modifier keys and all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProcessPointerWheel_IgnoresATurnOfZero()
    {
        UserInputProcessor processor = new(CrissCross.Plot.Testing.MockPlotControl.Create());

        processor.ProcessPointerWheel(Pointer, 0, VirtualKeyModifiers.Control);

        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Control)).IsFalse();
    }
}
