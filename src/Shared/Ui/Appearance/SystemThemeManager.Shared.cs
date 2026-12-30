// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Win32;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Appearance;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public static partial class SystemThemeManager
{
    /// <summary>Maps Windows theme file names to system themes.</summary>
    private static readonly ThemeFileMapping[] _themeFileMappings =
    [
        new("basic.theme", SystemTheme.Light),
        new("aero.theme", SystemTheme.Light),
        new("dark.theme", SystemTheme.Dark),
        new("hcblack.theme", SystemTheme.HCBlack),
        new("hcwhite.theme", SystemTheme.HCWhite),
        new("hc1.theme", SystemTheme.HC1),
        new("hc2.theme", SystemTheme.HC2),
        new("themea.theme", SystemTheme.Glow),
        new("themeb.theme", SystemTheme.CapturedMotion),
        new("themec.theme", SystemTheme.Sunrise),
        new("themed.theme", SystemTheme.Flow),
    ];

    /// <summary>Returns the cached Windows theme, reading the registry if the cache has no theme.</summary>
    /// <returns>The detected Windows theme.</returns>
    public static SystemTheme GetCachedSystemTheme()
    {
        if (_state.CachedTheme != SystemTheme.Unknown)
        {
            return _state.CachedTheme;
        }

        UpdateSystemThemeCache();

        return _state.CachedTheme;
    }
}
