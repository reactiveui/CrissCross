// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CrissCross.Plot;
using CsCheck;
using SkiaSharp;
using Interactivity = CrissCross.Plot.Interactivity;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks what the plot controls do with the input and paint events of their drawing element.</summary>
public sealed partial class WpfPlotInputPropertyTests
{
    /// <summary>The rendering element's template part name.</summary>
    private const string RenderPartNameForEvent = "PART_SKElement";

    /// <summary>The side of a shown test window and of a painted surface.</summary>
    private const int Side = 200;

    /// <summary>The largest rounding difference between a drawn size and a surface size.</summary>
    private const float Rounding = 0.001F;

    /// <summary>The number of quarters in a canvas scale of one.</summary>
    private const int WholeScale = 4;

    /// <summary>The number of quarters in a canvas scale of two.</summary>
    private const int DoubleScale = 8;

    /// <summary>The lowest cursor number that no cursor has.</summary>
    private const int FirstUnknownCursor = 100;

    /// <summary>The highest generated cursor number.</summary>
    private const int LastUnknownCursor = 200;

    /// <summary>An input event raised on the drawing element.</summary>
    private enum InputStep
    {
        /// <summary>A button press.</summary>
        Press = 0,

        /// <summary>A button release.</summary>
        Release = 1,

        /// <summary>A pointer movement.</summary>
        Move = 2,

        /// <summary>A turn of the wheel.</summary>
        Wheel = 3,

        /// <summary>A key press.</summary>
        KeyPress = 4,

        /// <summary>A key release.</summary>
        KeyRelease = 5,
    }

