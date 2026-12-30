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

/// <summary>Checks the members of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>Verifies SecondColorState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondColorState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DualPickerControlBase(),
            DualPickerControlBase.SecondColorStateProperty,
            static owner => owner.SecondColorState)).IsTrue();

    /// <summary>Verifies SecondaryColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DualPickerControlBase(),
            DualPickerControlBase.SecondaryColorProperty,
            UiValues.AnyColor,
            static (owner, value) => owner.SecondaryColor = value,
            static owner => owner.SecondaryColor)).IsTrue();

    /// <summary>Verifies HintColorState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintColorState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DualPickerControlBase(),
            DualPickerControlBase.HintColorStateProperty,
            static owner => owner.HintColorState)).IsTrue();

    /// <summary>Verifies HintColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DualPickerControlBase(),
            DualPickerControlBase.HintColorProperty,
            UiValues.AnyColor,
            static (owner, value) => owner.HintColor = value,
            static owner => owner.HintColor)).IsTrue();

    /// <summary>Verifies UseHintColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseHintColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DualPickerControlBase(),
            DualPickerControlBase.UseHintColorProperty,
            UiValues.Flag,
            static (owner, value) => owner.UseHintColor = value,
            static owner => owner.UseHintColor)).IsTrue();
}
