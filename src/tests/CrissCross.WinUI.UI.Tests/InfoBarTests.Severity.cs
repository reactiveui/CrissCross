// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using InfoBarSeverity = CrissCross.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the states that a shown bar takes.</summary>
public sealed partial class InfoBarTests
{
    /// <summary>The template shows the severity, and whether the bar is open and can be closed.</summary>
    /// <param name="severity">The severity.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(InfoBarSeverity.Informational)]
    [Arguments(InfoBarSeverity.Success)]
    [Arguments(InfoBarSeverity.Warning)]
    [Arguments(InfoBarSeverity.Error)]
    public async Task Template_FollowsTheSeverity(InfoBarSeverity severity)
    {
        var bar = new InfoBar { IsOpen = true, IsClosable = false, Severity = severity };
        var seen = string.Empty;

        await TestWindow.Show(bar, () => seen = States((FrameworkElement)VisualTreeHelper.GetChild(bar, 0)));

        await Assert.That(seen).IsEqualTo($"Open NotClosable {severity}");
    }

    /// <summary>Reads the current states of a template.</summary>
    /// <param name="root">The root of the template.</param>
    /// <returns>The open, close button and severity states.</returns>
    private static string States(FrameworkElement root)
    {
        var current = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            current[group.Name] = group.CurrentState?.Name ?? string.Empty;
        }

        return $"{current["OpenStates"]} {current["CloseButtonStates"]} {current["SeverityStates"]}";
    }
}
