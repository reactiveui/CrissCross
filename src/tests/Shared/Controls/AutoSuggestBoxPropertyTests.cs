// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>AutoSuggestBox</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class AutoSuggestBoxPropertyTests
#else
public sealed partial class AutoSuggestBoxPropertyTests
#endif
{
    /// <summary>Verifies OriginalItemsSource reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OriginalItemsSource_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.OriginalItemsSourceProperty,
            static owner => owner.OriginalItemsSource)).IsTrue();

    /// <summary>Verifies IsSuggestionListOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSuggestionListOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.IsSuggestionListOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsSuggestionListOpen = value,
            static owner => owner.IsSuggestionListOpen)).IsTrue();

    /// <summary>Verifies Text keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.TextProperty,
            UiValues.Text,
            static (owner, value) => owner.Text = value,
            static owner => owner.Text)).IsTrue();

    /// <summary>Verifies PlaceholderText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.PlaceholderTextProperty,
            UiValues.Text,
            static (owner, value) => owner.PlaceholderText = value,
            static owner => owner.PlaceholderText)).IsTrue();

    /// <summary>Verifies MaxSuggestionListHeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxSuggestionListHeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.MaxSuggestionListHeightProperty,
            UiValues.Number,
            static (owner, value) => owner.MaxSuggestionListHeight = value,
            static owner => owner.MaxSuggestionListHeight)).IsTrue();

    /// <summary>Verifies UpdateTextOnSelect keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateTextOnSelect_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.UpdateTextOnSelectProperty,
            UiValues.Flag,
            static (owner, value) => owner.UpdateTextOnSelect = value,
            static owner => owner.UpdateTextOnSelect)).IsTrue();

    /// <summary>Verifies Icon reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.IconProperty,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies FocusCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new AutoSuggestBox(),
            AutoSuggestBox.FocusCommandProperty,
            static owner => owner.FocusCommand)).IsTrue();
}
