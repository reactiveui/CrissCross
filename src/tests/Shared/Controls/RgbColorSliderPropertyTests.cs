// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>Verifies SliderArgbType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SliderArgbType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RgbColorSlider(),
            RgbColorSlider.SliderArgbTypeProperty,
            UiValues.Text,
            static (owner, value) => owner.SliderArgbType = value,
            static owner => owner.SliderArgbType)).IsTrue();
}
