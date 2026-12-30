// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>HslColorSlider</c>.</summary>
public sealed partial class HslColorSliderPropertyTests
{
    /// <summary>The small change of the slider is kept by its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChangeBindableProperty_KeepsTheStep() =>
        await Assert.That(await UiProperty.Sample(
            static () => new HslColorSlider(),
            Gen.Int[1, 100],
            static (slider, step) =>
            {
                slider.SetValue(HslColorSlider.SmallChangeBindableProperty, (double)step);
                return (int)slider.SmallChangeBindable == step && (int)slider.SmallChange == step;
            })).IsTrue();
}
