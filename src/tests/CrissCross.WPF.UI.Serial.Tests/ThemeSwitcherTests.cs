// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that <see cref="ThemeSwitcher"/> stores values only through the delegate it is given.</summary>
public sealed class ThemeSwitcherTests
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
        DependencyProperty[] expected = [ThemeSwitcher.SystemChoiceProperty, ThemeSwitcher.SelectedChoiceProperty, ThemeSwitcher.CurrentStateProperty];
        await Assert.That(stored.SequenceEqual(expected) && choice is ThemeChoice.System).IsTrue();
    }
}
