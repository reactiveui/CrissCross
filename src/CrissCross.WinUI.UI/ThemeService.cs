// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Lets you set the app theme.</summary>
public partial class ThemeService : IThemeService
{
    /// <inheritdoc />
    public virtual ApplicationTheme GetSystemTheme() => ToApplicationTheme(ApplicationThemeManager.GetSystemTheme());

    /// <summary>Finds the application theme that a Windows theme stands for.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <returns>The application theme, or <see cref="ApplicationTheme.Unknown"/> for a theme that is not known.</returns>
    internal static ApplicationTheme ToApplicationTheme(SystemTheme systemTheme) => systemTheme switch
    {
        SystemTheme.Light or SystemTheme.Sunrise or SystemTheme.Flow => ApplicationTheme.Light,
        SystemTheme.Dark or SystemTheme.Glow or SystemTheme.CapturedMotion => ApplicationTheme.Dark,
        SystemTheme.HCBlack or SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCWhite => ApplicationTheme.HighContrast,
        _ => ApplicationTheme.Unknown,
    };
}
