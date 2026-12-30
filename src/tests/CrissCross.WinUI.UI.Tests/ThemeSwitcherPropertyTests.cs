// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using IThemeService = CrissCross.Reactive.WinUI.UI.IThemeService;
using ThemeChoice = CrissCross.Reactive.ThemeChoice;
using ThemePreferenceState = CrissCross.Reactive.ThemePreferenceState;
using ThemeService = CrissCross.Reactive.WinUI.UI.ThemeService;
using ThemeSwitcher = CrissCross.Reactive.WinUI.UI.Controls.ThemeSwitcher;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using IThemeService = CrissCross.WinUI.UI.IThemeService;
using ThemeChoice = CrissCross.ThemeChoice;
using ThemePreferenceState = CrissCross.ThemePreferenceState;
using ThemeService = CrissCross.WinUI.UI.ThemeService;
using ThemeSwitcher = CrissCross.WinUI.UI.Controls.ThemeSwitcher;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ThemeSwitcher"/>.</summary>
public sealed class ThemeSwitcherPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ThemeSwitcher(),
                SettingCheck.Of<ThemeSwitcher, ThemeChoice>(
                    nameof(ThemeSwitcher.SelectedChoice),
                    Gen.Enum<ThemeChoice>(),
                    static (owner, value) => owner.SelectedChoice = value,
                    static owner => owner.SelectedChoice),
                SettingCheck.Of<ThemeSwitcher, ThemeChoice>(
                    nameof(ThemeSwitcher.SelectedChoice),
                    Gen.Enum<ThemeChoice>(),
                    static (owner, value) => owner.SetValue(ThemeSwitcher.SelectedChoiceProperty, value),
                    static owner => owner.SelectedChoice),
                SettingCheck.Of<ThemeSwitcher, ThemeChoice>(
                    nameof(ThemeSwitcher.SystemChoice),
                    Gen.Enum<ThemeChoice>(),
                    static (owner, value) => owner.SystemChoice = value,
                    static owner => owner.SystemChoice),
                SettingCheck.Of<ThemeSwitcher, ThemeChoice>(
                    nameof(ThemeSwitcher.SystemChoice),
                    Gen.Enum<ThemeChoice>(),
                    static (owner, value) => owner.SetValue(ThemeSwitcher.SystemChoiceProperty, value),
                    static owner => owner.SystemChoice),
                SettingCheck.Of<ThemeSwitcher, bool>(
                    nameof(ThemeSwitcher.SupportsHighContrast),
                    Gen.Bool,
                    static (owner, value) => owner.SupportsHighContrast = value,
                    static owner => owner.SupportsHighContrast),
                SettingCheck.Of<ThemeSwitcher, bool>(
                    nameof(ThemeSwitcher.SupportsHighContrast),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ThemeSwitcher.SupportsHighContrastProperty, value),
                    static owner => owner.SupportsHighContrast)) > 0)).IsTrue();

    /// <summary>Each new choice makes a new current state with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedChoice_RebuildsTheCurrentState()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Enum<ThemeChoice>().Array[1, 6].Sample(
            choices =>
            {
                inputs++;
                var switcher = new ThemeSwitcher();
                foreach (var choice in choices)
                {
                    switcher.SelectedChoice = choice;
                    failures += switcher.CurrentState?.SelectedChoice == choice ? 0 : 1;
                }
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }

    /// <summary>Checks the settings from ThemeService on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromThemeService_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ThemeSwitcher(),
                SettingCheck.Of<ThemeSwitcher, IThemeService?>(
                    nameof(ThemeSwitcher.ThemeService),
                    Gen.Const(static () => (IThemeService)new ThemeService()).Null(),
                    static (owner, value) => owner.ThemeService = value,
                    static owner => owner.ThemeService),
                SettingCheck.Of<ThemeSwitcher, IThemeService?>(
                    nameof(ThemeSwitcher.ThemeService),
                    Gen.Const(static () => (IThemeService)new ThemeService()).Null(),
                    static (owner, value) => owner.SetValue(ThemeSwitcher.ThemeServiceProperty, value),
                    static owner => owner.ThemeService),
                SettingCheck.Of<ThemeSwitcher, ICommand?>(
                    nameof(ThemeSwitcher.ThemeChangedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.ThemeChangedCommand = value,
                    static owner => owner.ThemeChangedCommand),
                SettingCheck.Of<ThemeSwitcher, ICommand?>(
                    nameof(ThemeSwitcher.ThemeChangedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(ThemeSwitcher.ThemeChangedCommandProperty, value),
                    static owner => owner.ThemeChangedCommand),
                SettingCheck.Of<ThemeSwitcher, ThemePreferenceState?>(
                    nameof(ThemeSwitcher.CurrentState),
                    Gen.Enum<ThemeChoice>().Select(static @selectedChoice => new ThemePreferenceState(@selectedChoice)).Null(),
                    static (owner, value) => owner.CurrentState = value,
                    static owner => owner.CurrentState),
                SettingCheck.Of<ThemeSwitcher, ThemePreferenceState?>(
                    nameof(ThemeSwitcher.CurrentState),
                    Gen.Enum<ThemeChoice>().Select(static @selectedChoice => new ThemePreferenceState(@selectedChoice)).Null(),
                    static (owner, value) => owner.SetValue(ThemeSwitcher.CurrentStateProperty, value),
                    static owner => owner.CurrentState)) > 0)).IsTrue();
}
