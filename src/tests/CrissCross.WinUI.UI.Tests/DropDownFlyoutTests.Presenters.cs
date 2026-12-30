// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using AppBarButton = Microsoft.UI.Xaml.Controls.AppBarButton;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Flyout = Microsoft.UI.Xaml.Controls.Flyout;
using ListView = Microsoft.UI.Xaml.Controls.ListView;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AppBarButton = Microsoft.UI.Xaml.Controls.AppBarButton;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Flyout = Microsoft.UI.Xaml.Controls.Flyout;
using ListView = Microsoft.UI.Xaml.Controls.ListView;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which open popup belongs to the flyout.</summary>
public sealed partial class DropDownFlyoutTests
{
    /// <summary>A flyout with content is shown by a control with that content, and by no other control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPresenter_ContentFlyout_NeedsTheSameContent()
    {
        var content = new TextBlock();
        var flyout = new Flyout { Content = content };
        var holder = new Button { Content = content };

        var seen = $"{DropDownFlyout.IsPresenter(flyout, holder)} {DropDownFlyout.IsPresenter(flyout, new Button())}"
            + $" {DropDownFlyout.IsPresenter(new Flyout(), new Button())} {DropDownFlyout.IsPresenter(flyout, new ListView())}";

        await Assert.That(seen).IsEqualTo("True False False False");
    }

    /// <summary>A menu is shown only by a list of its items, and other flyouts by nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPresenter_MenusAndOtherFlyouts_DoNotMatchOtherControls()
    {
        var menu = new MenuFlyout();
        menu.Items.Add(new MenuFlyoutItem());

        var seen = $"{DropDownFlyout.IsPresenter(menu, new Button())} {DropDownFlyout.IsPresenter(menu, new ListView())}"
            + $" {DropDownFlyout.IsPresenter(new MenuFlyout(), new ListView())} {DropDownFlyout.IsPresenter(new CommandBarFlyout(), new Button())}"
            + $" {DropDownFlyout.IsPresenter(null, new Button())}";

        await Assert.That(seen).IsEqualTo("False False False False False");
    }

    /// <summary>A command bar flyout opens and reports it, though no popup is taken as its presenter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetIsOpen_CommandBarFlyout_ReportsOpening()
    {
        var owner = new Button { Content = "owner" };
        var flyout = new CommandBarFlyout();
        flyout.PrimaryCommands.Add(new AppBarButton { Label = "a" });
        var opened = 0;
        var closed = 0;
        var dropDown = new DropDownFlyout(owner, (_, _) => opened++, (_, _) => closed++);
        dropDown.Attach(flyout);
        var seen = false;

        await TestWindow.Show(owner, async () =>
        {
            dropDown.SetIsOpen(true);
            seen = await TestWindow.WaitUntil(() => opened == 1);
            dropDown.SetIsOpen(false);
            _ = await TestWindow.WaitUntil(() => closed == 1);
            dropDown.Attach(null);
        });

        await Assert.That(seen).IsTrue();
    }
}
