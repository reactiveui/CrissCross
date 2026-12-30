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

/// <summary>Tests for <c>ValidationSummary</c>.</summary>
public sealed partial class ValidationSummaryPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ValidationSummary();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ValidationSummary.NavigateToFieldCommandProperty,
                        static held => held.NavigateToFieldCommand,
                        static (held, value) => held.NavigateToFieldCommand = value,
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
                var control = new Library.ValidationSummary();
                var key = control.StyleKey;
                control.Width = pick;
                return key == control.StyleKey && key.IsInstanceOfType(control);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
