// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ToggleSwitch</c>.</summary>
public sealed class ToggleSwitchPropertyTests
{
    /// <summary>Verifies OffContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OffContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ToggleSwitch(),
            ToggleSwitch.OffContentProperty,
            UiValues.Content,
            static (owner, value) => owner.OffContent = value,
            static owner => owner.OffContent)).IsTrue();

    /// <summary>Verifies OnContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ToggleSwitch(),
            ToggleSwitch.OnContentProperty,
            UiValues.Content,
            static (owner, value) => owner.OnContent = value,
            static owner => owner.OnContent)).IsTrue();
}
