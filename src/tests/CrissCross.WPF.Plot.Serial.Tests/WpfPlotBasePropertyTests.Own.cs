// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks what a plot control that a user derives from the base class gets from it.</summary>
public sealed partial class WpfPlotBasePropertyTests
{
    /// <summary>Checks a derived control starts with a plot, a menu and the scale of the display, and keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OwnControl_StartsReadyAndKeepsWhatItIsGiven()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[-LargestPosition, LargestPosition], Gen.Float[0.5F, 4F], Drawn.Of),
            static input =>
            {
                var (position, scale) = input;
                OwnPlotControl control = new();
                IWpfPlot plot = control;
                var isReady = control.Focusable
                    && control.GRContext is null
                    && control.Menu is WpfPlotMenu
                    && ReferenceEquals(control.Plot.PlotControl, control)
                    && ReferenceEquals(control.Multiplot.Subplots.GetPlot(0), control.Plot)
                    && control.DisplayScale.CompareTo((float)VisualTreeHelper.GetDpi(control).DpiScaleX) == 0
                    && ReferenceEquals(plot.Host, control)
                    && ReferenceEquals(plot.Surface, control.Element);

                control.DisplayScale = scale;
                control.SetCursor(CrissCross.Plot.Cursor.Hand);
                control.Menu = null;
                control.ShowContextMenu(new(position, position));
                RecordingMenu menu = new();
                control.Menu = menu;
                control.ShowContextMenu(new(position, position));
                control.Reset();
                PlotModel given = new();
                control.Reset(given);
                var before = control.Refreshes;
                plot.Refresh();

                return isReady
                    && control.Refreshes == before + 1
                    && control.DisplayScale.CompareTo(scale) == 0
                    && ReferenceEquals(control.Cursor, Cursors.Hand)
                    && menu.Shown.Count == 1
                    && menu.Shown[0] == new CrissCross.Plot.Pixel(position, position)
                    && ReferenceEquals(control.Plot, given)
                    && ReferenceEquals(control.Multiplot.Subplots.GetPlot(0), given);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the keys, the pointer and the drawing element of a derived control reach its chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OwnControl_SendsItsInputToTheChart()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[1, ChartGen.Longest],
            static presses =>
            {
                OwnPlotControl control = new();
                Window window = new() { Content = control };
                window.Show();
                try
                {
                    WpfPlotInputPropertyTests.Recorder recorder = new();
                    control.UserInputProcessor.ClearResponses();
                    control.UserInputProcessor.AddResponse(recorder);
                    var source = PresentationSource.FromVisual(window)!;
                    foreach (var isPress in presses)
                    {
                        control.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.A) { RoutedEvent = isPress ? Keyboard.KeyDownEvent : Keyboard.KeyUpEvent });
                    }

                    var lost = 0;
                    control.UserInputProcessor.LostFocusAction = _ => lost++;
                    control.Input.Move(null, control.Element);
                    control.Element.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.LostMouseCaptureEvent });

                    var pointer = control.Element.ToPixel(Mouse.GetPosition(control.Element));
                    return recorder.Actions.Count == presses.Length
                        && lost == 1
                        && control.GetCurrentPlotPixelPosition() == pointer
                        && control.GetPlotPixelPosition(new(Mouse.PrimaryDevice, 0)) == pointer
                        && !control.Redraw.IsQueued;
                }
                finally
                {
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }
}
