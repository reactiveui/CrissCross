// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Maps WPF input values to plot input.</summary>
internal static class PlotInputMapping
{
    /// <summary>Maps a WPF key to a plot key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="systemKey">The key held by a system key event, which is how WPF reports keys pressed with Alt.</param>
    /// <returns>The plot key.</returns>
    internal static Interactivity.Key ToPlotKey(Key key, Key systemKey)
    {
        var pressed = key == Key.System ? systemKey : key;

        return pressed switch
        {
            Key.LeftCtrl or Key.RightCtrl => Interactivity.StandardKeys.Control,
            Key.LeftAlt or Key.RightAlt => Interactivity.StandardKeys.Alt,
            Key.LeftShift or Key.RightShift => Interactivity.StandardKeys.Shift,
            _ => new Interactivity.Key(pressed.ToString()),
        };
    }

    /// <summary>Gets the action for a mouse button press.</summary>
    /// <param name="button">The button.</param>
    /// <param name="pixel">The pointer position.</param>
    /// <returns>The action.</returns>
    internal static Interactivity.IUserAction ToMouseDownAction(MouseButton button, Pixel pixel) =>
        button switch
        {
            MouseButton.Left => new Interactivity.UserActions.LeftMouseDown(pixel),
            MouseButton.Middle => new Interactivity.UserActions.MiddleMouseDown(pixel),
            MouseButton.Right => new Interactivity.UserActions.RightMouseDown(pixel),
            _ => new Interactivity.UserActions.Unknown(button.ToString(), "pressed"),
        };

    /// <summary>Gets the action for a mouse button release.</summary>
    /// <param name="button">The button.</param>
    /// <param name="pixel">The pointer position.</param>
    /// <returns>The action.</returns>
    internal static Interactivity.IUserAction ToMouseUpAction(MouseButton button, Pixel pixel) =>
        button switch
        {
            MouseButton.Left => new Interactivity.UserActions.LeftMouseUp(pixel),
            MouseButton.Middle => new Interactivity.UserActions.MiddleMouseUp(pixel),
            MouseButton.Right => new Interactivity.UserActions.RightMouseUp(pixel),
            _ => new Interactivity.UserActions.Unknown(button.ToString(), "released"),
        };

    /// <summary>Replaces the modifier keys that the processor holds as pressed.</summary>
    /// <param name="processor">The input processor.</param>
    /// <param name="mods">The modifier keys that are down.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void SetModifierKeys(Interactivity.UserInputProcessor processor, ModifierKeys mods) =>
        PlotInputActions.SetModifierKeys(
            processor,
            (mods & ModifierKeys.Alt) != 0,
            (mods & ModifierKeys.Control) != 0,
            (mods & ModifierKeys.Shift) != 0);
}
