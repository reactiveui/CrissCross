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

/// <summary>Checks the members of <c>SquarePicker</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SquarePickerPropertyTests
#else
public sealed partial class SquarePickerPropertyTests
#endif
{
    /// <summary>Verifies PickerType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SquarePicker(),
            SquarePicker.PickerTypeProperty,
            Gen.Enum<PickerType>(),
            static (owner, value) => owner.PickerType = value,
            static owner => owner.PickerType)).IsTrue();

    /// <summary>Verifies SmallChange keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChange_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SquarePicker(),
            SquarePicker.SmallChangeProperty,
            UiValues.Number,
            static (owner, value) => owner.SmallChange = value,
            static owner => owner.SmallChange)).IsTrue();
}
