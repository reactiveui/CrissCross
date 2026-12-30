// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks an app bar that was opened before the chrome had a template.</summary>
public sealed partial class ModernWindowChromeTests
{
    /// <summary>The template restores an app bar that was opened early, and turning the bar off closes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBar_OpenedBeforeLoad_IsRestoredAndClosesWhenTurnedOff()
    {
        var chrome = new ModernWindowChrome();
        chrome.ShowAppBar(true);
        var seen = string.Empty;

        await TestWindow.Show(chrome, () =>
        {
            var root = (FrameworkElement)VisualTreeHelper.GetChild(chrome, 0);
            var restored = AppBarState(root);
            chrome.AppBarEnabled = false;
            seen = $"{restored} {chrome.AppBarIsSticky} {AppBarState(root)}";
        });

        await Assert.That(seen).IsEqualTo("AppBarOpen True AppBarClosed");
    }

    /// <summary>Reads the state of the app bar of a template.</summary>
    /// <param name="root">The root of the template.</param>
    /// <returns>The state.</returns>
    private static string AppBarState(FrameworkElement root)
    {
        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            if (string.Equals(group.Name, "AppBarStates", StringComparison.Ordinal))
            {
                return group.CurrentState?.Name ?? string.Empty;
            }
        }

        return string.Empty;
    }
}
