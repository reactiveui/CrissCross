// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>Verifies NavigateBackIsEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationUserControl(),
            NavigationUserControl.NavigateBackIsEnabledProperty,
            UiValues.Flag.Nullable(),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>Verifies NavigationFrame reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrame_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationUserControl(),
            NavigationUserControl.NavigationFrameProperty,
            static owner => owner.NavigationFrame)).IsTrue();

    /// <summary>Verifies Transition keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationUserControl(),
            NavigationUserControl.TransitionProperty,
            Gen.Enum<TransitionType>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();
}
