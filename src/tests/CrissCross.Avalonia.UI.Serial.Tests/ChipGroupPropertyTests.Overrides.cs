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

/// <summary>Tests for <c>ChipGroup</c>.</summary>
public sealed partial class ChipGroupPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ChipGroup();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ChipGroup.SelectionModeProperty,
                        static held => held.SelectionMode,
                        static (held, value) => held.SelectionMode = value,
                        Registration.Choice<ChipGroupSelectionMode>(pick)),
                    Registration.Shares(
                        control,
                        Library.ChipGroup.SelectChipCommandProperty,
                        static held => held.SelectChipCommand,
                        static (held, value) => held.SelectChipCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.ChipGroup.RemoveChipCommandProperty,
                        static held => held.RemoveChipCommand,
                        static (held, value) => held.RemoveChipCommand = value,
                        Registration.Command()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the style key stays one type, which the control is.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StyleKeyOverride_NamesATypeTheControlIs() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ChipGroup();
                var key = control.StyleKey;
                control.Width = pick;
                return key == control.StyleKey && key.IsInstanceOfType(control);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
