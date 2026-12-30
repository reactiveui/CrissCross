// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationViewContentPresenter</c>.</summary>
public sealed class NavigationViewContentPresenterPropertyTests
{
    /// <summary>Verifies TransitionDuration keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TransitionDuration_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewContentPresenter(),
            NavigationViewContentPresenter.TransitionDurationProperty,
            UiValues.Count,
            static (owner, value) => owner.TransitionDuration = value,
            static owner => owner.TransitionDuration)).IsTrue();

    /// <summary>Verifies Transition keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationViewContentPresenter(),
            NavigationViewContentPresenter.TransitionProperty,
            Gen.Enum<Transition>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>Verifies IsDynamicScrollViewerEnabled reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDynamicScrollViewerEnabled_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new NavigationViewContentPresenter(),
            NavigationViewContentPresenter.IsDynamicScrollViewerEnabledProperty,
            static owner => owner.IsDynamicScrollViewerEnabled)).IsTrue();
}
