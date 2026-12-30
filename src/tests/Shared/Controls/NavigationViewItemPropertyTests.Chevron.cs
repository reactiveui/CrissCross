// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
using Splat;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the chevron, the menu source and the view model click of <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Verifies the menu source becomes the child items, one value becoming one child.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItemsSource_FillsTheChildItems()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[1, 8].Array[0, 4], Gen.String[1, 8], Drawn.Of).Sample(
                static (many, one) =>
                {
                    using var item = new NavigationViewItem { MenuItemsSource = many };
                    var listed = item.MenuItems.Count == many.Length && ReferenceEquals(item.MenuItemsSource, many);
                    for (var i = 0; listed && i < many.Length; i++)
                    {
                        listed = ReferenceEquals(item.MenuItems[i], many[i]);
                    }

                    item.MenuItemsSource = one;
                    var single = item.MenuItems.Count == 1 && ReferenceEquals(item.MenuItems[0], one);
                    item.MenuItemsSource = null;

                    // The property means nothing on other objects and must not disturb them.
                    var other = new Grid();
                    other.SetValue(NavigationViewItem.MenuItemsSourceProperty, many);
                    return listed && single && item.MenuItems.Count == 0 && item.MenuItemsSource is null && other.Children.Count == 0;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }
}
