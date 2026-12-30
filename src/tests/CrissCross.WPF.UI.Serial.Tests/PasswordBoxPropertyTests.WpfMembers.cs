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

/// <summary>Properties of the <c>PasswordBox</c> members WPF declares.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>The <c>Icon</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon!)).IsTrue();

    /// <summary>The <c>IconPlacement</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconPlacement_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.IconPlacementProperty,
            Gen.Enum<ElementPlacement>(),
            static (owner, value) => owner.IconPlacement = value,
            static owner => owner.IconPlacement)).IsTrue();

    /// <summary>The <c>PlaceholderText</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.PlaceholderTextProperty,
            UiValues.Text,
            static (owner, value) => owner.PlaceholderText = value,
            static owner => owner.PlaceholderText)).IsTrue();

    /// <summary>The <c>PlaceholderEnabled</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.PlaceholderEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.PlaceholderEnabled = value,
            static owner => owner.PlaceholderEnabled)).IsTrue();

    /// <summary>The <c>ClearButtonEnabled</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.ClearButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.ClearButtonEnabled = value,
            static owner => owner.ClearButtonEnabled)).IsTrue();

    /// <summary>The <c>IsTextSelectionEnabled</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTextSelectionEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.IsTextSelectionEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsTextSelectionEnabled = value,
            static owner => owner.IsTextSelectionEnabled)).IsTrue();
}
