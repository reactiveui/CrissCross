// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>PortableColorPicker</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class PortableColorPickerPropertyTests
#else
public sealed partial class PortableColorPickerPropertyTests
#endif
{
    /// <summary>Verifies SmallChange keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChange_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PortableColorPicker(),
            PortableColorPicker.SmallChangeProperty,
            UiValues.Number,
            static (owner, value) => owner.SmallChange = value,
            static owner => owner.SmallChange)).IsTrue();

    /// <summary>Verifies ShowAlpha keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlpha_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PortableColorPicker(),
            PortableColorPicker.ShowAlphaProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowAlpha = value,
            static owner => owner.ShowAlpha)).IsTrue();

    /// <summary>Verifies PickerType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PortableColorPicker(),
            PortableColorPicker.PickerTypeProperty,
            Gen.Enum<PickerType>(),
            static (owner, value) => owner.PickerType = value,
            static owner => owner.PickerType)).IsTrue();
}
