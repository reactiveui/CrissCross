// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Appearance;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CrissCross.WPF.UI.Appearance;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class ThemeSwitcher
{
    /// <summary>Property for <see cref="SystemChoice"/>.</summary>
    public static readonly DependencyProperty SystemChoiceProperty = DependencyProperty.Register(
        nameof(SystemChoice),
        typeof(ThemeChoice),
        typeof(ThemeSwitcher),
        new(ThemeChoice.Light, OnThemeInputChanged));

    /// <summary>Property for <see cref="SupportsHighContrast"/>.</summary>
    public static readonly DependencyProperty SupportsHighContrastProperty = DependencyProperty.Register(
        nameof(SupportsHighContrast),
        typeof(bool),
        typeof(ThemeSwitcher),
        new(true, OnThemeInputChanged));

    /// <summary>Property for <see cref="CurrentState"/>.</summary>
    public static readonly DependencyProperty CurrentStateProperty = DependencyProperty.Register(
        nameof(CurrentState),
        typeof(ThemePreferenceState),
        typeof(ThemeSwitcher),
        new(null));

    /// <summary>Property for <see cref="ThemeService"/>.</summary>
    public static readonly DependencyProperty ThemeServiceProperty = DependencyProperty.Register(
        nameof(ThemeService),
        typeof(IThemeService),
        typeof(ThemeSwitcher),
        new(null));

    /// <summary>Property for <see cref="ThemeChangedCommand"/>.</summary>
    public static readonly DependencyProperty ThemeChangedCommandProperty = DependencyProperty.Register(
        nameof(ThemeChangedCommand),
        typeof(ICommand),
        typeof(ThemeSwitcher),
        new(null));

    /// <summary>Gets or sets the selected theme preference.</summary>
    public ThemeChoice SelectedChoice
    {
        get => (ThemeChoice)GetValue(SelectedChoiceProperty);
        set => SetValue(SelectedChoiceProperty, value);
    }

    /// <summary>Gets or sets the current concrete system theme.</summary>
    public ThemeChoice SystemChoice
    {
        get => (ThemeChoice)GetValue(SystemChoiceProperty);
        set => SetValue(SystemChoiceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether high contrast should be offered.</summary>
    public bool SupportsHighContrast
    {
        get => (bool)GetValue(SupportsHighContrastProperty);
        set => SetValue(SupportsHighContrastProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the current resolved theme preference state.</summary>
    public ThemePreferenceState? CurrentState
    {
        get => (ThemePreferenceState?)GetValue(CurrentStateProperty);
        set => SetValue(CurrentStateProperty, value);
    }

    /// <summary>Gets or sets the optional platform theme service used when applying a choice.</summary>
    public IThemeService? ThemeService
    {
        get => (IThemeService?)GetValue(ThemeServiceProperty);
        set => SetValue(ThemeServiceProperty, value);
    }

    /// <summary>Gets or sets a command invoked with the selected theme choice after a theme is applied.</summary>
    public ICommand? ThemeChangedCommand
    {
        get => (ICommand?)GetValue(ThemeChangedCommandProperty);
        set => SetValue(ThemeChangedCommandProperty, value);
    }

    /// <summary>Gets the command that applies a selected theme choice.</summary>
    public ICommand ApplyThemeCommand { get; }

    /// <summary>Creates a platform-neutral theme preference state from the current control inputs.</summary>
    /// <returns>The resolved preference state.</returns>
    public ThemePreferenceState CreateState() => new(SelectedChoice, SystemChoice, SupportsHighContrast);

    /// <summary>Stores a choice and the system theme on a switcher, applies the theme and runs the changed command.</summary>
    /// <param name="switcher">The switcher that received the choice.</param>
    /// <param name="choice">The requested theme choice or name.</param>
    /// <param name="store">How the platform stores a value the control sets itself.</param>
    internal static void ChooseTheme(ThemeSwitcher switcher, object? choice, Action<DependencyObject, DependencyProperty, object> store)
    {
        var themeService = switcher.ThemeService ?? new ThemeService();
        var selectedChoice = ParseChoice(choice);
        store(switcher, SystemChoiceProperty, ToThemeChoice(themeService.GetSystemTheme()));
        store(switcher, SelectedChoiceProperty, selectedChoice);

        var state = switcher.CreateState();
        store(switcher, CurrentStateProperty, state);

        ApplyTheme(themeService, selectedChoice, state.EffectiveChoice);

        _ = CommandExecution.TryExecute(switcher.ThemeChangedCommand, selectedChoice);
    }

    /// <summary>Maps a theme from the service to a choice the switcher can display.</summary>
    /// <param name="theme">The application or system theme.</param>
    /// <returns>Dark or high contrast for a matching theme. Light otherwise.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static ThemeChoice ToThemeChoice(ApplicationTheme theme) =>
        CrissCross.ControlRules.ThemeChoices.FromTheme(theme, ApplicationTheme.Dark, ApplicationTheme.HighContrast);

    /// <summary>Applies the system theme or the resolved explicit choice through the theme service.</summary>
    /// <param name="themeService">The service that reads the system theme and applies the application theme.</param>
    /// <param name="selectedChoice">The user's choice, including whether to follow the system.</param>
    /// <param name="effectiveChoice">The resolved theme to apply for an explicit choice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ApplyTheme(
        IThemeService themeService,
        ThemeChoice selectedChoice,
        ThemeChoice effectiveChoice) =>
        themeService.SetTheme(
            selectedChoice == ThemeChoice.System ? themeService.GetSystemTheme() : ToApplicationTheme(effectiveChoice));
}
