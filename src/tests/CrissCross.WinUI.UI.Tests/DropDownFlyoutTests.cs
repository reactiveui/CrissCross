// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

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

/// <summary>Checks <see cref="DropDownFlyout"/>.</summary>
public sealed partial class DropDownFlyoutTests
{
    /// <summary>The width of the owner, wider than a short menu needs.</summary>
    private const double OwnerWidth = 400D;

    /// <summary>A flyout opens below its owner at least as wide as the owner, closes again and reports both.</summary>
    /// <param name="asMenu">Whether the flyout is a menu.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task SetIsOpen_OpensAndClosesTheFlyout(bool asMenu)
    {
        var seen = string.Empty;
        var owner = new Button { Width = OwnerWidth, Content = "owner" };
        var content = new TextBlock { Text = "a" };
        var item = new MenuFlyoutItem { Text = "a" };
        var menu = new MenuFlyout();
        menu.Items.Add(item);
        var flyout = asMenu ? (Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase)menu : new Flyout { Content = content };
        var opened = 0;
        var closed = 0;
        var dropDown = new DropDownFlyout(owner, (_, _) => opened++, (_, _) => closed++);
        dropDown.SetIsOpen(true);
        dropDown.Attach("not a flyout");
        dropDown.Attach(new Flyout());
        dropDown.Attach(flyout);

        // An owner that is not shown cannot show its flyout.
        dropDown.SetIsOpen(true);
        await TestWindow.Show(owner, async () =>
        {
            dropDown.SetIsOpen(false);
            dropDown.SetIsOpen(true);
            _ = await TestWindow.WaitUntil(() => opened == 1);
            var presenter = Presenter(owner, asMenu ? item : content);
            var width = presenter >= OwnerWidth;
            dropDown.SetIsOpen(false);
            _ = await TestWindow.WaitUntil(() => closed == 1);
            seen = $"{opened} {closed} {width}";
            dropDown.Attach(null);
        });

        await Assert.That(seen).IsEqualTo("1 1 True");
    }

    /// <summary>Gets the minimum width of the open popup that holds an element.</summary>
    /// <param name="owner">The owner of the flyout.</param>
    /// <param name="element">An element in the flyout.</param>
    /// <returns>The minimum width, or zero when no popup holds the element.</returns>
    private static double Presenter(Button owner, Microsoft.UI.Xaml.FrameworkElement element)
    {
        for (Microsoft.UI.Xaml.DependencyObject? node = element; node is not null; node = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(node))
        {
            if (node is Control { MinWidth: > 0D } presenter && node is (FlyoutPresenter or MenuFlyoutPresenter))
            {
                return presenter.MinWidth;
            }
        }

        return owner.XamlRoot is null ? 0D : double.NaN;
    }
}
