// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.ThemeParityFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Verifies Avalonia exposes a dedicated high contrast theme variant.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AvaloniaHighContrastThemeVariant_UsesDedicatedKeyAndDarkInheritance()
    {
        await Assert.That(ApplicationThemeManager.HighContrastThemeVariant.Key).IsEqualTo(HighContrastTheme);
        await Assert.That(ApplicationThemeManager.HighContrastThemeVariant.InheritVariant).IsSameReferenceAs(ThemeVariant.Dark);
    }

    /// <summary>Verifies Avalonia's fluent resource dictionary includes all supported theme dictionaries.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AvaloniaFluentTheme_WhenLoaded_IncludesHighContrastThemeResources()
    {
        var assembly = typeof(ApplicationThemeManager).Assembly.GetName().Name;
        var styles = (Styles)AvaloniaXamlLoader.Load(new($"avares://{assembly}/Resources/FluentTheme.axaml"));

        await Assert.That(styles.Resources.ThemeDictionaries.ContainsKey(ThemeVariant.Dark)).IsTrue();
        await Assert.That(styles.Resources.ThemeDictionaries.ContainsKey(ThemeVariant.Light)).IsTrue();
        await Assert.That(styles.Resources.ThemeDictionaries.ContainsKey(ApplicationThemeManager.HighContrastThemeVariant)).IsTrue();

        await Assert.That(File.Exists(GetAvaloniaThemePath(HighContrastTheme))).IsTrue();
    }

    /// <summary>Verifies Avalonia high contrast keeps the Light and Dark semantic resource key contract.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AvaloniaHighContrastTheme_KeepsLightAndDarkResourceKeysInParity()
    {
        var lightKeys = ReadResourceKeys(GetAvaloniaThemePath("Light"));
        var darkKeys = ReadResourceKeys(GetAvaloniaThemePath("Dark"));
        var highContrastKeys = ReadResourceKeys(GetAvaloniaThemePath(HighContrastTheme));

        await Assert.That(GetMissingKeys(lightKeys, highContrastKeys)).IsEmpty();
        await Assert.That(GetMissingKeys(darkKeys, highContrastKeys)).IsEmpty();
        await Assert.That(GetMissingKeys(highContrastKeys, lightKeys)).IsEmpty();
        await Assert.That(GetMissingKeys(highContrastKeys, darkKeys)).IsEmpty();
    }

    /// <summary>Verifies high contrast dictionaries keep primary text readable on their application surface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HighContrastThemes_KeepPrimaryTextReadableOnTheApplicationSurface()
    {
        var avaloniaColors = ReadColorResources(GetAvaloniaThemePath(HighContrastTheme));
        var wpfColors = ReadColorResources(GetWpfThemePath("HCBlack"));

        await Assert.That(GetContrast(avaloniaColors["TextFillColorPrimary"], avaloniaColors["ApplicationBackgroundColor"]))
            .IsGreaterThanOrEqualTo(PrimaryTextMinimumContrast);
        await Assert.That(GetContrast(wpfColors["SystemColorWindowTextColor"], wpfColors["ApplicationBackgroundColor"]))
            .IsGreaterThanOrEqualTo(PrimaryTextMinimumContrast);
    }
}
