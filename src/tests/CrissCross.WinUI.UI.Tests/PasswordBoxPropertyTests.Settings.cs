// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using PasswordBox = CrissCross.Reactive.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using PasswordBox = CrissCross.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Verifies CurrentPlaceholderEnabled reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentPlaceholderEnabled_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.CurrentPlaceholderEnabledProperty,
            static owner => owner.CurrentPlaceholderEnabled)).IsTrue();

    /// <summary>Verifies IsPasswordRevealed reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPasswordRevealed_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.IsPasswordRevealedProperty,
            static owner => owner.IsPasswordRevealed)).IsTrue();

    /// <summary>Verifies ShowClearButton reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClearButton_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.ShowClearButtonProperty,
            static owner => owner.ShowClearButton)).IsTrue();

    /// <summary>Verifies TemplateButtonCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.TemplateButtonCommandProperty,
            static owner => owner.TemplateButtonCommand)).IsTrue();

    /// <summary>Verifies Text reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.TextProperty,
            static owner => owner.Text)).IsTrue();
}