    /// <summary>Checks each event of the drawing element reaches the input processor as the matching action.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawingElementEvents_BecomePlotActions()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<InputStep>(), Gen.Int[(int)MouseButton.Left, (int)MouseButton.XButton2], Gen.Bool, Drawn.Of).Array[1, ChartGen.Longest],
            static steps =>
            {
                var control = new PlotControl();
                Window window = new() { Width = Side, Height = Side, Content = control };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var element = (UIElement)control.Template.FindName(RenderPartNameForEvent, control);
                    Recorder recorder = new();
                    control.UserInputProcessor.ClearResponses();
                    control.UserInputProcessor.AddResponse(recorder);

                    // A desktop takes the mouse capture back after a raised press, and the usual reset would empty the recorder.
                    control.UserInputProcessor.LostFocusAction = static _ => { };
                    List<Type> expected = [];
                    foreach (var (step, button, isUp) in steps)
                    {
                        Raise(element, PresentationSource.FromVisual(window)!, step, (MouseButton)button, isUp, expected);
                    }

                    return HoldsInOrder(recorder.Actions, expected)
                        ? true
                        : throw new InvalidOperationException($"Got {string.Join(',', recorder.Actions)} for {string.Join(',', expected)}");
                }
                finally
                {
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a refresh asked from another thread redraws the element on the thread of the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_FromAnotherThread_RedrawsLater()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, ChartGen.Longest],
            static refreshes =>
            {
                var control = new PlotControl();
                Window window = new() { Width = Side, Height = Side, Content = control };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var element = (UIElement)control.Template.FindName(RenderPartNameForEvent, control);
                    var wasArranged = element.IsArrangeValid;
                    Thread other = new(() =>
                    {
                        for (var i = 0; i < refreshes; i++)
                        {
                            control.Refresh();
                        }
                    });
                    other.Start();
                    other.Join();
                    var isUntouched = element.IsArrangeValid;
                    control.Dispatcher.Invoke(static () => { }, DispatcherPriority.Normal);
                    return wasArranged && isUntouched && !element.IsArrangeValid;
                }
                finally
                {
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a paint draws the plot over exactly the surface, also when the canvas is scaled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlPaint_DrawsThePlot()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[1, Side], Gen.Int[1, Side], Gen.Int[WholeScale, DoubleScale], Drawn.Of),
            static size =>
            {
                var (width, height, quarters) = size;
                return Fills(width, height, (float)quarters / WholeScale);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a small surface is not drawn a pixel larger on each side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_SmallSurface_DrawsNoLargerThanTheSurface()
    {
        const int Width = 3;
        const int Height = 26;

        var fills = Fills(Width, Height, 1);

        await Assert.That(fills).IsTrue();
    }

    /// <summary>Checks a cursor that does not exist is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetCursor_RefusesAnUnknownCursor()
    {
        var done = await ChartGen.Holds(
            Gen.Int[FirstUnknownCursor, LastUnknownCursor],
            static number =>
            {
                var control = new PlotControl();
                try
                {
                    control.SetCursor((CrissCross.Plot.Cursor)number);
                    return false;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return true;
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Paints a plot on a surface held in memory and checks the size of the drawing.</summary>
    /// <param name="width">The width of the surface in pixels.</param>
    /// <param name="height">The height of the surface in pixels.</param>
    /// <param name="scale">The scale of the canvas, as an element sets for a high DPI display.</param>
    /// <returns>True if the drawing covers the surface and no more.</returns>
    private static bool Fills(int width, int height, float scale)
    {
        var control = new PlotControl();
        using var surface = SKSurface.Create(new SKImageInfo(width, height));
        surface.Canvas.Scale(scale);
        WpfPlotOperations.Paint(control.Multiplot, surface.Canvas);
        var drawn = control.Plot.RenderManager.LastRender.FigureRect;
        return Math.Abs((drawn.Width * scale) - width) < Rounding && Math.Abs((drawn.Height * scale) - height) < Rounding;
    }

    /// <summary>Checks the expected actions all arrived in order. A desktop also reports pointer movement of its own.</summary>
    /// <param name="actual">The actions that arrived.</param>
    /// <param name="expected">The actions that the raised events stand for.</param>
    /// <returns>True if nothing else arrived but pointer movement.</returns>
    private static bool HoldsInOrder(List<Type> actual, List<Type> expected)
    {
        var next = 0;
        foreach (var action in actual)
        {
            if (next < expected.Count && action == expected[next])
            {
                next++;
            }
            else if (action != typeof(Interactivity.UserActions.MouseMove))
            {
                return false;
            }
        }

        return next == expected.Count;
    }

    /// <summary>Raises one input event and notes the actions it should become.</summary>
    /// <param name="element">The drawing element.</param>
    /// <param name="source">The window that keys come from.</param>
    /// <param name="step">The kind of event.</param>
    /// <param name="button">The mouse button of a press or release.</param>
    /// <param name="isUp">Whether the wheel turns away from the user.</param>
    /// <param name="expected">Receives the action types.</param>
    private static void Raise(UIElement element, PresentationSource source, InputStep step, MouseButton button, bool isUp, List<Type> expected)
    {
        switch (step)
        {
            case InputStep.Press:
            {
                element.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button) { RoutedEvent = Mouse.MouseDownEvent });
                expected.Add(PlotInputMapping.ToMouseDownAction(button, default).GetType());
                return;
            }

            case InputStep.Release:
            {
                element.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button) { RoutedEvent = Mouse.MouseUpEvent });
                expected.Add(PlotInputMapping.ToMouseUpAction(button, default).GetType());
                return;
            }

            case InputStep.Move:
            {
                element.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });
                expected.Add(typeof(Interactivity.UserActions.MouseMove));
                return;
            }

            case InputStep.Wheel:
            {
                var delta = isUp ? Mouse.MouseWheelDeltaForOneLine : -Mouse.MouseWheelDeltaForOneLine;
                element.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice, 0, delta) { RoutedEvent = Mouse.MouseWheelEvent });
                expected.Add(PlotInputActions.Wheel(delta, default).GetType());
                return;
            }

            default:
            {
                var isPress = step == InputStep.KeyPress;
                element.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.A) { RoutedEvent = isPress ? Keyboard.KeyDownEvent : Keyboard.KeyUpEvent });

                // The element handles the key, and it then reaches the control that holds the element.
                var action = isPress ? typeof(Interactivity.UserActions.KeyDown) : typeof(Interactivity.UserActions.KeyUp);
                expected.Add(action);
                expected.Add(action);
                return;
            }
        }
    }

    /// <summary>Notes the type of every action that reaches the processor.</summary>
    internal sealed class Recorder : Interactivity.IUserActionResponse
    {
        /// <summary>Gets the action types, in order.</summary>
        internal List<Type> Actions { get; } = [];

        /// <inheritdoc/>
        public Interactivity.ResponseInfo Execute(IPlotControl plotControl, Interactivity.IUserAction userActions, Interactivity.KeyboardState keys)
        {
            Actions.Add(userActions.GetType());
            return Interactivity.ResponseInfo.NoActionRequired;
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void ResetState(IPlotControl plotControl) => Actions.Clear();
    }
}
