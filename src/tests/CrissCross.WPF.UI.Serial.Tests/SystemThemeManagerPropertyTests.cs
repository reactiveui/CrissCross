// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SystemThemeManager</c>.</summary>
public sealed class SystemThemeManagerPropertyTests
{
    /// <summary>Verifies a theme file path names its theme, whatever the case and folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task GetThemeFromPath_ReadsTheFileName()
    {
        Drawn<string, SystemTheme>[] files =
        [
            Drawn.Of("basic.theme", SystemTheme.Light),
            Drawn.Of("aero.theme", SystemTheme.Light),
            Drawn.Of("dark.theme", SystemTheme.Dark),
            Drawn.Of("hcblack.theme", SystemTheme.HCBlack),
            Drawn.Of("hcwhite.theme", SystemTheme.HCWhite),
            Drawn.Of("hc1.theme", SystemTheme.HC1),
            Drawn.Of("hc2.theme", SystemTheme.HC2),
            Drawn.Of("themea.theme", SystemTheme.Glow),
            Drawn.Of("themeb.theme", SystemTheme.CapturedMotion),
            Drawn.Of("themec.theme", SystemTheme.Sunrise),
            Drawn.Of("themed.theme", SystemTheme.Flow),
            Drawn.Of("custom.deskthemepack", SystemTheme.Unknown),
        ];
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Resources", "Themes");
        Gen.Select(Gen.Int[0, files.Length - 1], Gen.Bool, Drawn.Of).Sample((index, upper) =>
        {
            var path = $" {Path.Combine(folder, files[index].First)} ";
            return SystemThemeManager.GetThemeFromPath(upper ? path.ToUpperInvariant() : path) == files[index].Second;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the app color setting wins when it is zero or one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetThemeFromSettings_PrefersTheAppSetting()
    {
        var setting = Gen.Int[-1, 3].Select(static value => value < 0 ? null : (object?)value);
        Gen.Select(setting, setting, Drawn.Of).Sample(static (apps, system) =>
        {
            var chosen = apps is 0 or 1 ? apps : system;
            var expected = Equals(chosen, 0) ? SystemTheme.Dark : SystemTheme.Light;
            return SystemThemeManager.GetThemeFromSettings(apps, system) == expected;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the values taken from Windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_ComeFromWindows()
    {
        SystemThemeManager.UpdateSystemThemeCache();
        var cached = SystemThemeManager.GetCachedSystemTheme();
        await Assert.That(cached != SystemTheme.Unknown
            && SystemThemeManager.GetCachedSystemTheme() == cached
            && SystemThemeManager.GlassColor == SystemParameters.WindowGlassColor
            && SystemThemeManager.HighContrast == SystemParameters.HighContrast).IsTrue();
    }
}
