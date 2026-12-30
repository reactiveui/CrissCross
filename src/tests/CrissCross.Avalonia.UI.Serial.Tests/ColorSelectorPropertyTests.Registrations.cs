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

/// <summary>Tests for <c>ColorSelector</c>.</summary>
public sealed partial class ColorSelectorPropertyTests
{
    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ColorSelector();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ColorSelector.AlphaProperty,
                        static held => held.Alpha,
                        static (held, value) => held.Alpha = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.ColorSelector.BrightnessProperty,
                        static held => held.Brightness,
                        static (held, value) => held.Brightness = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.ColorSelector.HueColorProperty,
                        static held => held.HueColor,
                        static (held, value) => held.HueColor = value,
                        Registration.Colour(pick)),
                    Registration.Shares(
                        control,
                        Library.ColorSelector.HueProperty,
                        static held => held.Hue,
                        static (held, value) => held.Hue = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.ColorSelector.SaturationProperty,
                        static held => held.Saturation,
                        static (held, value) => held.Saturation = value,
                        (double)pick));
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
                var control = new Library.ColorSelector();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ColorSelector.SelectedColorProperty,
                        static held => held.SelectedColor,
                        static (held, value) => held.SelectedColor = value,
                        Registration.Colour(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
