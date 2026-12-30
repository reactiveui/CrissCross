// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PasswordBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PasswordBox.ClearButtonEnabledProperty,
                        static held => held.ClearButtonEnabled,
                        static (held, value) => held.ClearButtonEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Reads(control, Library.PasswordBox.CurrentPlaceholderEnabledProperty, static held => held.CurrentPlaceholderEnabled),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.IconProperty,
                        static held => held.Icon,
                        static (held, value) => held.Icon = value,
                        Registration.Glyph()),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.IconPlacementProperty,
                        static held => held.IconPlacement,
                        static (held, value) => held.IconPlacement = value,
                        Registration.Choice<Library.ElementPlacement>(pick)),
                    Registration.Reads(control, Library.PasswordBox.IsPasswordRevealedProperty, static held => held.IsPasswordRevealed));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues2() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PasswordBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PasswordBox.IsTextSelectionEnabledProperty,
                        static held => held.IsTextSelectionEnabled,
                        static (held, value) => held.IsTextSelectionEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.PasswordCharProperty,
                        static held => held.PasswordChar,
                        static (held, value) => held.PasswordChar = value,
                        Registration.Letter(pick)),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.PasswordProperty,
                        static held => held.Password,
                        static (held, value) => held.Password = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.PlaceholderEnabledProperty,
                        static held => held.PlaceholderEnabled,
                        static (held, value) => held.PlaceholderEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.PlaceholderTextProperty,
                        static held => held.PlaceholderText,
                        static (held, value) => held.PlaceholderText = value!,
                        $"value {pick}"));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues3() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PasswordBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PasswordBox.RevealButtonEnabledProperty,
                        static held => held.RevealButtonEnabled,
                        static (held, value) => held.RevealButtonEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.PasswordBox.RevealPasswordProperty,
                        static held => held.RevealPassword,
                        static (held, value) => held.RevealPassword = value,
                        Registration.Flag(pick)),
                    Registration.Reads(control, Library.PasswordBox.ShowClearButtonProperty, static held => held.ShowClearButton),
                    Registration.Reads(control, Library.PasswordBox.TemplateButtonCommandProperty, static held => held.TemplateButtonCommand));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
