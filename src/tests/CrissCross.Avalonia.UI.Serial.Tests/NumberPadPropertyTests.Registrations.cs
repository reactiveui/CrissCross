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

/// <summary>Tests for <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.NumberPad();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.NumberPad.ButtonSizeProperty,
                        static held => held.ButtonSize,
                        static (held, value) => held.ButtonSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.NumberPad.NumberPressedCommandProperty,
                        static held => held.NumberPressedCommand,
                        static (held, value) => held.NumberPressedCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.NumberPad.ShowDecimalProperty,
                        static held => held.ShowDecimal,
                        static (held, value) => held.ShowDecimal = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.NumberPad.SpacingProperty,
                        static held => held.Spacing,
                        static (held, value) => held.Spacing = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.NumberPad.ValueProperty,
                        static held => held.Value,
                        static (held, value) => held.Value = value,
                        $"value {pick}"));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
