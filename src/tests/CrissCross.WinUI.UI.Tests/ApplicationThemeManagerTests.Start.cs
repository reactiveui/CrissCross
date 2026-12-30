// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ResourceDictionary = Microsoft.UI.Xaml.ResourceDictionary;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the theme that an application starts with.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Without theme resources the theme that WinUI started with counts.</summary>
    /// <param name="requested">The theme that WinUI started with.</param>
    /// <param name="expected">The application theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Microsoft.UI.Xaml.ApplicationTheme.Light, ApplicationTheme.Light)]
    [Arguments(Microsoft.UI.Xaml.ApplicationTheme.Dark, ApplicationTheme.Dark)]
    public async Task ReadStartTheme_WithoutThemeResources_TakesTheThemeOfWinUi(
        Microsoft.UI.Xaml.ApplicationTheme requested,
        ApplicationTheme expected) =>
        await Assert.That(ApplicationThemeManager.ReadStartTheme(new(), requested)).IsEqualTo(expected);

    /// <summary>Theme resources merged anywhere in the dictionaries decide the theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadStartTheme_WithThemeResources_TakesTheirTheme()
    {
        var resources = new ResourceDictionary();
        var holder = new ResourceDictionary();
        holder.MergedDictionaries.Add(new ThemesDictionary { Theme = ApplicationTheme.HighContrast });
        resources.MergedDictionaries.Add(holder);

        var theme = ApplicationThemeManager.ReadStartTheme(resources, Microsoft.UI.Xaml.ApplicationTheme.Light);

        await Assert.That(theme).IsEqualTo(ApplicationTheme.HighContrast);
    }
}
