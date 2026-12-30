// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using TimePicker = CrissCross.Reactive.WinUI.UI.Controls.TimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using TimePicker = CrissCross.WinUI.UI.Controls.TimePicker;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TimePicker</c>.</summary>
public sealed class TimePickerPropertyTests
{
    /// <summary>Verifies Header keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TimePicker(),
            TimePicker.HeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.Header = value,
            static owner => owner.Header!)).IsTrue();

    /// <summary>Verifies Time keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Time_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TimePicker(),
            TimePicker.TimeProperty,
            UiValues.Time,
            static (owner, value) => owner.Time = value,
            static owner => owner.Time)).IsTrue();

    /// <summary>Verifies SelectedTime keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTime_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TimePicker(),
            TimePicker.SelectedTimeProperty,
            UiValues.Time.Nullable(),
            static (owner, value) => owner.SelectedTime = value,
            static owner => owner.SelectedTime)).IsTrue();

    /// <summary>Verifies MinuteIncrement keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinuteIncrement_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TimePicker(),
            TimePicker.MinuteIncrementProperty,
            UiValues.Count,
            static (owner, value) => owner.MinuteIncrement = value,
            static owner => owner.MinuteIncrement)).IsTrue();

    /// <summary>Verifies ClockIdentifier keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClockIdentifier_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TimePicker(),
            TimePicker.ClockIdentifierProperty,
            Gen.Enum<ClockIdentifier>(),
            static (owner, value) => owner.ClockIdentifier = value,
            static owner => owner.ClockIdentifier)).IsTrue();
}
