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

/// <summary>Tests for <c>HexColorTextBox</c>.</summary>
public sealed partial class HexColorTextBoxPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.HexColorTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.ColorProperty,
                        static held => held.Color,
                        static (held, value) => held.Color = value,
                        Registration.Colour(pick)),
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.IconProperty,
                        static held => held.Icon,
                        static (held, value) => held.Icon = value,
                        Registration.Glyph()),
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.IconPlacementProperty,
                        static held => held.IconPlacement,
                        static (held, value) => held.IconPlacement = value,
                        Registration.Choice<Library.ElementPlacement>(pick)),
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.PlaceholderTextProperty,
                        static held => held.PlaceholderText,
                        static (held, value) => held.PlaceholderText = value!,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.PlaceholderEnabledProperty,
                        static held => held.PlaceholderEnabled,
                        static (held, value) => held.PlaceholderEnabled = value,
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
                var control = new Library.HexColorTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.ClearButtonEnabledProperty,
                        static held => held.ClearButtonEnabled,
                        static (held, value) => held.ClearButtonEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.HexColorTextBox.IsTextSelectionEnabledProperty,
                        static held => held.IsTextSelectionEnabled,
                        static (held, value) => held.IsTextSelectionEnabled = value,
                        Registration.Flag(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
