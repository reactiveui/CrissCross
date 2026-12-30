// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif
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

/// <summary>Properties of the generic form of <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>The <c>NavigateBackIsEnabled</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_NavigateBackIsEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationUserControl<GenericModel>(),
            NavigationUserControl<GenericModel>.NavigateBackIsEnabledProperty,
            UiValues.Flag.Select(static value => (bool?)value),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>The <c>Transition</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationUserControl<GenericModel>(),
            NavigationUserControl<GenericModel>.TransitionProperty,
            Gen.Enum<TransitionType>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>The view model of the generic form.</summary>
    private sealed class GenericModel : RxObject;
}
