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

/// <summary>Tests for <c>Chip</c>.</summary>
public sealed partial class ChipPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.Chip();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.Chip.TextProperty,
                        static held => held.Text,
                        static (held, value) => held.Text = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.Chip.IconProperty,
                        static held => held.Icon,
                        static (held, value) => held.Icon = value,
                        Registration.Glyph()),
                    Registration.Shares(
                        control,
                        Library.Chip.IsSelectedProperty,
                        static held => held.IsSelected,
                        static (held, value) => held.IsSelected = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.Chip.IsRemovableProperty,
                        static held => held.IsRemovable,
                        static (held, value) => held.IsRemovable = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.Chip.SelectCommandProperty,
                        static held => held.SelectCommand,
                        static (held, value) => held.SelectCommand = value,
                        Registration.Command()));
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
                var control = new Library.Chip();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.Chip.RemoveCommandProperty,
                        static held => held.RemoveCommand,
                        static (held, value) => held.RemoveCommand = value,
                        Registration.Command()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
