// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.CheckBoxModern();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.BoxSizeProperty,
                        static held => held.BoxSize,
                        static (held, value) => held.BoxSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.CheckBackgroundProperty,
                        static held => held.CheckBackground,
                        static (held, value) => held.CheckBackground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.IsCheckedBackgroundProperty,
                        static held => held.IsCheckedBackground,
                        static (held, value) => held.IsCheckedBackground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.CheckedSymbolProperty,
                        static held => held.CheckedSymbol,
                        static (held, value) => held.CheckedSymbol = value,
                        Registration.Choice<Library.Icons>(pick)),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.DisabledStateProperty,
                        static held => held.DisabledState,
                        static (held, value) => held.DisabledState = value,
                        Registration.Choice<Library.DisabledState>(pick)));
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
                var control = new Library.CheckBoxModern();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.DockSideProperty,
                        static held => held.DockSide,
                        static (held, value) => held.DockSide = value,
                        Registration.Choice<Dock>(pick)),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.RadioButtonStyleProperty,
                        static held => held.RadioButtonStyle,
                        static (held, value) => held.RadioButtonStyle = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.StrokeProperty,
                        static held => held.Stroke,
                        static (held, value) => held.Stroke = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.StrokeThicknessProperty,
                        static held => held.StrokeThickness,
                        static (held, value) => held.StrokeThickness = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.CheckBoxModern.UncheckedSymbolProperty,
                        static held => held.UncheckedSymbol,
                        static (held, value) => held.UncheckedSymbol = value,
                        Registration.Choice<Library.Icons>(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
