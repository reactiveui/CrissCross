// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a theme preference picker over the platform theme service.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[WinRT.GeneratedBindableCustomProperty([nameof(ApplyThemeCommand)], [])]
public partial class ThemeSwitcher : Control
{
    /// <summary>Property for <see cref="SelectedChoice"/>.</summary>
    public static readonly DependencyProperty SelectedChoiceProperty = DependencyProperty.Register(
        nameof(SelectedChoice),
        typeof(ThemeChoice),
        typeof(ThemeSwitcher),
        new(ThemeChoice.System, OnThemeInputChanged));

    /// <summary>Initializes a new instance of the <see cref="ThemeSwitcher"/> class.</summary>
    public ThemeSwitcher()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ThemeSwitcher));
        ApplyThemeCommand = new AlwaysAvailableCommand(ApplyChoice);
        CurrentState = CreateState();
        Loaded += static (sender, _) => ((ThemeSwitcher)sender).ReadSystemChoice();
    }

    /// <summary>Applies a theme choice and emits the current state.</summary>
    /// <param name="choice">The requested theme choice or name.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ApplyChoice(object? choice) =>
        ChooseTheme(this, choice, static (target, property, value) => target.SetValue(property, value));

    /// <summary>Reads a theme choice from an enum value or its text form.</summary>
    /// <param name="value">The request to interpret. Text is matched without regard to letter case.</param>
    /// <returns>The parsed choice, or the system choice if parsing fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ThemeChoice ParseChoice(object? value) => EnumText.ParseDefined(value, ThemeChoice.System);

    /// <summary>Maps a theme preference to a theme the application can apply.</summary>
    /// <param name="choice">The resolved preference.</param>
    /// <returns>Dark or high contrast for a matching preference. Light otherwise.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static ApplicationTheme ToApplicationTheme(ThemeChoice choice) =>
        CrissCross.ControlRules.ThemeChoices.ToTheme(choice, ApplicationTheme.Light, ApplicationTheme.Dark, ApplicationTheme.HighContrast);

    /// <summary>Rebuilds the preference snapshot when any of its inputs changes.</summary>
    /// <param name="dependencyObject">The theme switcher that received the change.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnThemeInputChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs _)
    {
        var switcher = (ThemeSwitcher)dependencyObject;
        switcher.SetValue(CurrentStateProperty, switcher.CreateState());
    }

    /// <summary>Reads the theme of Windows, unless the application gave its own value.</summary>
    private void ReadSystemChoice()
    {
        if (ReadLocalValue(SystemChoiceProperty) != DependencyProperty.UnsetValue)
        {
            return;
        }

        SetValue(SystemChoiceProperty, ToThemeChoice((ThemeService ?? new ThemeService()).GetSystemTheme()));
    }
}
