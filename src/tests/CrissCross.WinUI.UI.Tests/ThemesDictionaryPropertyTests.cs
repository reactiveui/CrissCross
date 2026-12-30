// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Markup;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using ThemesDictionary = CrissCross.Reactive.WinUI.UI.Markup.ThemesDictionary;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Markup;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using ThemesDictionary = CrissCross.WinUI.UI.Markup.ThemesDictionary;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ThemesDictionary"/>.</summary>
public sealed class ThemesDictionaryPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ThemesDictionary(),
                SettingCheck.Of<ThemesDictionary, ApplicationTheme>(
                    nameof(ThemesDictionary.Theme),
                    Gen.Enum<ApplicationTheme>().Where(static theme => theme != ApplicationTheme.Unknown),
                    static (owner, value) => owner.Theme = value,
                    static owner => owner.Theme)) > 0)).IsTrue();
}
