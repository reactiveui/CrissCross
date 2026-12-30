// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Passes the mouse and keyboard input of a drawing element to the plot control that owns it.</summary>
[System.Diagnostics.DebuggerDisplay("WpfPlotInput: {_control}")]
public sealed class WpfPlotInput
{
    /// <summary>The control that acts on the input.</summary>
    private readonly IWpfPlot _control;

    /// <summary>Initializes a new instance of the <see cref="WpfPlotInput"/> class.</summary>
    /// <param name="control">The control that acts on the input.</param>
    /// <exception cref="ArgumentNullException"><paramref name="control"/> is <see langword="null"/>.</exception>
    public WpfPlotInput(IWpfPlot control)
    {
        ArgumentExceptionHelper.ThrowIfNull(control);
        _control = control;
    }

    /// <summary>Stops listening to the input of one element and starts listening to another.</summary>
    /// <param name="previous">The element of the old template, if there was one.</param>
    /// <param name="next">The element of the new template, if it has one.</param>
    public void Move(UIElement? previous, UIElement? next)
    {
        if (previous is not null)
        {
            previous.MouseDown -= MouseDown;
            previous.MouseUp -= MouseUp;
            previous.MouseMove -= MouseMove;
            previous.MouseWheel -= MouseWheel;
            previous.KeyDown -= KeyDown;
            previous.KeyUp -= KeyUp;
            previous.LostMouseCapture -= LostFocus;
            previous.LostKeyboardFocus -= LostFocus;
        }

        if (next is null)
        {
            return;
        }

        next.MouseDown += MouseDown;
        next.MouseUp += MouseUp;
        next.MouseMove += MouseMove;
        next.MouseWheel += MouseWheel;
        next.KeyDown += KeyDown;
        next.KeyUp += KeyUp;
        next.LostMouseCapture += LostFocus;
        next.LostKeyboardFocus += LostFocus;
    }

    /// <summary>Handles a mouse button press on the drawing element.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The mouse event arguments.</param>
    private void MouseDown(object sender, MouseButtonEventArgs e)
    {
        _ = Keyboard.Focus(_control.Host);
        _control.UserInputProcessor.ProcessMouseDown(_control.Surface, e);
        _ = ((UIElement)sender).CaptureMouse();
    }

    /// <summary>Handles a mouse button release on the drawing element.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The mouse event arguments.</param>
    private void MouseUp(object sender, MouseButtonEventArgs e)
    {
        _control.UserInputProcessor.ProcessMouseUp(_control.Surface, e);
        ((UIElement)sender).ReleaseMouseCapture();
    }

    /// <summary>Handles mouse movement on the drawing element.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The mouse event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void MouseMove(object? sender, MouseEventArgs e) => _control.UserInputProcessor.ProcessMouseMove(_control.Surface, e);

    /// <summary>Handles mouse wheel input on the drawing element.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The mouse event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void MouseWheel(object? sender, MouseWheelEventArgs e) => _control.UserInputProcessor.ProcessMouseWheel(_control.Surface, e);

    /// <summary>Handles a key press on the drawing element.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The key event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void KeyDown(object? sender, KeyEventArgs e) => _control.UserInputProcessor.ProcessKeyDown(e);

    /// <summary>Handles a key release on the drawing element.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The key event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void KeyUp(object? sender, KeyEventArgs e) => _control.UserInputProcessor.ProcessKeyUp(e);

    /// <summary>Clears the input state when capture or focus is lost.</summary>
    /// <param name="sender">The drawing element.</param>
    /// <param name="e">The routed event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void LostFocus(object sender, RoutedEventArgs e) => _control.UserInputProcessor.ProcessLostFocus();
}
