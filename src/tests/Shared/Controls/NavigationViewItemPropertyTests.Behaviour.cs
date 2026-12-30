// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the behaviour of <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The number of generated cases that each build controls.</summary>
    internal const int Cases = 25;

    /// <summary>Verifies each constructor keeps what it is given, including child items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheirArguments()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String, Gen.Enum<SymbolRegular>(), Gen.Int[0, 3], Drawn.Of).Sample(
                static (name, symbol, children) =>
                {
                    var menu = new List<NavigationViewItem>();
                    for (var i = 0; i < children; i++)
                    {
                        menu.Add(new(typeof(Grid)));
                    }

                    using var typed = new NavigationViewItem(typeof(Border));
                    using var named = new NavigationViewItem(name, typeof(Border));
                    using var withIcon = new NavigationViewItem(name, symbol, typeof(Border));
                    using var parent = new NavigationViewItem(name, symbol, typeof(Border), menu);
                    var adopted = parent.HasMenuItems == (children > 0) && parent.MenuItems.Count == children;
                    foreach (var child in menu)
                    {
                        adopted &= ReferenceEquals(child.NavigationViewItemParent, parent);
                    }

                    return adopted
                        && typed.TargetPageType == typeof(Border)
                        && Equals(named.Content, name) && named.TargetPageType == typeof(Border)
                        && withIcon.Icon is SymbolIcon icon && icon.Symbol == symbol
                        && typed.Id != named.Id && typed.NavigationViewItemParent is null;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies activating and deactivating an item and its parent in every pane state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activate_MarksTheItemAndItsParent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Enum<NavigationViewPaneDisplayMode>(), Gen.Bool, Drawn.Of).Sample(
                static (open, mode, nested) =>
                {
                    var view = new NavigationView { PaneDisplayMode = mode, IsPaneOpen = open };
                    using var parent = new NavigationViewItem("Parent", SymbolRegular.Home24, typeof(Grid));
                    using var item = new NavigationViewItem("Child", SymbolRegular.Home24, typeof(Border));
                    if (nested)
                    {
                        _ = parent.MenuItems.Add(item);
                    }

                    var fluent = mode == NavigationViewPaneDisplayMode.LeftFluent;
                    item.Activate(view);
                    var icon = (SymbolIcon)item.Icon!;
                    var activated = item.IsActive && icon.Filled == fluent
                        && parent.IsExpanded == (nested && open && mode != NavigationViewPaneDisplayMode.Top)
                        && (!nested || open || parent.IsActive);

                    parent.IsExpanded = true;
                    item.Deactivate(view);
                    item.Activate(null!);
                    item.Deactivate(null!);
                    return activated && !item.IsActive && !parent.IsActive && !icon.Filled
                        && parent.IsExpanded == (!nested || open);
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }
}
