// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Plot;
using Actions = CrissCross.Plot.Interactivity.UserActions;
using PlotKeys = CrissCross.Plot.Interactivity.StandardKeys;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of <see cref="PlotInputMapping"/>.</summary>
public sealed class PlotInputMappingTests
{
    /// <summary>A pointer position.</summary>
    private static readonly Pixel Pointer = new(1F, 1F);

    /// <summary>Checks both keys of each modifier map to the one modifier.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPlotKey_GivesBothSidesOfAModifierOneKey()
    {
        using (Assert.Multiple())
        {
            await Assert.That(PlotInputMapping.ToPlotKey(Key.LeftCtrl, Key.None)).IsEqualTo(PlotKeys.Control);
            await Assert.That(PlotInputMapping.ToPlotKey(Key.RightCtrl, Key.None)).IsEqualTo(PlotKeys.Control);
            await Assert.That(PlotInputMapping.ToPlotKey(Key.LeftAlt, Key.None)).IsEqualTo(PlotKeys.Alt);
            await Assert.That(PlotInputMapping.ToPlotKey(Key.RightAlt, Key.None)).IsEqualTo(PlotKeys.Alt);
            await Assert.That(PlotInputMapping.ToPlotKey(Key.LeftShift, Key.None)).IsEqualTo(PlotKeys.Shift);
            await Assert.That(PlotInputMapping.ToPlotKey(Key.RightShift, Key.None)).IsEqualTo(PlotKeys.Shift);
        }
    }

    /// <summary>Checks any other key keeps its name, and a system key is read from the key it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPlotKey_KeepsTheNameOfOtherKeys()
    {
        var expected = new CrissCross.Plot.Interactivity.Key(nameof(Key.A));

        await Assert.That(PlotInputMapping.ToPlotKey(Key.A, Key.None)).IsEqualTo(expected);
        await Assert.That(PlotInputMapping.ToPlotKey(Key.System, Key.A)).IsEqualTo(expected);
    }

    /// <summary>Checks each mouse button gives its own press and release actions.</summary>
    /// <param name="button">The button.</param>
    /// <param name="press">The expected press action.</param>
    /// <param name="release">The expected release action.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(MouseButton.Left, typeof(Actions.LeftMouseDown), typeof(Actions.LeftMouseUp))]
    [Arguments(MouseButton.Middle, typeof(Actions.MiddleMouseDown), typeof(Actions.MiddleMouseUp))]
    [Arguments(MouseButton.Right, typeof(Actions.RightMouseDown), typeof(Actions.RightMouseUp))]
    [Arguments(MouseButton.XButton1, typeof(Actions.Unknown), typeof(Actions.Unknown))]
    public async Task ToMouseAction_DependsOnTheButton(MouseButton button, Type press, Type release)
    {
        await Assert.That(PlotInputMapping.ToMouseDownAction(button, Pointer).GetType()).IsEqualTo(press);
        await Assert.That(PlotInputMapping.ToMouseUpAction(button, Pointer).GetType()).IsEqualTo(release);
    }

    /// <summary>Checks only a turn away from the user scrolls up.</summary>
    /// <param name="delta">The amount turned.</param>
    /// <param name="expected">The expected action.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(120, typeof(Actions.MouseWheelUp))]
    [Arguments(0, typeof(Actions.MouseWheelDown))]
    [Arguments(-120, typeof(Actions.MouseWheelDown))]
    public async Task ToMouseWheelAction_ScrollsUpOnlyForAPositiveTurn(int delta, Type expected) =>
        await Assert.That(PlotInputActions.Wheel(delta, Pointer).GetType()).IsEqualTo(expected);

    /// <summary>Checks the held modifier keys are exactly the ones given.</summary>
    /// <param name="mods">The modifier keys that are down.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ModifierKeys.None)]
    [Arguments(ModifierKeys.Alt)]
    [Arguments(ModifierKeys.Control)]
    [Arguments(ModifierKeys.Shift)]
    [Arguments(ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Shift)]
    public async Task SetModifierKeys_HoldsTheGivenKeys(ModifierKeys mods)
    {
        var processor = new CrissCross.Plot.Interactivity.UserInputProcessor(CrissCross.Plot.Testing.MockPlotControl.Create());
        PlotInputMapping.SetModifierKeys(processor, ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Shift);

        PlotInputMapping.SetModifierKeys(processor, mods);

        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Alt)).IsEqualTo((mods & ModifierKeys.Alt) != 0);
        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Control)).IsEqualTo((mods & ModifierKeys.Control) != 0);
        await Assert.That(processor.KeyState.IsPressed(PlotKeys.Shift)).IsEqualTo((mods & ModifierKeys.Shift) != 0);
    }
}
