// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Decides whether an application host must open its navigation window.</summary>
internal static class ApplicationWindowActivation
{
    /// <summary>Gets the registered navigation window when the application has no window of the host's type.</summary>
    /// <typeparam name="TWindow">The type of window that the host opens.</typeparam>
    /// <typeparam name="TNavigation">The contract that the navigation window is registered under.</typeparam>
    /// <param name="windows">The windows of the application.</param>
    /// <param name="serviceProvider">The application services.</param>
    /// <returns>The navigation window to open, or null when a window of the type exists.</returns>
    /// <exception cref="InvalidOperationException">No navigation window is registered.</exception>
    internal static TNavigation? ResolveMissingWindow<TWindow, TNavigation>(IEnumerable windows, IServiceProvider serviceProvider)
        where TNavigation : class
    {
        foreach (var window in windows)
        {
            if (window is TWindow)
            {
                return null;
            }
        }

        return serviceProvider.GetService(typeof(TNavigation)) as TNavigation
            ?? throw new InvalidOperationException("Navigation Window not registered.");
    }
}
