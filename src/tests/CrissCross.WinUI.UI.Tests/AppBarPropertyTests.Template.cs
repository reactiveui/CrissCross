// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using AppBar = CrissCross.Reactive.WinUI.UI.AppBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using AppBar = CrissCross.WinUI.UI.AppBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks an app bar that was opened before it had a template, and one that is in no window.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>The template shows a bar that was opened before it was applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_ForAnOpenBar_ShowsIt()
    {
        var bar = new AppBar();
        AppBar.HandleRootPress(bar, true);
        var state = string.Empty;

        await TestWindow.Show(bar, () =>
        {
            foreach (var group in VisualStateManager.GetVisualStateGroups((FrameworkElement)VisualTreeHelper.GetChild(bar, 0)))
            {
                if (string.Equals(group.Name, "BarStates", StringComparison.Ordinal))
                {
                    state = group.CurrentState?.Name ?? string.Empty;
                }
            }
        });

        await Assert.That(state).IsEqualTo("Shown");
    }

    /// <summary>A bar that is in no window has no content to listen to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListenTo_NoContent_IsAccepted()
    {
        var bar = new AppBar();

        bar.ListenTo(AppBar.GetContent(null));
        AppBar.HandleRootPress(bar, false);

        await Assert.That(AppBar.GetContent(null)).IsNull();
    }
}
