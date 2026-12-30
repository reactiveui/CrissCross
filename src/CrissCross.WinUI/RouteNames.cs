// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Chooses the route name a navigation control registers under.</summary>
internal static class RouteNames
{
    /// <summary>Chooses the first name that is not blank.</summary>
    /// <param name="hostName">The explicit host name.</param>
    /// <param name="controlName">The XAML name of the control.</param>
    /// <param name="fallback">The generated name of the control.</param>
    /// <returns>The route name.</returns>
    internal static string Select(string? hostName, string? controlName, string fallback)
    {
        if (!string.IsNullOrWhiteSpace(hostName))
        {
            return hostName!;
        }

        return string.IsNullOrWhiteSpace(controlName) ? fallback : controlName!;
    }
}
