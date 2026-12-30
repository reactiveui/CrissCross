// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Executors;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Flyout = Microsoft.UI.Xaml.Controls.Flyout;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Flyout = Microsoft.UI.Xaml.Controls.Flyout;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the replacing of the flyout of a <see cref="DropDownFlyout"/>.</summary>
public sealed partial class DropDownFlyoutTests
{
    /// <summary>A replaced flyout no longer reports, and the new one does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_ReplacingTheFlyout_StopsFollowingTheOldOne()
    {
        var seen = string.Empty;
        var owner = new Button { Content = "owner" };
        var old = new Flyout { Content = new TextBlock { Text = "old" } };
        var current = new Flyout { Content = new TextBlock { Text = "new" } };
        var opened = 0;
        var closed = 0;
        var dropDown = new DropDownFlyout(owner, (_, _) => opened++, (_, _) => closed++);
        dropDown.Attach(old);
        dropDown.Attach(current);
        await TestWindow.Show(owner, async () =>
        {
            var oldClosed = false;
            old.Closed += (_, _) => oldClosed = true;
            old.ShowAt(owner);
            _ = await TestWindow.WaitUntil(() => old.IsOpen);
            old.Hide();
            _ = await TestWindow.WaitUntil(() => oldClosed);
            var fromOld = $"{opened} {closed}";
            dropDown.SetIsOpen(true);
            _ = await TestWindow.WaitUntil(() => opened == 1);
            dropDown.SetIsOpen(false);
            _ = await TestWindow.WaitUntil(() => closed == 1);
            seen = $"{fromOld} {opened} {closed}";
            dropDown.Attach(null);
        });

        await Assert.That(seen).IsEqualTo("0 0 1 1");
    }

    /// <summary>Opening does nothing without a flyout, and nothing for an owner that is in no window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetIsOpen_WithoutAFlyoutOrAWindow_OpensNothing()
    {
        var flyout = new Flyout { Content = new TextBlock { Text = "content" } };
        var dropDown = new DropDownFlyout(new Button(), static (_, _) => { }, static (_, _) => { });

        dropDown.SetIsOpen(true);
        dropDown.Attach(flyout);
        dropDown.SetIsOpen(true);

        await Assert.That(flyout.IsOpen).IsFalse();
    }
}
