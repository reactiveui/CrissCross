// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the OpenGL plot control over generated input.</summary>
public sealed class WpfPlotGLPropertyTests
{
    /// <summary>The rendering element's template part name.</summary>
    private const string RenderPartName = "PART_SKElement";

    /// <summary>Checks that after any number of new templates only the current element sends input.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_ListensToTheCurrentElementOnly()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, ChartGen.Longest],
            static templates =>
            {
                var control = new WpfPlotGL();
                var count = 0;
                control.UserInputProcessor.LostFocusAction = _ => count++;
                List<Border> elements = [];
                Border? current = null;
                for (var i = 0; i < templates; i++)
                {
                    // A template without the OpenGL element leaves the control with nothing of its own to listen to.
                    control.Template = new(typeof(WpfPlotGL)) { VisualTree = new(typeof(Border), RenderPartName) };
                    _ = control.ApplyTemplate();
                    Border next = new();
                    control.Input.Move(current, next);
                    current = next;
                    elements.Add(next);
                }

                var isOnlyCurrent = true;
                for (var i = 0; i < elements.Count; i++)
                {
                    count = 0;
                    elements[i].RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.LostMouseCaptureEvent });
                    isOnlyCurrent = isOnlyCurrent && count == (i == elements.Count - 1 ? 1 : 0);
                }

                return isOnlyCurrent;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks refreshing without a template is safe and there is no graphics context before drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_GRContext_WorkWithoutATemplate()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, ChartGen.Longest],
            static refreshes =>
            {
                var control = new WpfPlotGL();
                for (var i = 0; i < refreshes; i++)
                {
                    control.Refresh();
                }

                return control.GRContext is null;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the members that need no drawing element work, and the ones that do are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Menu_Reset_ShowContextMenu_SetCursor_OnKeyDown_OnKeyUp_NeedNoElement()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, ChartGen.Longest], Gen.Int[0, ChartGen.Longest], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (x, y, isPress) = input;

                // Showing the default template would create an OpenGL element, which no test can have.
                var control = new WpfPlotGL { Template = new(typeof(WpfPlotGL)) };
                Window window = new() { Content = control };
                window.Show();
                var isMenu = control.Menu is WpfPlotMenu;
                control.Menu = null;
                control.ShowContextMenu(new(x, y));
                WpfPlotBasePropertyTests.RecordingMenu menu = new();
                control.Menu = menu;
                control.ShowContextMenu(new(x, y));
                var isShown = menu.Shown.Count == 1;
                control.Menu = null;
                var first = control.Plot;
                control.Reset();
                var fresh = control.Plot;
                PlotModel given = new();
                control.Reset(given);
                control.SetCursor(CrissCross.Plot.Cursor.Hand);
                WpfPlotInputPropertyTests.Recorder recorder = new();
                control.UserInputProcessor.ClearResponses();
                control.UserInputProcessor.AddResponse(recorder);
                var routed = isPress ? Keyboard.KeyDownEvent : Keyboard.KeyUpEvent;
                control.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(window)!, 0, Key.A) { RoutedEvent = routed });
                var isRefused = IsRefused(() => _ = control.GetCurrentPlotPixelPosition())
                    && IsRefused(() => _ = control.GetPlotPixelPosition(new(Mouse.PrimaryDevice, 0)));
                var action = isPress ? typeof(CrissCross.Plot.Interactivity.UserActions.KeyDown) : typeof(CrissCross.Plot.Interactivity.UserActions.KeyUp);
                window.Close();
                return isMenu
                    && isShown
                    && control.Menu is null
                    && !ReferenceEquals(first, fresh)
                    && ReferenceEquals(control.Plot, given)
                    && control.Cursor == Cursors.Hand
                    && recorder.Actions.Count == 1
                    && recorder.Actions[0] == action
                    && isRefused;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Says whether a read is refused for want of a drawing element.</summary>
    /// <param name="read">The read.</param>
    /// <returns>True if it was refused.</returns>
    private static bool IsRefused(Action read)
    {
        try
        {
            read();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}
