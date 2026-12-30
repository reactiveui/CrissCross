// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Creates the pages of a navigation view from their registrations or from the application's services.</summary>
internal static class NavigationViewActivator
{
    /// <summary>Creates a page with the services of the application.</summary>
    /// <param name="pageType">The page.</param>
    /// <param name="dataContext">What the navigation carries, or null.</param>
    /// <returns>The new element, or null if what was registered is not an element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext = null) =>
        CreateInstance(pageType, dataContext, ControlsServices.ControlsServiceProvider);

    /// <summary>Creates a page and gives it the data context.</summary>
    /// <param name="pageType">The page.</param>
    /// <param name="dataContext">What the navigation carries, or null.</param>
    /// <param name="services">The services of the application, or null when there are none.</param>
    /// <returns>The page, or null if what was registered is not an element.</returns>
    /// <exception cref="InvalidOperationException">The page is registered in neither place.</exception>
    internal static FrameworkElement? CreateInstance(Type pageType, object? dataContext, IServiceProvider? services)
    {
        var instance = PageRegistrations.Create(pageType, dataContext, services) as FrameworkElement;
        if (instance is not null && dataContext is not null)
        {
            instance.DataContext = dataContext;
        }

        return instance;
    }
}
