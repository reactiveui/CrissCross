// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;

#if PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The parts of turning input into plot actions that are the same in every desktop UI framework.</summary>
internal static class PlotInputActions
{
    /// <summary>Gets the action for a turn of the mouse wheel.</summary>
    /// <param name="delta">How far the wheel turned. A turn away from the user is more than zero.</param>
    /// <param name="pixel">The position of the pointer on the plot.</param>
    /// <returns>A scroll up for a turn away from the user, and a scroll down for any other turn.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static IUserAction Wheel(double delta, Pixel pixel) => delta > 0 ? new MouseWheelUp(pixel) : new MouseWheelDown(pixel);

    /// <summary>Tells a plot which of Alt, Control and Shift are held, in place of what it knew before.</summary>
    /// <param name="processor">The input processor of the plot.</param>
    /// <param name="alt">Whether Alt is held.</param>
    /// <param name="control">Whether Control is held.</param>
    /// <param name="shift">Whether Shift is held.</param>
    internal static void SetModifierKeys(UserInputProcessor processor, bool alt, bool control, bool shift)
    {
        Hold(processor, StandardKeys.Alt, alt);
        Hold(processor, StandardKeys.Control, control);
        Hold(processor, StandardKeys.Shift, shift);
    }

    /// <summary>Records that one key is held, or that it is not.</summary>
    /// <param name="processor">The input processor of the plot.</param>
    /// <param name="key">The key.</param>
    /// <param name="isHeld">Whether the key is held.</param>
    private static void Hold(UserInputProcessor processor, Key key, bool isHeld)
    {
        processor.KeyState.Remove(key);
        if (isHeld)
        {
            processor.KeyState.Add(key);
        }
    }
}
#endif
