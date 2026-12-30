// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the user's actions, the held keys and the responses that move a plot.</summary>
internal static class InteractionCases
{
    /// <summary>The largest value on an axis.</summary>
    internal const int Maximum = 100;

    /// <summary>The largest rounding error allowed, in data units.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The width of the control.</summary>
    internal const int Width = 400;

    /// <summary>The height of the control.</summary>
    internal const int Height = 300;

    /// <summary>The longest run of key changes tried.</summary>
    internal const int Changes = 20;

    /// <summary>The place of the right arrow, after the left arrow at zero.</summary>
    internal const int RightArrow = 1;

    /// <summary>The place of the down arrow, the first that moves up or down.</summary>
    internal const int DownArrow = 2;

    /// <summary>The place of the up arrow.</summary>
    internal const int UpArrow = 3;

    /// <summary>The choice of a large step, after a normal step at zero.</summary>
    internal const int LargeStep = 1;

    /// <summary>The choice of a fine step.</summary>
    internal const int FineStep = 2;

    /// <summary>A pixel that is on no plot.</summary>
    internal static readonly Pixel Outside = new(-Maximum, -Maximum);

    /// <summary>Backs <see cref="SampleKeys"/>.</summary>
    private static readonly Key[] _sampleKeys = [StandardKeys.Alt, StandardKeys.Control, StandardKeys.Shift, StandardKeys.A, new("Q")];

    /// <summary>Gets the keys tried.</summary>
    internal static Key[] SampleKeys => [.. _sampleKeys];

    /// <summary>Creates a control showing a line, drawn once.</summary>
    /// <returns>The control.</returns>
    internal static MockPlotControl Open()
    {
        var control = MockPlotControl.Create();
        control.Width = Width;
        control.Height = Height;
        _ = control.Plot.Add.Line(0, 0, 1, 1);
        control.Refresh();
        return control;
    }

    /// <summary>Holds the key for a step size.</summary>
    /// <param name="control">The control.</param>
    /// <param name="response">The response that names the keys and steps.</param>
    /// <param name="size">Zero for a normal step, one for a large step and two for a fine step.</param>
    /// <returns>The step in pixels.</returns>
    internal static float Hold(MockPlotControl control, KeyboardPanAndZoom response, int size)
    {
        if (size == 0)
        {
            return response.StepDistance;
        }

        var large = size == LargeStep;
        control.PressKey(large ? response.LargeStepKey : response.FineStepKey);
        return large ? response.LargeStepDistance : response.FineStepDistance;
    }

    /// <summary>Checks the state holds exactly the keys held.</summary>
    /// <param name="state">The state.</param>
    /// <param name="held">The names of the keys held.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Matches(KeyboardState state, HashSet<string> held)
    {
        var names = state.GetPressedKeyNames;
        var matches = state.PressedKeyCount == held.Count && held.SetEquals(names) && state.IsPressed(SampleKeys) == (held.Count > 0);
        foreach (var key in SampleKeys)
        {
            matches &= state.IsPressed(key) == held.Contains(key.Name) && state.IsPressed(key.Name) == held.Contains(key.Name);
        }

        return matches && (held.Count == 0 || state.ToString() == $"KeyState with {held.Count} pressed keys: {string.Join(", ", names)}");
    }

    /// <summary>Checks an action's description and time.</summary>
    /// <param name="action">The action.</param>
    /// <param name="device">The device.</param>
    /// <param name="description">The description.</param>
    /// <returns>Whether it matches.</returns>
    internal static bool Describes(IUserAction action, string device, string description)
    {
        var made = action.DateTime;
        action.DateTime = DateTime.UnixEpoch;
        return action.Device == device && action.Description == description && made > DateTime.UnixEpoch && action.DateTime == DateTime.UnixEpoch;
    }

    /// <summary>Checks a mouse button action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="pixel">Where it happened.</param>
    /// <param name="button">The button.</param>
    /// <param name="pressed">Whether it went down.</param>
    /// <returns>Whether it matches.</returns>
    internal static bool Clicks(IMouseButtonAction action, Pixel pixel, MouseButton button, bool pressed) =>
        action.Pixel == pixel && action.Button == button && action.IsPressed == pressed
        && Describes(action, $"mouse button {button}", pressed ? $"mouse button {button} pressed" : $"mouse button {button} released");

    /// <summary>Checks the six button actions.</summary>
    /// <param name="pixel">Where they happen.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Buttons(Pixel pixel) =>
        Clicks(new LeftMouseDown(pixel), pixel, StandardMouseButtons.Left, true)
        && Clicks(new LeftMouseUp(pixel), pixel, StandardMouseButtons.Left, false)
        && Clicks(new MiddleMouseDown(pixel), pixel, StandardMouseButtons.Middle, true)
        && Clicks(new MiddleMouseUp(pixel), pixel, StandardMouseButtons.Middle, false)
        && Clicks(new RightMouseDown(pixel), pixel, StandardMouseButtons.Right, true)
        && Clicks(new RightMouseUp(pixel), pixel, StandardMouseButtons.Right, false);

    /// <summary>Checks the two wheel actions.</summary>
    /// <param name="pixel">Where they happen.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Wheels(Pixel pixel)
    {
        var up = new MouseWheelUp(pixel);
        var down = new MouseWheelDown(pixel);
        return Drawn.Of(up.Pixel, down.Pixel, up.Button, down.Button) == Drawn.Of(pixel, pixel, StandardMouseButtons.Wheel, StandardMouseButtons.Wheel)
            && up.IsPressed && down.IsPressed
            && Describes(up, "mouse wheel", "mouse wheel up")
            && Describes(down, "mouse wheel", "mouse wheel down");
    }

    /// <summary>Checks the two key actions.</summary>
    /// <param name="key">The key.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Keys(Key key) =>
        new KeyDown(key).Key == key && new KeyUp(key).Key == key
        && Describes(new KeyDown(key), $"key {key.Name}", $"key {key.Name} pressed")
        && Describes(new KeyUp(key), $"key {key.Name}", $"key {key.Name} released");

    /// <summary>Finds which directions the drags are held to.</summary>
    /// <param name="processor">The processor.</param>
    /// <returns>The pan's locks and the zoom's locks.</returns>
    internal static Drawn<bool, bool, bool, bool> Locks(UserInputProcessor processor)
    {
        var pan = (MouseDragPan)new List<IUserActionResponse>(processor.UserActionResponses).Find(static response => response is MouseDragPan)!;
        var zoom = (MouseDragZoom)new List<IUserActionResponse>(processor.UserActionResponses).Find(static response => response is MouseDragZoom)!;
        return new(pan.LockY, pan.LockX, zoom.LockY, zoom.LockX);
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number expected.</param>
    /// <returns>Whether they match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance * Maximum;
}
