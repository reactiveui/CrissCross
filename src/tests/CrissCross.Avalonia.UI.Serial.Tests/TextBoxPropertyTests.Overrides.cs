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

/// <summary>Tests for <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.TextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.TextBox.IconProperty,
                        static held => held.Icon,
                        static (held, value) => held.Icon = value,
                        Registration.Glyph()),
                    Registration.Shares(
                        control,
                        Library.TextBox.IconPlacementProperty,
                        static held => held.IconPlacement,
                        static (held, value) => held.IconPlacement = value,
                        Registration.Choice<Library.ElementPlacement>(pick)),
                    Registration.Shares(
                        control,
                        Library.TextBox.PlaceholderTextProperty,
                        static held => held.PlaceholderText,
                        static (held, value) => held.PlaceholderText = value!,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.TextBox.PlaceholderEnabledProperty,
                        static held => held.PlaceholderEnabled,
                        static (held, value) => held.PlaceholderEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.TextBox.ClearButtonEnabledProperty,
                        static held => held.ClearButtonEnabled,
                        static (held, value) => held.ClearButtonEnabled = value,
                        Registration.Flag(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet2() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.TextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.TextBox.IsTextSelectionEnabledProperty,
                        static held => held.IsTextSelectionEnabled,
                        static (held, value) => held.IsTextSelectionEnabled = value,
                        Registration.Flag(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
