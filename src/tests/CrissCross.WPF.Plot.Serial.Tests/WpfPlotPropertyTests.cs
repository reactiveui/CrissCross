// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
}
