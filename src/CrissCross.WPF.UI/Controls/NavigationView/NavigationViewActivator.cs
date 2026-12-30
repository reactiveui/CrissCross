// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Designer;
#else
using CrissCross.WPF.UI.Designer;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Internal activator for creating content instances of the navigation view items.</summary>
internal static class NavigationViewActivator
{
    /// <summary>Creates a page from its registration or the configured services.</summary>
    /// <param name="pageType">The type of page to instantiate.</param>
    /// <param name="dataContext">The optional context that can supply a constructor argument or be assigned to the page.</param>
    /// <returns>The created page, a placeholder in the designer, or null if no element is returned.</returns>
    /// <exception cref="InvalidCastException">The page type does not derive from <see cref="FrameworkElement"/>.</exception>
    /// <exception cref="InvalidOperationException">The page is neither registered nor a service.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext = null) =>
        CreateInstance(pageType, dataContext, DesignerHelper.IsInDesignMode);

    /// <summary>Creates a page, or in a designer a placeholder that says pages are not rendered.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="dataContext">The data context, or null.</param>
    /// <param name="designing">Whether a designer is showing the view.</param>
    /// <returns>The page, the placeholder, or null if no element is returned.</returns>
    /// <exception cref="InvalidCastException">The page type does not derive from <see cref="FrameworkElement"/>.</exception>
    /// <exception cref="InvalidOperationException">The page is neither registered nor a service.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext, bool designing) =>
        CreateInstance(pageType, dataContext, designing, ControlsServices.ControlsServiceProvider);

    /// <summary>Creates a page from the given services, or in a designer a placeholder.</summary>
    /// <param name="pageType">The page type.</param>
    /// <param name="dataContext">The data context, or null.</param>
    /// <param name="designing">Whether a designer is showing the view.</param>
    /// <param name="services">The configured services, or null when none are.</param>
    /// <returns>The page, the placeholder, or null if no element is returned.</returns>
    /// <exception cref="InvalidCastException">The page type does not derive from <see cref="FrameworkElement"/>.</exception>
    /// <exception cref="InvalidOperationException">The page is neither registered nor a service.</exception>
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext, bool designing, IServiceProvider? services)
    {
        if (!typeof(FrameworkElement).IsAssignableFrom(pageType))
        {
            throw new InvalidCastException(
                $"PageType of {typeof(INavigationViewItem)} must be derived from "
                    + $"{typeof(FrameworkElement)}. {pageType} is not.");
        }

        if (designing)
        {
            return new Page { Content = new TextBlock { Text = "Pages are not rendered while using the Designer. Edit the page template directly.", }, };
        }

        var instance = PageRegistrations.Create(pageType, dataContext, services) as FrameworkElement;
        if (instance is not null && dataContext is not null)
        {
            instance.DataContext = dataContext;
        }

        return instance;
    }
}
