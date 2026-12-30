// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>StandardColorPicker</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class StandardColorPickerPropertyTests
#else
public sealed partial class StandardColorPickerPropertyTests
#endif
{
    /// <summary>Verifies SmallChange keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChange_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.SmallChangeProperty,
            UiValues.Number,
            static (owner, value) => owner.SmallChange = value,
            static owner => owner.SmallChange)).IsTrue();

    /// <summary>Verifies ShowAlpha keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlpha_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.ShowAlphaProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowAlpha = value,
            static owner => owner.ShowAlpha)).IsTrue();

    /// <summary>Verifies ShowHex keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowHex_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.ShowHexProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.ShowHex = value,
            static owner => owner.ShowHex)).IsTrue();

    /// <summary>Verifies ShowSliders keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowSliders_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.ShowSlidersProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.ShowSliders = value,
            static owner => owner.ShowSliders)).IsTrue();

    /// <summary>Verifies ShowColorSwap keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowColorSwap_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.ShowColorSwapProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.ShowColorSwap = value,
            static owner => owner.ShowColorSwap)).IsTrue();

    /// <summary>Verifies ShowPickerType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowPickerType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.ShowPickerTypeProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.ShowPickerType = value,
            static owner => owner.ShowPickerType)).IsTrue();

    /// <summary>Verifies PickerType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new StandardColorPicker(),
            StandardColorPicker.PickerTypeProperty,
            Gen.Enum<PickerType>(),
            static (owner, value) => owner.PickerType = value,
            static owner => owner.PickerType)).IsTrue();
}
