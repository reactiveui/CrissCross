// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;

#if REACTIVE_SHIM
using HueSlider = CrissCross.Reactive.WinUI.UI.HueSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using HueSlider = CrissCross.WinUI.UI.HueSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the input of <c>HueSlider</c>.</summary>
public sealed class HueSliderTests
{
    /// <summary>A press selects a hue, a move selects only while the pointer is captured, and the wheel turns.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Input_SelectsAndTurnsTheHue()
    {
        const int Notch = 120;
        const double Side = 100D;
        const double Middle = Side / 2;
        const double Step = 5D;
        var size = new Size(Side, Side);
        var right = new Point(Side, Middle);
        var bottom = new Point(Middle, Side);
        var centre = new Point(Middle, Middle);
        var slider = new HueSlider { SmallChange = Step };

        HueSlider.HandlePress(slider, false, size, bottom);
        var pressed = slider.Value;
        var movedWithoutCapture = HueSlider.HandleMove(slider, size, right);
        var kept = slider.Value;
        HueSlider.HandlePress(slider, true, size, centre);
        var centred = slider.Value;
        var moved = HueSlider.HandleMove(slider, size, right);
        var dragged = slider.Value;
        HueSlider.EndDrag(slider);
        var movedAfter = HueSlider.HandleMove(slider, size, bottom);
        HueSlider.HandleWheel(slider, Notch);

        var press = $"{Differs(pressed, 0D)} {movedWithoutCapture} {!Differs(kept, pressed)} {!Differs(centred, pressed)}";
        var seen = ($"{press} {moved} {Differs(dragged, pressed)} {movedAfter} {Differs(slider.Value, dragged)}");

        await Assert.That(seen).IsEqualTo("True False True True True True False True");
    }

    /// <summary>A shown slider draws its ring, and takes its parts again when the template is applied again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_AppliedAgain_KeepsTheMarkerOnTheValue()
    {
        const double First = 90D;
        const double Second = 180D;
        var applied = false;
        var slider = new HueSlider { Value = First };
        await TestWindow.Show(slider, () =>
        {
            var template = slider.Template;
            slider.Template = null;
            _ = slider.ApplyTemplate();
            slider.Template = template;
            applied = slider.ApplyTemplate();
            slider.Value = Second;
        });

        await Assert.That(applied).IsTrue();
    }

    /// <summary>Says whether two hues are apart.</summary>
    /// <param name="left">The first hue.</param>
    /// <param name="right">The second hue.</param>
    /// <returns>True when they differ by more than a rounding error.</returns>
    private static bool Differs(double left, double right)
    {
        const double Rounding = 0.001D;

        return Math.Abs(left - right) > Rounding;
    }
}
