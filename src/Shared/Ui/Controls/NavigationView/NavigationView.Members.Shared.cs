// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Threading;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
#else
using CrissCross.WinUI.UI.Animations;
#endif
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Splat;
#else
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Animations;
#else
using CrissCross.WPF.UI.Animations;
#endif
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries declare the same way.</content>
public partial class NavigationView
{
    /// <summary>Template element represented by the <c>PART_MenuItemsItemsControl</c> name.</summary>
    private const string TemplateElementNavigationViewContentPresenter = "PART_NavigationViewContentPresenter";

    /// <summary>Template element represented by the <c>PART_MenuItemsItemsControl</c> name.</summary>
    private const string TemplateElementMenuItemsItemsControl = "PART_MenuItemsItemsControl";

    /// <summary>Template element represented by the <c>PART_FooterMenuItemsItemsControl</c> name.</summary>
    private const string TemplateElementFooterMenuItemsItemsControl = "PART_FooterMenuItemsItemsControl";

    /// <summary>Template element represented by the <c>PART_BackButton</c> name.</summary>
    private const string TemplateElementBackButton = "PART_BackButton";

    /// <summary>Template element represented by the <c>PART_ToggleButton</c> name.</summary>
    private const string TemplateElementToggleButton = "PART_ToggleButton";

    /// <summary>Template element represented by the <c>PART_AutoSuggestBoxSymbolButton</c> name.</summary>
    private const string TemplateElementAutoSuggestBoxSymbolButton = "PART_AutoSuggestBoxSymbolButton";

    /// <summary>The title bar's left clearance when the pane is open.</summary>
    private static readonly Thickness titleBarPaneOpenMargin = new(35, 0, 0, 0);

    /// <summary>The title bar's left clearance when the pane is compact.</summary>
    private static readonly Thickness titleBarPaneCompactMargin = new(55, 0, 0, 0);

    /// <summary>The default search box margins when a title bar is present.</summary>
    private static readonly Thickness autoSuggestBoxMargin = new(8, 8, 8, 16);

    /// <summary>The top space reserved above the frame for the title bar.</summary>
    private static readonly Thickness frameMargin = new(0, 50, 0, 0);

    /// <summary>The page type navigation views dictionary.</summary>
    private readonly Dictionary<Type, INavigationViewItem> _pageTypeNavigationViewsDictionary = [];

    /// <summary>The current navigation path projected into breadcrumb labels and identifiers.</summary>
    private readonly ObservableCollection<NavigationViewBreadcrumbItem> _breadcrumbBarItems = [];

    /// <summary>The values that change while the instance is in use.</summary>
    private NavigationViewState _state = new() { CurrentIndexInJournal = -1 };

    /// <summary>Prevents multiple calls from disposing the navigation resources twice.</summary>
    private int _disposed;

    /// <summary>Reads the attached header content from a page.</summary>
    /// <param name="target">The page that may supply a header.</param>
    /// <returns>The attached content, or null if none is set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static object? GetHeaderContent(FrameworkElement target) => target?.GetValue(HeaderContentProperty);

    /// <summary>Releases the disposable resources owned by the navigation view.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Lets derived views respond to a change in rendered width or height.</summary>
    /// <param name="sender">The view whose size changed.</param>
    /// <param name="e">The old and new sizes.</param>
    protected virtual void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        // TODO: Update reveal
    }

    /// <summary>Attempts to move to the previous journal entry when the back button is clicked.</summary>
    /// <param name="sender">The back button.</param>
    /// <param name="e">The click event data.</param>
    protected virtual void OnBackButtonClick(object sender, RoutedEventArgs e) => GoBack();

    /// <summary>Opens a closed pane or closes an open pane when the toggle button is clicked.</summary>
    /// <param name="sender">The pane toggle button.</param>
    /// <param name="e">The click event data.</param>
    protected virtual void OnToggleButtonClick(object sender, RoutedEventArgs e) => IsPaneOpen = !IsPaneOpen;

    /// <summary>Applies the changed item template to the main and footer menus.</summary>
    protected virtual void OnItemTemplateChanged() => UpdateMenuItemsTemplate();

    /// <summary>Tries to open the page identified by the selected breadcrumb.</summary>
    /// <param name="sender">The breadcrumb bar that raised the event.</param>
    /// <param name="e">The event data containing the selected breadcrumb item.</param>
    protected virtual void BreadcrumbBarOnItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs e)
    {
        if (e?.Item is not NavigationViewBreadcrumbItem item)
        {
            return;
        }

        _ = Navigate(item.PageId);
    }

    /// <summary>Registers both the main and footer items in the destination lookups.</summary>
    protected virtual void AddItemsToDictionaries()
    {
        AddItemsToDictionaries(MenuItems);
        AddItemsToDictionaries(FooterMenuItems);
    }

    /// <summary>Adds search suggestions from both the main and footer menus.</summary>
    protected virtual void AddItemsToAutoSuggestBoxItems()
    {
        AddItemsToAutoSuggestBoxItems(MenuItems);
        AddItemsToAutoSuggestBoxItems(FooterMenuItems);
    }

    /// <summary>Applies the item template to the main and footer menus.</summary>
    protected virtual void UpdateMenuItemsTemplate()
    {
        UpdateMenuItemsTemplate(MenuItems);
        UpdateMenuItemsTemplate(FooterMenuItems);
    }

    /// <summary>Gets the template child.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="name">The name.</param>
    /// <param name="typeHint">The typed template-child hint.</param>
    /// <returns>An instance of T.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <c>GetTemplateChild(name) is not T dependencyObject</c>.</exception>
    protected T GetTemplateChild<T>(string name, T? typeHint)
        where T : DependencyObject
    {
        _ = typeHint;
        if (GetTemplateChild(name) is not T dependencyObject)
        {
            throw new ArgumentNullException(name);
        }

        return dependencyObject;
    }
}
