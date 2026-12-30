// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Concurrent;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>
/// The pages a navigation view can create without a service provider. Register each page once at start up.
/// A page that is not registered here has to be registered with the application's services.
/// </summary>
public static class PageRegistrations
{
    /// <summary>How each registered page is made.</summary>
    private static readonly ConcurrentDictionary<Type, Func<object?, object>> Factories = new();

    /// <summary>Registers how a page is made, replacing any earlier registration.</summary>
    /// <typeparam name="TPage">The page.</typeparam>
    /// <param name="create">Makes the page. It receives the data context of the navigation, or null.</param>
    public static void Register<TPage>(Func<object?, TPage> create)
        where TPage : class
    {
        ArgumentExceptionHelper.ThrowIfNull(create);
        Factories[typeof(TPage)] = create;
    }

    /// <summary>Removes a registration.</summary>
    /// <param name="pageType">The type that was registered.</param>
    /// <returns><see langword="true"/> if there was a registration.</returns>
    public static bool Unregister(Type pageType)
    {
        ArgumentExceptionHelper.ThrowIfNull(pageType);
        return Factories.TryRemove(pageType, out _);
    }

    /// <summary>Makes a page from its registration, or else asks the services for it.</summary>
    /// <param name="pageType">The type to make.</param>
    /// <param name="dataContext">What the navigation carries, or null.</param>
    /// <param name="services">The application's services, or null when there are none.</param>
    /// <returns>The page.</returns>
    /// <exception cref="InvalidOperationException">The page is registered in neither place.</exception>
    internal static object Create(Type pageType, object? dataContext, IServiceProvider? services) =>
        Factories.TryGetValue(pageType, out var create)
            ? create(dataContext)
            : services?.GetService(pageType)
                ?? throw new InvalidOperationException(
                    $"The {pageType} page is not registered. Call {nameof(PageRegistrations)}.{nameof(Register)} for it, or add it to the application's services.");
}
