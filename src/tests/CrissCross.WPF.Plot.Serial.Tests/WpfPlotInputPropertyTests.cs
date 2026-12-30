// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CsCheck;
using SkiaSharp.Views.WPF;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Property tests for <see cref="WpfPlotInput"/>.</summary>
public sealed partial class WpfPlotInputPropertyTests
{
    /// <summary>The name of the template part the plot is drawn on.</summary>
    private const string RenderPartName = "PART_SKElement";

    /// <summary>Checks only the element moved to last is listened to, and the surface is the drawn element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Move_ListensToTheLastElementOnly_Surface_IsTheDrawnElement()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[1, ChartGen.Longest],
            static moves =>
            {
                var control = new PlotControl { Template = new(typeof(WpfPlot)) { VisualTree = new(typeof(SKElement), RenderPartName) } };
                _ = control.ApplyTemplate();
                IWpfPlot plot = control;
                WpfPlotInput input = new(plot);
                var count = 0;
                control.UserInputProcessor.LostFocusAction = _ => count++;
                Border element = new();
                UIElement? current = null;
                foreach (var attaches in moves)
                {
                    var next = attaches ? element : null;
                    input.Move(current, next);
                    current = next;
                }

                element.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.LostMouseCaptureEvent });
                return count == (current is null ? 0 : 1) && ReferenceEquals(plot.Surface, control.Template.FindName(RenderPartName, control));
            });

        await Assert.That(done).IsTrue();
    }
}
