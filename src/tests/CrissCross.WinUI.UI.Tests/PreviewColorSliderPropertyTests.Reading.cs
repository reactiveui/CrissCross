// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorState = CrissCross.WinUI.UI.ColorState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of a slider that derives from <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>Every setting reads back, the step reaches the slider, and a new color draws the track again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_Written_AreReadBack()
    {
        const double step = 4D;
        var slider = new ProbeSlider();
        var state = default(ColorState);
        state.SetARGB(1D, 0D, 1D, 0D);
        var left = new SolidColorBrush(Colors.Teal);
        var right = new SolidColorBrush(Colors.Olive);
        var drawn = slider.Drawn;

        slider.SmallChangeBindable = step;
        slider.CurrentColorState = state;
        slider.LeftCapColor = left;
        slider.RightCapColor = right;

        await Assert.That(slider.SmallChangeBindable).IsEqualTo(step);
        await Assert.That(slider.SmallChange).IsEqualTo(step);
        await Assert.That(slider.CurrentColorState).IsEqualTo(state);
        await Assert.That(slider.Drawn).IsGreaterThan(drawn);
        await Assert.That(slider.LeftCapColor).IsSameReferenceAs(left);
        await Assert.That(slider.RightCapColor).IsSameReferenceAs(right);
    }

    /// <summary>A replaced cap color is announced while a handler listens.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyChanged_Subscribed_AnnouncesTheCapColor()
    {
        var slider = new ProbeSlider();
        List<string?> announced = [];
        slider.PropertyChanged += (_, e) => announced.Add(e.PropertyName);

        slider.LeftCapColor = new(Colors.Teal);

        await Assert.That(announced.Count).IsEqualTo(1);
        await Assert.That(announced[0]).IsEqualTo(nameof(ProbeSlider.LeftCapColor));
    }
}
