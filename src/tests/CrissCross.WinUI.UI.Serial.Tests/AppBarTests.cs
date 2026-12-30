// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeItemsControl = Microsoft.UI.Xaml.Controls.ItemsControl;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a loaded <see cref="AppBar"/> answering the requests that any host sends.</summary>
public sealed class AppBarTests
{
    /// <summary>A shown bar lists its items, and shows, hides and refuses to show as it is asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownBar_BindsItsItemsAndAnswersRequests()
    {
        var bar = new AppBar();
        var leftItem = new NativeButton { Content = "Left" };
        var rightItem = new NativeButton { Content = "Right" };
        bar.AppBarLeft.Add(leftItem);
        bar.AppBarRight.Add(rightItem);
        var host = new Host();
        var seen = string.Empty;

        await TestWindow.Show(bar, async () =>
        {
            var left = TestWindow.Find<NativeItemsControl>(bar, "AppBarLeftControl")!;
            var right = TestWindow.Find<NativeItemsControl>(bar, "AppBarRightControl")!;
            var root = TestWindow.Find<NativeGrid>(bar, "BottomAppBar")!;
            var states = VisualStateManager.GetVisualStateGroups(root)[0];
            var bound = $"{left.Items.Contains(leftItem)} {right.Items.Contains(rightItem)}";

            host.ShowAppBar(true);
            var shown = $"{states.CurrentState?.Name} {bar.AppBarIsSticky} {await TestWindow.WaitUntil(() => root.Visibility == Visibility.Visible)}";
            host.AppBarIsSticky(false);
            var unstuck = bar.AppBarIsSticky;
            host.HideAppBar();
            var hidden = $"{states.CurrentState?.Name} {await TestWindow.WaitUntil(() => root.Visibility == Visibility.Collapsed)}";
            bar.AppBarEnabled = false;
            host.ShowAppBar(true);
            var refused = states.CurrentState?.Name;
            seen = $"{bound}|{shown}|{unstuck}|{hidden}|{refused}";
        });

        await Assert.That(seen).IsEqualTo("True True|Shown True True|False|Hidden True|Hidden");
    }

    /// <summary>Stands for a part of the application that asks the bar to change.</summary>
    private sealed class Host : IHaveAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky => false;
    }
}
