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

/// <summary>Properties of the <c>FluentNavigationWindow</c> members WPF declares.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>The <c>WindowCornerPreference</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowCornerPreference_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.WindowCornerPreferenceProperty,
            Gen.Enum<WindowCornerPreference>(),
            static (owner, value) => owner.WindowCornerPreference = value,
            static owner => owner.WindowCornerPreference)).IsTrue();

    /// <summary>The <c>WindowBackdropType</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowBackdropType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.WindowBackdropTypeProperty,
            Gen.Enum<WindowBackdropType>(),
            static (owner, value) => owner.WindowBackdropType = value,
            static owner => owner.WindowBackdropType)).IsTrue();

    /// <summary>The <c>ExtendsContentIntoTitleBar</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendsContentIntoTitleBar_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.ExtendsContentIntoTitleBarProperty,
            UiValues.Flag,
            static (owner, value) => owner.ExtendsContentIntoTitleBar = value,
            static owner => owner.ExtendsContentIntoTitleBar)).IsTrue();
}
