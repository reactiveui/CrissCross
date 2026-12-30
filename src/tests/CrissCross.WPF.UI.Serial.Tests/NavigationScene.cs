// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using ItemsControl = System.Windows.Controls.ItemsControl;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = System.Windows.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A templated navigation view with three menu items and one footer item.</summary>
[DebuggerDisplay("NavigationScene: {Items.Count} items")]
internal sealed class NavigationScene
{
    /// <summary>Initializes a new instance of the <see cref="NavigationScene"/> class.</summary>
    /// <param name="search">The search box of the view, or null.</param>
    internal NavigationScene(AutoSuggestBox? search = null)
    {
        Items =
        [
            Item("Home", typeof(Border)),
            Item("Text", typeof(TextBlock)),
            Item("Button", typeof(Button)),
            Item("Settings", typeof(CheckBox)),
        ];
        View = new();
        View.BeginInit();
        View.AutoSuggestBox = search;
        for (var i = 0; i < Items.Count - 1; i++)
        {
            _ = View.MenuItems.Add(Items[i]);
        }

        _ = View.FooterMenuItems.Add(Items[^1]);
        View.EndInit();
        View.Template = Template();
        _ = View.ApplyTemplate();
    }

    /// <summary>Gets the view.</summary>
    internal ExposedNavigationView View { get; }

    /// <summary>Gets the items, the footer item last.</summary>
    internal IReadOnlyList<NavigationViewItem> Items { get; }

    /// <summary>Gets the position of the selected item.</summary>
    internal int Selected
    {
        get
        {
            for (var i = 0; i < Items.Count; i++)
            {
                if (ReferenceEquals(Items[i], View.SelectedItem))
                {
                    return i;
                }
            }

            return -1;
        }
    }

    /// <summary>Creates a page of one of the types the navigation tests ask for.</summary>
    /// <param name="pageType">The type of page.</param>
    /// <returns>The page.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The tests use no page of that type.</exception>
    internal static FrameworkElement CreatePage(Type pageType) =>
        pageType switch
        {
            _ when pageType == typeof(Border) => new Border(),
            _ when pageType == typeof(TextBlock) => new TextBlock(),
            _ when pageType == typeof(Button) => new Button(),
            _ when pageType == typeof(CheckBox) => new CheckBox(),
            _ when pageType == typeof(System.Windows.Controls.Grid) => new System.Windows.Controls.Grid(),
            _ when pageType == typeof(Canvas) => new Canvas(),
            _ => throw new ArgumentOutOfRangeException(nameof(pageType)),
        };

    /// <summary>Creates a template holding every part the view looks for.</summary>
    /// <returns>The template.</returns>
    internal static ControlTemplate Template()
    {
        var root = new FrameworkElementFactory(typeof(StackPanel));
        Append(root, typeof(NavigationViewContentPresenter), "PART_NavigationViewContentPresenter");
        Append(root, typeof(ItemsControl), "PART_MenuItemsItemsControl");
        Append(root, typeof(ItemsControl), "PART_FooterMenuItemsItemsControl");
        Append(root, typeof(Button), "PART_BackButton");
        Append(root, typeof(Button), "PART_ToggleButton");
        Append(root, typeof(Button), "PART_AutoSuggestBoxSymbolButton");
        return new(typeof(NavigationView)) { VisualTree = root };
    }

    /// <summary>Reads the breadcrumb path as a breadcrumb bar shows it, giving the view a bar if it has none.</summary>
    /// <returns>The identifiers of the items on the path, the root first.</returns>
    internal List<string> Trail()
    {
        View.BreadcrumbBar ??= new();
        List<string> path = [];
        foreach (NavigationViewBreadcrumbItem step in View.BreadcrumbBar.Items)
        {
            path.Add(step.PageId);
        }

        return path;
    }

    /// <summary>Creates a menu item whose tag is its title.</summary>
    /// <param name="title">The title.</param>
    /// <param name="page">The page type.</param>
    /// <returns>The item.</returns>
    private static NavigationViewItem Item(string title, Type page) => new(title, page) { TargetPageTag = title };

    /// <summary>Adds a named part to a template.</summary>
    /// <param name="root">The template root.</param>
    /// <param name="type">The part type.</param>
    /// <param name="name">The part name.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Append(FrameworkElementFactory root, Type type, string name) =>
        root.AppendChild(new(type) { Name = name });
}
