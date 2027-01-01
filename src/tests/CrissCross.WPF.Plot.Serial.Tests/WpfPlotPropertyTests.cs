// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using CsCheck;
using SkiaSharp.Views.WPF;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the software drawn plot control over generated input.</summary>
public sealed class WpfPlotPropertyTests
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
                var control = new WpfPlot();
                var count = 0;
                control.UserInputProcessor.LostFocusAction = _ => count++;
                List<SKElement> elements = [];
                for (var i = 0; i < templates; i++)
                {
                    control.Template = new(typeof(WpfPlot)) { VisualTree = new(typeof(SKElement), RenderPartName) };
                    _ = control.ApplyTemplate();
                    elements.Add((SKElement)control.Template.FindName(RenderPartName, control));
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

    /// <summary>Checks refreshing is safe before and after the template, and there is no graphics context.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_GRContext_WorkWithAndWithoutATemplate()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[1, ChartGen.Longest],
            static applies =>
            {
                var control = new WpfPlot();
                foreach (var apply in applies)
                {
                    if (apply)
                    {
                        _ = control.ApplyTemplate();
                    }

                    control.Refresh();
                }

                return control.GRContext is null;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each key pressed and released on the control reaches the chart, in the order given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnKeyDownAndOnKeyUp_ReportEachKeyToTheChartInOrder()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[1, ChartGen.Longest],
            static presses =>
            {
                var control = new WpfPlot();
                Window window = new() { Content = control };
                window.Show();
                WpfPlotInputPropertyTests.Recorder recorder = new();
                control.UserInputProcessor.ClearResponses();
                control.UserInputProcessor.AddResponse(recorder);
                var source = PresentationSource.FromVisual(window)!;
                var isInOrder = true;
                foreach (var isPress in presses)
                {
                    var before = recorder.Actions.Count;
                    control.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.A) { RoutedEvent = isPress ? Keyboard.KeyDownEvent : Keyboard.KeyUpEvent });
                    var action = isPress ? typeof(CrissCross.Plot.Interactivity.UserActions.KeyDown) : typeof(CrissCross.Plot.Interactivity.UserActions.KeyUp);
                    isInOrder = isInOrder && recorder.Actions.Count == before + 1 && recorder.Actions[^1] == action;
                }

                window.Close();
                return isInOrder;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the drawing element is refused before any template, and is the element of the newest template after any number of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotFrameworkElement_IsTheElementOfTheNewestTemplate()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, ChartGen.Longest],
            static templates =>
            {
                var control = new WpfPlot();
                var isRight = IsRefused(control);
                for (var i = 0; i < templates; i++)
                {
                    control.Template = new(typeof(WpfPlot)) { VisualTree = new(typeof(SKElement), RenderPartName) };
                    _ = control.ApplyTemplate();
                    isRight = isRight && ReferenceEquals(((IWpfPlot)control).Surface, control.Template.FindName(RenderPartName, control));
                }

                return isRight && ReferenceEquals(((IWpfPlot)control).Host, control);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Says whether the drawing element of a control is refused because no template was applied.</summary>
    /// <param name="control">The control.</param>
    /// <returns>True if it was refused.</returns>
    private static bool IsRefused(WpfPlot control)
    {
        try
        {
            _ = ((IWpfPlot)control).Surface;
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}
