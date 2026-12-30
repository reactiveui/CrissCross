// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ApplicationThemeManager</c> and <c>ThemeChangedEventArgs</c>.</summary>
public sealed class ApplicationThemeManagerPropertyTests
{
    /// <summary>Both answers to whether the accent is updated.</summary>
    private static readonly bool[] Choices = [true, false];

    /// <summary>Verifies the system theme decides the applied theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplySystemTheme_FollowsWindows()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            foreach (var accent in Choices)
            {
                ApplicationThemeManager.ApplySystemTheme(accent);
                var expected = ApplicationThemeManager.GetSystemTheme() switch
                {
                    SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow => ApplicationTheme.Dark,
                    SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite => ApplicationTheme.HighContrast,
                    _ => ApplicationTheme.Light,
                };
                if (ApplicationThemeManager.GetAppTheme() != expected)
                {
                    return false;
                }
            }

            ApplicationThemeManager.ApplySystemTheme();
            var followed = ApplicationThemeManager.GetSystemTheme() == SystemThemeManager.GetCachedSystemTheme()
                && ApplicationThemeManager.IsSystemHighContrast() == SystemParameters.HighContrast;
            ApplicationThemeManager.Apply(ApplicationTheme.Light);
            return followed;
        }
    }

    /// <summary>Verifies an element receives the application resources in place of old library dictionaries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_ToAnElement_CopiesTheResources()
    {
        ApplicationThemeManager.Apply((FrameworkElement)null!);
        var resources = UiApplication.Current.Resources;
        const string ResourceName = "CrissCrossCopiedResource";
        var value = new object();
        resources[ResourceName] = value;
        var element = new Border();
        var old = new Markup.ControlsDictionary();
        element.Resources.MergedDictionaries.Add(old);
        ApplicationThemeManager.Apply(element);
        resources.Remove(ResourceName);
        await Assert.That(!element.Resources.MergedDictionaries.Contains(old)
            && element.Resources.MergedDictionaries.Count == resources.MergedDictionaries.Count
            && ReferenceEquals(element.Resources[ResourceName], value)).IsTrue();
    }

    /// <summary>Verifies the event data keeps its values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeChangedEventArgs_KeepsItsValues()
    {
        Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(static (theme, red, green, blue) =>
        {
            var color = System.Windows.Media.Color.FromRgb(red, green, blue);
            var args = new ThemeChangedEventArgs(theme, color);
            return args.CurrentApplicationTheme == theme && args.SystemAccent == color;
        });
        await Task.CompletedTask;
    }
}
