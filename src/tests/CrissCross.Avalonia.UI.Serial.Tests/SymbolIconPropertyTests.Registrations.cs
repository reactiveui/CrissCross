// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SymbolIcon</c>.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.SymbolIcon();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.SymbolIcon.FontFamilyProperty,
                        static held => held.FontFamily,
                        static (held, value) => held.FontFamily = value,
                        new($"Family {pick}")),
                    Registration.Shares(
                        control,
                        Library.SymbolIcon.FontSizeProperty,
                        static held => held.FontSize,
                        static (held, value) => held.FontSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.SymbolIcon.FontStyleProperty,
                        static held => held.FontStyle,
                        static (held, value) => held.FontStyle = value,
                        Registration.Choice<FontStyle>(pick)),
                    Registration.Shares(
                        control,
                        Library.SymbolIcon.FontWeightProperty,
                        static held => held.FontWeight,
                        static (held, value) => held.FontWeight = value,
                        Registration.Choice<FontWeight>(pick)),
                    Registration.Shares(
                        control,
                        Library.SymbolIcon.ForegroundProperty,
                        static held => held.Foreground,
                        static (held, value) => held.Foreground = value,
                        Registration.Brush(pick)));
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
                var control = new Library.SymbolIcon();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.SymbolIcon.GlyphProperty,
                        static held => held.Glyph,
                        static (held, value) => held.Glyph = value,
                        $"value {pick}"));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
