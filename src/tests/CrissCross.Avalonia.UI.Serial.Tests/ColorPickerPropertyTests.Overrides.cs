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

/// <summary>Tests for <c>ColorPicker</c>.</summary>
public sealed partial class ColorPickerPropertyTests
{
    /// <summary>Checks a template with none of the expected parts can be applied again and again.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnApplyTemplate_CopesWithATemplateWithoutParts() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ColorPicker
                {
                    Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.ColorPicker>(static (_, _) => new global::Avalonia.Controls.Border()),
                };
                using var host = new ControlHost(control);
                control.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.ColorPicker>(static (_, _) => new global::Avalonia.Controls.Panel());
                control.Width = pick;
                control.ApplyTemplate();
                return control.IsLoaded && Math.Abs(control.Width - pick) < double.Epsilon;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ColorPicker();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ColorPicker.ColorProperty,
                        static held => held.Color,
                        static (held, value) => held.Color = value,
                        Registration.Colour(pick)),
                    Registration.Shares(
                        control,
                        Library.ColorPicker.RedProperty,
                        static held => held.Red,
                        static (held, value) => held.Red = value,
                        (byte)pick),
                    Registration.Shares(
                        control,
                        Library.ColorPicker.GreenProperty,
                        static held => held.Green,
                        static (held, value) => held.Green = value,
                        (byte)pick),
                    Registration.Shares(
                        control,
                        Library.ColorPicker.BlueProperty,
                        static held => held.Blue,
                        static (held, value) => held.Blue = value,
                        (byte)pick),
                    Registration.Shares(
                        control,
                        Library.ColorPicker.AlphaProperty,
                        static held => held.Alpha,
                        static (held, value) => held.Alpha = value,
                        (byte)pick));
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
                var control = new Library.ColorPicker();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ColorPicker.IsAlphaEnabledProperty,
                        static held => held.IsAlphaEnabled,
                        static (held, value) => held.IsAlphaEnabled = value,
                        Registration.Flag(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
