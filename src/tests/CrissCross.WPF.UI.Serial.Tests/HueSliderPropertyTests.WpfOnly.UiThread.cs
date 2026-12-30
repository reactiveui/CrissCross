// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>HueSlider</c>.</summary>
public sealed partial class HueSliderPropertyTests
{
    /// <summary>Verifies a position reads as its direction from the center, half a turn on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueAt_ReadsTheDirectionOfThePosition()
    {
        Gen.Select(Gen.Double[-Math.PI, Math.PI], Gen.Double[1, 500], Gen.Double[1, 500], Drawn.Of).Sample(static (angle, width, height) =>
        {
            const double Half = 180D;
            const double Tolerance = 0.001;
            Point position = new(Math.Cos(angle) * width, Math.Sin(angle) * height);
            var hue = HueSlider.HueAt(position, width, height);
            return hue is { } read && Math.Abs(read - ((angle * Half / Math.PI) + Half)) < Tolerance;
        });
        await Assert.That(HueSlider.HueAt(default, 1, 1)).IsNull();
    }

    /// <summary>Verifies the wheel steps the hue round the circle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_StepsRoundTheCircle()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Notch = 120;
            const double Turn = 360D;
            var slider = new HueSlider();
            var circle = Circle(slider);
            Gen.Select(Gen.Int[0, 359], Gen.Int[-5, 5], Drawn.Of).Sample(
                (start, notches) =>
                {
                    slider.Value = start;
                    circle.RaiseEvent(new MouseWheelEventArgs(Mouse.PrimaryDevice, 0, notches * Notch) { RoutedEvent = UIElement.PreviewMouseWheelEvent });
                    return DoubleComparison.AreClose(slider.Value, (start + notches + Turn) % Turn);
                },
                iter: 50,
                threads: 1);
            return true;
        }
    }

    /// <summary>A hue stays where the pointer has no direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HueOrKeep_WithoutADirection_KeepsTheHue()
    {
        const double Current = 30D;
        const double Side = 10D;

        await Assert.That(HueSlider.HueOrKeep(default, Side, Side, Current)).IsEqualTo(Current);
        await Assert.That(HueSlider.HueOrKeep(new(Side, Side), Side, Side, Current)).IsNotEqualTo(Current);
    }
}
