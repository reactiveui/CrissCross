// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how every Windows theme maps to the app theme, its resource file and its colors.</summary>
public sealed class ThemeRulesPropertyTests
{
    /// <summary>The name given for a high contrast theme Windows does not name.</summary>
    private const string Other = "Other";

    /// <summary>The names of theme resource files, and one that names no theme.</summary>
    private static readonly string[] FileNames = ["HC1", "HC2", "HCBlack", "HCWhite", "HighContrast", "Light", "Dark", Other];

    /// <summary>The Windows themes and the app theme each stands for.</summary>
    private static readonly Dictionary<SystemTheme, ApplicationTheme> Expected = new()
    {
        [SystemTheme.Unknown] = ApplicationTheme.Unknown,
        [SystemTheme.Custom] = ApplicationTheme.Unknown,
        [SystemTheme.Light] = ApplicationTheme.Light,
        [SystemTheme.Sunrise] = ApplicationTheme.Light,
        [SystemTheme.Flow] = ApplicationTheme.Light,
        [SystemTheme.Dark] = ApplicationTheme.Dark,
        [SystemTheme.Glow] = ApplicationTheme.Dark,
        [SystemTheme.CapturedMotion] = ApplicationTheme.Dark,
        [SystemTheme.HCBlack] = ApplicationTheme.HighContrast,
        [SystemTheme.HC1] = ApplicationTheme.HighContrast,
        [SystemTheme.HC2] = ApplicationTheme.HighContrast,
        [SystemTheme.HCWhite] = ApplicationTheme.HighContrast,
    };

    /// <summary>Verifies each Windows theme stands for one app theme, light when an app must have one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemThemes_MapToTheirAppTheme() =>
        await Assert.That(static () => Gen.Enum<SystemTheme>().Sample(static system =>
        {
            var reported = Expected[system];
            return ThemeRules.ToReportedTheme(system) == reported
                && ThemeRules.ToApplicationTheme(system)
                    == (reported == ApplicationTheme.Unknown ? ApplicationTheme.Light : reported);
        })).ThrowsNothing();

    /// <summary>Verifies the resource file and the fallback color of every pair of themes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Themes_PickTheirFileAndColor() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Enum<SystemTheme>(), Drawn.Of).Sample(
            static (app, system) =>
            {
                var named = system is SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite;
                var name = app switch
                {
                    ApplicationTheme.Dark => "Dark",
                    ApplicationTheme.HighContrast => named ? system.ToString() : Other,
                    _ => "Light",
                };
                var color = Drawn.Of(app, system) switch
                {
                    (ApplicationTheme.Dark, _) or (ApplicationTheme.HighContrast, SystemTheme.HCBlack) => 0xFF202020,
                    (ApplicationTheme.HighContrast, SystemTheme.HC1) => 0xFF2D3236,
                    (ApplicationTheme.HighContrast, SystemTheme.HC2) => 0xFF000000,
                    (ApplicationTheme.HighContrast, _) => 0xFFFFFAEF,
                    _ => 0xFFFAFAFA,
                };
                return ThemeRules.ThemeName(app, system, Other) == name
                    && ThemeRules.FallbackBackground(app, system) == color;
            },
            iter: 1000)).ThrowsNothing();

    /// <summary>Verifies an app follows Windows only when both are the same kind of theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_ComparesTheKindOfTheme() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Enum<SystemTheme>(), Gen.Bool, Drawn.Of).Sample(
            static (app, system, highContrast) => ThemeRules.Matches(app, system, highContrast) == app switch
            {
                ApplicationTheme.HighContrast => highContrast,
                ApplicationTheme.Unknown => false,
                _ => Expected[system] == app,
            },
            iter: 1000)).ThrowsNothing();

    /// <summary>Verifies the theme is read from a resource file address, high contrast first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromDictionaryAddress_ReadsTheFileName() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, FileNames.Length - 1], Gen.Bool, Drawn.Of).Sample(static (index, spaced) =>
        {
            var name = FileNames[index];
            var address = $"pack://application:,,,/Resources/Theme/{name}.xaml";
            var expected = name switch
            {
                "Light" => ApplicationTheme.Light,
                "Dark" => ApplicationTheme.Dark,
                "Other" => ApplicationTheme.Unknown,
                _ => ApplicationTheme.HighContrast,
            };
            return ThemeRules.FromDictionaryAddress(spaced ? $"  {address} " : address) == expected;
        })).ThrowsNothing();
}
