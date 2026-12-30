// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using ElementPlacement = CrissCross.Reactive.WinUI.UI.Controls.ElementPlacement;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ElementPlacement = CrissCross.WinUI.UI.Controls.ElementPlacement;
using Subject = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>Verifies ClearButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.ClearButtonEnabledProperty,
            Gen.Bool,
            static (owner, value) => owner.ClearButtonEnabled = value,
            static owner => owner.ClearButtonEnabled)).IsTrue();

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IconProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Controls.IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies IconPlacement keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconPlacement_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IconPlacementProperty,
            Gen.Enum<ElementPlacement>(),
            static (owner, value) => owner.IconPlacement = value,
            static owner => owner.IconPlacement)).IsTrue();

    /// <summary>Verifies IsTextSelectionEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTextSelectionEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IsTextSelectionEnabledProperty,
            Gen.Bool,
            static (owner, value) => owner.IsTextSelectionEnabled = value,
            static owner => owner.IsTextSelectionEnabled)).IsTrue();

    /// <summary>Verifies PlaceholderEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.PlaceholderEnabledProperty,
            Gen.Bool,
            static (owner, value) => owner.PlaceholderEnabled = value,
            static owner => owner.PlaceholderEnabled)).IsTrue();
}
