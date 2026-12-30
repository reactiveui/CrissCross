// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Documents;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = System.Windows.Controls.StackPanel;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Documents;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = System.Windows.Controls.StackPanel;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>A system theme maps to the choice that shows it.</summary>
    /// <param name="theme">The theme.</param>
    /// <param name="choice">The choice.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ApplicationTheme.Dark, ThemeChoice.Dark)]
    [Arguments(ApplicationTheme.HighContrast, ThemeChoice.HighContrast)]
    [Arguments(ApplicationTheme.Light, ThemeChoice.Light)]
    [Arguments(ApplicationTheme.Unknown, ThemeChoice.Light)]
    public async Task ThemeSwitcher_ShowsTheSystemTheme(ApplicationTheme theme, ThemeChoice choice) =>
        await Assert.That(ThemeSwitcher.ToThemeChoice(theme)).IsEqualTo(choice);

    /// <summary>A switcher with no theme service of its own applies the choice and reports the command ran.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeSwitcher_AppliesAChoiceWithoutItsOwnService()
    {
        var switcher = new ThemeSwitcher();
        var reported = 0;
        switcher.ApplyThemeCommand.CanExecuteChanged += (_, _) => reported++;
        switcher.ApplyThemeCommand.Execute(ThemeChoice.Light);
        await Assert.That(reported).IsEqualTo(1);
        await Assert.That(switcher.SelectedChoice).IsEqualTo(ThemeChoice.Light);
    }
}
