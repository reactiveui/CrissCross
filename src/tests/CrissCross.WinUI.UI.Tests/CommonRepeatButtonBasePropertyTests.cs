// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>CommonRepeatButtonBase</c>.</summary>
public sealed partial class CommonRepeatButtonBasePropertyTests
{
    /// <summary>Verifies Delay keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Delay_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Repeat(),
            CommonRepeatButtonBase.DelayProperty,
            UiValues.Count,
            static (owner, value) => owner.Delay = value,
            static owner => owner.Delay)).IsTrue();

    /// <summary>Verifies Interval keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Interval_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Repeat(),
            CommonRepeatButtonBase.IntervalProperty,
            UiValues.Count,
            static (owner, value) => owner.Interval = value,
            static owner => owner.Interval)).IsTrue();
}
