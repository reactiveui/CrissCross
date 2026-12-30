// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using TextBox = CrissCross.Reactive.WinUI.UI.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using TextBox = CrissCross.WinUI.UI.Controls.TextBox;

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

/// <summary>Checks the members of <c>TextBox</c>.</summary>
public sealed class TextBoxPropertyTests
{
    /// <summary>Verifies Icon reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new TextBox(),
            TextBox.IconProperty,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies IconPlacement keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconPlacement_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBox(),
            TextBox.IconPlacementProperty,
            Gen.Enum<ElementPlacement>(),
            static (owner, value) => owner.IconPlacement = value,
            static owner => owner.IconPlacement)).IsTrue();

    /// <summary>Verifies PlaceholderText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBox(),
            TextBox.PlaceholderTextProperty,
            UiValues.Text,
            static (owner, value) => owner.PlaceholderText = value,
            static owner => owner.PlaceholderText)).IsTrue();

    /// <summary>Verifies PlaceholderEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBox(),
            TextBox.PlaceholderEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.PlaceholderEnabled = value,
            static owner => owner.PlaceholderEnabled)).IsTrue();

    /// <summary>Verifies CurrentPlaceholderEnabled reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentPlaceholderEnabled_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new TextBox(),
            TextBox.CurrentPlaceholderEnabledProperty,
            static owner => owner.CurrentPlaceholderEnabled)).IsTrue();

    /// <summary>Verifies ClearButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBox(),
            TextBox.ClearButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.ClearButtonEnabled = value,
            static owner => owner.ClearButtonEnabled)).IsTrue();

    /// <summary>Verifies ShowClearButton reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClearButton_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new TextBox(),
            TextBox.ShowClearButtonProperty,
            static owner => owner.ShowClearButton)).IsTrue();

    /// <summary>Verifies IsTextSelectionEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTextSelectionEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBox(),
            TextBox.IsTextSelectionEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsTextSelectionEnabled = value,
            static owner => owner.IsTextSelectionEnabled)).IsTrue();

    /// <summary>Verifies TemplateButtonCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new TextBox(),
            TextBox.TemplateButtonCommandProperty,
            static owner => owner.TemplateButtonCommand)).IsTrue();

    /// <summary>A text box subclass chooses whether the clear button shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClearButton_CanBeSetByASubclass()
    {
        var box = new ClearableTextBox();
        box.ShowClear();
        await Assert.That(box.ShowClearButton).IsTrue();
    }

    /// <summary>Shows the clear button.</summary>
    private sealed class ClearableTextBox : TextBox
    {
        /// <summary>Shows the clear button.</summary>
        internal void ShowClear() => ShowClearButton = true;
    }
}
