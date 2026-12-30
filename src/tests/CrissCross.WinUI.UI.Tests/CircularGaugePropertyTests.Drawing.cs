// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.CircularGauge;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.CircularGauge;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the drawing of <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The number of kinds of redraw.</summary>
    private const int Redraws = 3;

    /// <summary>The elements of the dial depend only on the settings, however often it is redrawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndRefreshDialRangeAndRefreshRangeIndicatorAndOnValueChanged_DrawTheSameDialAgain() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Int[0, Redraws - 1], Gen.Int[1, 8], static (redraw, divisions) => new RedrawAndDivisions(redraw, divisions)).Array[1, 10],
            static (panel, steps) =>
            {
                var gauge = new Subject();
                _ = ShownSamples.Place(panel, gauge);
                var root = TestWindow.Find<NativeGrid>(gauge, "LayoutRoot")!;
                Dictionary<double, int> drawn = new() { [gauge.MajorDivisionsCount] = root.Children.Count };
                foreach (var (redraw, divisions) in steps)
                {
                    switch (redraw)
                    {
                        case 0:
                        {
                            gauge.RefreshDialRange();
                            break;
                        }

                        case 1:
                        {
                            gauge.RefreshRangeIndicator();
                            break;
                        }

                        default:
                        {
                            gauge.MajorDivisionsCount = divisions;
                            gauge.Value = divisions;
                            break;
                        }
                    }

                    if (!drawn.TryAdd(gauge.MajorDivisionsCount, root.Children.Count) && drawn[gauge.MajorDivisionsCount] != root.Children.Count)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>A redraw and a number of divisions.</summary>
    /// <param name="Redraw">What is redrawn.</param>
    /// <param name="Divisions">The number of divisions.</param>
    private readonly record struct RedrawAndDivisions(int Redraw, int Divisions);
}
