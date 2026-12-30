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

/// <summary>Tests for <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ThemeSwitcher();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ThemeSwitcher.SelectedChoiceProperty,
                        static held => held.SelectedChoice,
                        static (held, value) => held.SelectedChoice = value,
                        Registration.Choice<ThemeChoice>(pick)),
                    Registration.Shares(
                        control,
                        Library.ThemeSwitcher.SystemChoiceProperty,
                        static held => held.SystemChoice,
                        static (held, value) => held.SystemChoice = value,
                        Registration.Choice<ThemeChoice>(pick)),
                    Registration.Shares(
                        control,
                        Library.ThemeSwitcher.SupportsHighContrastProperty,
                        static held => held.SupportsHighContrast,
                        static (held, value) => held.SupportsHighContrast = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.ThemeSwitcher.ThemeChangedCommandProperty,
                        static held => held.ThemeChangedCommand,
                        static (held, value) => held.ThemeChangedCommand = value,
                        Registration.Command()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
