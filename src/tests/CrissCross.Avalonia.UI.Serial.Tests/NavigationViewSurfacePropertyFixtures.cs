// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the navigation view surface tests share.</summary>
internal static class NavigationViewSurfacePropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 25;

    /// <summary>The states of the pane.</summary>
    internal const int Sides = 2;

    /// <summary>The pages shown by two navigations and one step back.</summary>
    internal const int Journeys = 3;

    /// <summary>The most items or clicks in one run.</summary>
    internal const int Most = 4;

    /// <summary>A view which shows its protected members and counts its overrides.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedView")]
    internal sealed class ExposedView : NavigationView
    {
        /// <summary>The name of the back button.</summary>
        internal static readonly string Back = TemplateElementBackButton;

        /// <summary>The name of the toggle button.</summary>
        internal static readonly string Toggle = TemplateElementToggleButton;

        /// <summary>The name of the content presenter.</summary>
        internal static readonly string Presenter = TemplateElementNavigationViewContentPresenter;

        /// <summary>The name of the menu.</summary>
        internal static readonly string Menu = TemplateElementMenuItemsItemsControl;

        /// <summary>The name of the footer menu.</summary>
        internal static readonly string Footer = TemplateElementFooterMenuItemsItemsControl;

        /// <summary>The name of the search button.</summary>
        internal static readonly string Search = TemplateElementAutoSuggestBoxSymbolButton;

        /// <summary>Gets the toggle button presses.</summary>
        internal int Presses { get; private set; }

        /// <summary>Gets the back button presses.</summary>
        internal int Backs { get; private set; }

        /// <summary>Gets the pane changes.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the lists added after asking.</summary>
        internal int Lists { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(NavigationView);

        /// <summary>Adds the items again, then one list by itself.</summary>
        internal void Register()
        {
            AddItemsToDictionaries();
            AddItemsToDictionaries((IEnumerable?)null);
            Lists++;
        }

        /// <inheritdoc/>
        protected override void OnToggleButtonClick(object? sender, RoutedEventArgs e)
        {
            Presses++;
            base.OnToggleButtonClick(sender, e);
        }

        /// <inheritdoc/>
        protected override void OnBackButtonClick(object? sender, RoutedEventArgs e)
        {
            Backs++;
            base.OnBackButtonClick(sender, e);
        }

        /// <inheritdoc/>
        protected override void OnIsPaneOpenChanged(global::Avalonia.AvaloniaPropertyChangedEventArgs e)
        {
            Changes++;
            base.OnIsPaneOpenChanged(e);
        }
    }

    /// <summary>Makes pages as a page service and as a service provider.</summary>
    [System.Diagnostics.DebuggerDisplay("Pages")]
    internal sealed class Pages : IPageService, IServiceProvider
    {
        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(request.PageType) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType)
        {
            if (pageType == typeof(Border))
            {
                return new Border();
            }

            if (pageType == typeof(TextBlock))
            {
                return new TextBlock();
            }

            return pageType == typeof(StackPanel) ? new StackPanel() : new Grid();
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);
    }
}
