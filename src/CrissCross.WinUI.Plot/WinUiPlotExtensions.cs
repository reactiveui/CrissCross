// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>Lets the input processor of a plot take WinUI pointer input.</summary>
internal static class WinUiPlotExtensions
{
    /// <summary>Lets the input processor take WinUI pointer input.</summary>
    /// <param name="processor">The input processor.</param>
    extension(Interactivity.UserInputProcessor processor)
    {
        /// <summary>Processes a pointer button going down.</summary>
        /// <param name="pixel">The position, in device pixels.</param>
        /// <param name="kind">What changed about the pointer.</param>
        /// <param name="modifiers">The modifier keys held.</param>
        internal void ProcessPointerPressed(Pixel pixel, PointerUpdateKind kind, VirtualKeyModifiers modifiers)
        {
            processor.SetModifierKeys(modifiers);
            processor.Process(WinUiPlotInput.ToPressedAction(kind, pixel));
        }

        /// <summary>Processes a pointer button going up.</summary>
        /// <param name="pixel">The position, in device pixels.</param>
        /// <param name="kind">What changed about the pointer.</param>
        /// <param name="modifiers">The modifier keys held.</param>
        internal void ProcessPointerReleased(Pixel pixel, PointerUpdateKind kind, VirtualKeyModifiers modifiers)
        {
            processor.SetModifierKeys(modifiers);
            processor.Process(WinUiPlotInput.ToReleasedAction(kind, pixel));
        }

        /// <summary>Processes a pointer move.</summary>
        /// <param name="pixel">The position, in device pixels.</param>
        /// <param name="modifiers">The modifier keys held.</param>
        internal void ProcessPointerMoved(Pixel pixel, VirtualKeyModifiers modifiers)
        {
            processor.SetModifierKeys(modifiers);
            processor.Process(new Interactivity.UserActions.MouseMove(pixel));
        }

        /// <summary>Processes a turn of the mouse wheel. A turn of zero is ignored.</summary>
        /// <param name="pixel">The position, in device pixels.</param>
        /// <param name="delta">The amount turned: above zero is away from the user.</param>
        /// <param name="modifiers">The modifier keys held.</param>
        internal void ProcessPointerWheel(Pixel pixel, int delta, VirtualKeyModifiers modifiers)
        {
            if (delta == 0)
            {
                return;
            }

            processor.SetModifierKeys(modifiers);
            processor.Process(PlotInputActions.Wheel(delta, pixel));
        }

        /// <summary>Makes the held modifier keys of the processor match the ones an event reports.</summary>
        /// <param name="modifiers">The modifier keys held.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void SetModifierKeys(VirtualKeyModifiers modifiers) =>
            PlotInputActions.SetModifierKeys(
                processor,
                (modifiers & VirtualKeyModifiers.Menu) != 0,
                (modifiers & VirtualKeyModifiers.Control) != 0,
                (modifiers & VirtualKeyModifiers.Shift) != 0);
    }
}
