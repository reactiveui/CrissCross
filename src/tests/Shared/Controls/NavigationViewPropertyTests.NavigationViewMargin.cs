// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>A source with one entry.</summary>
    private static readonly string[] OneEntry = ["a"];

    /// <summary>Verifies each menu holds the entries of its source: each one, the single object, or nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuSources_FillTheirMenus()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var words = Gen.String[Gen.Char['a', 'c'], 0, 3];
            var sources = Gen.OneOf(
                words.Array[0, 4].Select(static list => new MenuSource(list, [.. list])),
                words.Select(static word => new MenuSource(word, [word])),
                Gen.Int.Select(static number => new MenuSource(number, [number])),
                Gen.Const(new MenuSource(null, [])));
            Gen.Select(sources, sources, Drawn.Of).Sample(
                static (first, second) =>
                {
                    using var view = new NavigationView();
                    return Fills(view, first.Value, first.Entries) && Fills(view, second.Value, second.Entries);
                },
                iter: 40,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the view's properties set on another element are only stored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_OnAnotherElement_AreOnlyStored()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var element = new Button();
            Setting[] settings =
            [
                new(NavigationView.MenuItemsSourceProperty, OneEntry),
                new(NavigationView.FooterMenuItemsSourceProperty, OneEntry),
                new(NavigationView.PaneDisplayModeProperty, NavigationViewPaneDisplayMode.Top),
                new(NavigationView.ItemTemplateProperty, new ControlTemplate()),
                new(NavigationView.IsPaneOpenProperty, false),
                new(NavigationView.TitleBarProperty, new TitleBar()),
                new(NavigationView.AutoSuggestBoxProperty, new AutoSuggestBox()),
                new(NavigationView.BreadcrumbBarProperty, new BreadcrumbBar()),
            ];
            foreach (var (property, value) in settings)
            {
                element.SetValue(property, value);
                if (!Equals(element.GetValue(property), value))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Gives a view one source for both menus and compares what they hold.</summary>
    /// <param name="view">The view.</param>
    /// <param name="source">The source.</param>
    /// <param name="entries">What each menu should hold.</param>
    /// <returns>True when both do.</returns>
    private static bool Fills(NavigationView view, object? source, object[] entries)
    {
        view.MenuItemsSource = source;
        view.FooterMenuItemsSource = source;
        return Holds(view.MenuItems, entries) && Holds(view.FooterMenuItems, entries);
    }

    /// <summary>Compares a menu with the entries expected.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="entries">The entries.</param>
    /// <returns>True when they are the same, in order.</returns>
    private static bool Holds(System.Collections.IList menu, object[] entries)
    {
        if (menu.Count != entries.Length)
        {
            return false;
        }

        for (var i = 0; i < entries.Length; i++)
        {
            if (!Equals(menu[i], entries[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>A menu source and the entries it should give.</summary>
    /// <param name="Value">The source.</param>
    /// <param name="Entries">The entries.</param>
    private readonly record struct MenuSource(object? Value, object[] Entries);

    /// <summary>A property and the value to give it.</summary>
    /// <param name="Property">The property.</param>
    /// <param name="Value">The value.</param>
    private readonly record struct Setting(DependencyProperty Property, object Value);
}
