// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherTests
{
    /// <summary>A theme choice stores the system theme, the choice and the state through the delegate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChooseTheme_StoresTheSystemThemeTheChoiceAndTheState()
    {
        var switcher = new ThemeSwitcher { ThemeService = new ThemeService() };
        var stored = new List<DependencyProperty>();
        object? choice = null;
        ThemeSwitcher.ChooseTheme(
            switcher,
            nameof(ThemeChoice.System),
            (_, property, value) =>
            {
                stored.Add(property);
                if (property == ThemeSwitcher.SelectedChoiceProperty)
                {
                    choice = value;
                }
            });
        await Assert.That((stored.Count == 3
                && stored[0] == ThemeSwitcher.SystemChoiceProperty
                && stored[1] == ThemeSwitcher.SelectedChoiceProperty
                && stored[2] == ThemeSwitcher.CurrentStateProperty
                && choice is ThemeChoice.System)).IsTrue();
    }
}
