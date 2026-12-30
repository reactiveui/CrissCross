// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.UIExtensions;
#else
using CrissCross.WPF.UI.UIExtensions;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the behavior the colour sliders share.</summary>
public sealed class ColorPreviewSlidersPropertyTests
{
    /// <summary>The end of the range.</summary>
    private const int Maximum = 100;

    /// <summary>One notch of the wheel.</summary>
    private const int Notch = 120;

    /// <summary>The most stops drawn.</summary>
    private const int MostStops = 8;

    /// <summary>The wheel moves a slider by its small change and keeps it in range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPreviewMouseWheel_MovesWithinTheRange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Maximum], Gen.Int[1, Maximum], Gen.Bool, Drawn.Of).Sample(
                static (start, step, up) =>
                {
                    RgbColorSlider slider = new() { Minimum = 0, Maximum = Maximum, SmallChange = step, Value = start };
                    MouseWheelEventArgs args = new(Mouse.PrimaryDevice, 0, up ? Notch : -Notch) { RoutedEvent = UIElement.PreviewMouseWheelEvent };
                    ColorPreviewSliders.OnPreviewMouseWheel(slider, args);
                    return args.Handled && DoubleComparison.AreClose(slider.Value, Math.Clamp(start + (up ? step : -step), 0, Maximum));
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>A gradient holds exactly the stops it was last given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetGradient_ReplacesTheStops()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, MostStops], Gen.Int[0, MostStops], Drawn.Of).Sample(
                static (before, after) =>
                {
                    GradientStopCollection target = [];
                    var old = new List<GradientStop>();
                    var next = new List<GradientStop>();
                    for (var at = 0; at < before; at++)
                    {
                        old.Add(new(Colors.Red, at));
                    }

                    for (var at = 0; at < after; at++)
                    {
                        next.Add(new(Colors.Blue, at));
                    }

                    ColorPreviewSliders.SetGradient(target, old);
                    ColorPreviewSliders.SetGradient(target, next);
                    return target.Count == after && (after == 0 || target[0].Color == Colors.Blue);
                },
                threads: 1);
            return true;
        }
    }
}
