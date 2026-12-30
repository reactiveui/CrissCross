// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ApplicationThemeManager</c> and <c>ThemeChangedEventArgs</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ApplicationThemeManagerPropertyTests
#else
public sealed partial class ApplicationThemeManagerPropertyTests
#endif
{
    /// <summary>The number of generated cases that each swap the theme.</summary>
    private const int Cases = 12;

    /// <summary>Verifies applying a theme remembers it, announces it and answers the matching questions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Apply_RemembersAndAnnouncesTheTheme()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Enum<WindowBackdropType>(), Gen.Bool, Gen.Int[0, 2], Drawn.Of).Sample(
                static (theme, backdrop, accent, overload) =>
                {
                    var before = ApplicationThemeManager.GetAppTheme();
                    List<ThemeChangedEventArgs> announced = [];
                    EventHandler<ThemeChangedEventArgs> handler = (_, args) => announced.Add(args);
                    ApplicationThemeManager.Changed += handler;
                    ApplyWith(theme, backdrop, accent, overload);
                    ApplicationThemeManager.Changed -= handler;
                    var expected = theme == ApplicationTheme.Unknown ? before : theme;
                    var told = theme == ApplicationTheme.Unknown
                        ? announced.Count == 0
                        : announced.Count == 1 && announced[0].CurrentApplicationTheme == theme
                            && announced[0].SystemAccent == ApplicationAccentColorManager.SystemAccent;
                    return told && ApplicationThemeManager.GetAppTheme() == expected && Answers(expected);
                },
                iter: Cases,
                threads: 1);
            ApplicationThemeManager.Apply(ApplicationTheme.Light);
            return true;
        }
    }

    /// <summary>A dictionary written in place is not taken for one of the library's.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_KeepsADictionaryWithoutAnAddress()
    {
        var element = new Grid();
        var written = new ResourceDictionary();
        element.Resources.MergedDictionaries.Add(written);
        ApplicationThemeManager.Apply(element);
        await Assert.That(element.Resources.MergedDictionaries.Contains(written)).IsTrue();
    }

    /// <summary>Applies a theme through one of the overloads.</summary>
    /// <param name="theme">The theme.</param>
    /// <param name="backdrop">The backdrop.</param>
    /// <param name="accent">True to update the accent.</param>
    /// <param name="overload">The overload to use.</param>
    private static void ApplyWith(ApplicationTheme theme, WindowBackdropType backdrop, bool accent, int overload)
    {
        switch (overload)
        {
            case 0:
                {
                    ApplicationThemeManager.Apply(theme);
                    break;
                }

            case 1:
                {
                    ApplicationThemeManager.Apply(theme, backdrop);
                    break;
                }

            default:
                {
                    ApplicationThemeManager.Apply(theme, backdrop, accent);
                    break;
                }
        }
    }

    /// <summary>Gets whether a system theme is dark.</summary>
    /// <param name="system">The system theme.</param>
    /// <returns>True when dark.</returns>
    private static bool IsDark(SystemTheme system) =>
        system is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow;

    /// <summary>Gets whether a system theme is light.</summary>
    /// <param name="system">The system theme.</param>
    /// <returns>True when light.</returns>
    private static bool IsLight(SystemTheme system) =>
        system is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise;

    /// <summary>Checks the matching questions against the applied theme.</summary>
    /// <param name="applied">The applied theme.</param>
    /// <returns>True when every answer follows the theme and the system theme.</returns>
    private static bool Answers(ApplicationTheme applied)
    {
        var system = ApplicationThemeManager.GetSystemTheme();
        var dark = IsDark(system);
        var light = IsLight(system);
        var matches = applied switch
        {
            ApplicationTheme.Dark => dark,
            ApplicationTheme.Light => light,
            ApplicationTheme.HighContrast => SystemThemeManager.HighContrast,
            _ => false,
        };
        return ApplicationThemeManager.IsHighContrast() == (applied == ApplicationTheme.HighContrast)
            && ApplicationThemeManager.IsAppMatchesSystem() == matches
            && ApplicationThemeManager.IsMatchedDark() == (applied == ApplicationTheme.Dark && dark)
            && ApplicationThemeManager.IsMatchedLight() == (applied == ApplicationTheme.Light && light);
    }
}
