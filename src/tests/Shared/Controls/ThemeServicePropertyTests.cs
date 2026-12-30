// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using Microsoft.UI.Xaml.Media;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using Microsoft.UI.Xaml.Media;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ThemeService</c>.</summary>
public sealed class ThemeServicePropertyTests
{
    /// <summary>The number of generated cases that each change the application resources.</summary>
    private const int Cases = 15;

    /// <summary>Verifies setting a theme reports whether anything changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetTheme_ReportsAChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var service = new ThemeService();
            Gen.OneOf(Gen.Const(ApplicationTheme.Light), Gen.Const(ApplicationTheme.Dark)).Sample(
                theme =>
                {
                    var differs = service.GetTheme() != theme;
                    return service.SetTheme(theme) == differs && service.GetTheme() == theme && !service.SetTheme(theme);
                },
                iter: Cases,
                threads: 1);
            _ = service.SetTheme(ApplicationTheme.Light);
            return true;
        }
    }

    /// <summary>Verifies the system theme is reported both raw and as an application theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSystemTheme_MapsTheNativeTheme()
    {
        var service = new ThemeService();
        var expected = service.GetNativeSystemTheme() switch
        {
            SystemTheme.Light or SystemTheme.Sunrise or SystemTheme.Flow => ApplicationTheme.Light,
            SystemTheme.Dark or SystemTheme.Glow or SystemTheme.CapturedMotion => ApplicationTheme.Dark,
            SystemTheme.HCBlack or SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCWhite => ApplicationTheme.HighContrast,
            _ => ApplicationTheme.Unknown,
        };
        await Assert.That(service.GetSystemTheme() == expected && service.GetNativeSystemTheme() == ApplicationThemeManager.GetSystemTheme()).IsTrue();
    }

    /// <summary>Verifies the accent comes from a color, a brush or the system.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetAccent_PublishesTheColor()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var service = new ThemeService();
            Gen.Select(UiValues.AnyColor, Gen.Double[0, 1], Drawn.Of).Sample(
                (color, opacity) =>
                {
                    var plain = service.SetAccent(color) && ApplicationAccentColorManager.SystemAccent == color;
                    var brush = new SolidColorBrush(color) { Opacity = opacity };

                    // WinUI keeps the opacity as a float, so the alpha comes from what the brush reports.
                    var expected = color;
                    expected.A = (byte)Math.Round(brush.Opacity * byte.MaxValue);
                    return plain && service.SetAccent(brush) && ApplicationAccentColorManager.SystemAccent == expected;
                },
                iter: Cases,
                threads: 1);
            if (!service.SetSystemAccent())
            {
                return false;
            }

            try
            {
                _ = service.SetAccent((SolidColorBrush)null!);
                return false;
            }
            catch (ArgumentNullException)
            {
                return true;
            }
        }
    }
}
