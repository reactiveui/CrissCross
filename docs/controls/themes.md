# Themes and colors

The WPF, WinUI, Avalonia and MAUI controls support light, dark and high contrast themes.
Each framework loads them in its own way.

## Load and change the theme

### WPF

1. Merge `ControlsDictionary` and `ThemesDictionary` into the app's resources, as [WPF controls](wpf.md#app-resources) shows.
2. Change the theme at run time with `IThemeService` or `ApplicationThemeManager`.

### WinUI

1. Merge `XamlControlsResources`, `ThemesDictionary` and `ControlsDictionary` into the app's resources, in that order, as [WinUI controls](winui.md#app-resources) shows.
2. Change the theme at run time with `IThemeService` or `ApplicationThemeManager`.

### Avalonia

1. Add `FluentTheme` and `avares://CrissCross.Avalonia.UI/Themes/Index.axaml`, as [Avalonia controls](avalonia.md#app-styles) shows.
2. Change the theme at run time with `IThemeService` or `ApplicationThemeManager`.

### MAUI

1. Call `Resources.UseCrissCrossMauiUiResources()`, as [MAUI controls](maui.md#register-maui-ui) shows. The controls then follow the system theme.
2. To set a theme yourself, pass a `ThemePreferenceState` to the same method.

### Let the user choose

Bind a `ThemeSwitcher` to a `ThemePreferenceState` in your view model.

WPF, WinUI and Avalonia:

```xml
<ui:ThemeSwitcher CurrentState="{Binding ThemePreference}" />
```

MAUI:

```xml
<ui:ThemeSwitcher ThemeState="{Binding ThemePreference}" ChangeThemeCommand="{Binding ChangeThemeCommand}" />
```

## Colors for your own templates

Use these names instead of fixed colors, and your templates change with the theme.
Look them up with `DynamicResource`, or a theme resource on WinUI and Avalonia.

| Use | WPF, WinUI and Avalonia | MAUI |
| --- | --- | --- |
| App background | `ApplicationBackgroundColor` | `CrissCrossSurfaceColor` |
| Subtle control background | `ControlFillColorSecondary` | `CrissCrossSubtleSurfaceColor` |
| Main and secondary text | `TextFillColorPrimary`, `TextFillColorSecondary` | `CrissCrossTextColor`, `CrissCrossMutedTextColor` |
| Border and focus | `ControlStrokeColorDefault`, `FocusStrokeColorOuter` | `CrissCrossBorderColor` |
| Accent, and text on it | `SystemAccentColorPrimary`, `TextOnAccentFillColorPrimary` | `CrissCrossAccentColor`, `CrissCrossAccentTextColor` |
| Attention, success, caution, critical, neutral | `SystemFillColor*`, `SystemFillColor*Background` | `CrissCrossAttention*`, `CrissCrossSuccess*`, `CrissCrossCaution*`, `CrissCrossDanger*`, `CrissCrossNeutral*` |
| Cover behind a dialog or busy overlay | `SmokeFillColorDefault` | `CrissCrossOverlayColor` |

Main text and text on the accent color have a contrast of at least 4.5:1 in the light and dark themes, which is the WCAG 2.1 AA level.
Secondary text has at least 3:1, so use it for supporting details only.

## WPF bezel buttons

`BezelButton`, `BezelRepeatButton` and `BezelToggleButton` have a raised face that follows the theme.
Set `Background` and `Foreground` together to use your own colors, and pick two that contrast:

```xml
<ui:BezelButton
    Content="Start"
    Background="DarkGreen"
    Foreground="White"
    Padding="12,6" />
```

`BorderBrush`, `MinorBorderBrush1` and `PressedBrush` set the bevel and the pressed face.
The toggle button also has `MinorBackground1`.
`Padding` sets the space between the caption and the bevel.
