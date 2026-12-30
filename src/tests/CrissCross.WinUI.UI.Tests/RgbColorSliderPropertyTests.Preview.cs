// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.UIExtensions.RgbColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.UIExtensions.RgbColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the preview of <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>The settings are read back, and replacing a cap colour is announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentColorStateAndLeftCapColorAndRightCapColorAndSmallChangeBindableAndPropertyChanged_AreKept() =>
        await Assert.That(await PreviewSliderChecks.KeepsTheSettings(
            static () => new Subject(),
            new(Subject.CurrentColorStateProperty, Subject.LeftCapColorProperty, Subject.RightCapColorProperty))).IsTrue();

    /// <summary>The template and every change draw the component of the colour.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndBackgroundGradient_DrawTheComponent() =>
        await Assert.That(await PreviewSliderChecks.DrawsTheComponent(
            static () => new Subject(),
            ["A", "R", "G", "B", string.Empty],
            static (slider, component) => slider.SliderArgbType = component,
            Subject.GetPreview,
            static _ => 1)).IsTrue();
}
