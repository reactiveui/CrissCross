// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui;
#else
namespace CrissCross.Maui;
#endif

/// <summary>Hosts MAUI shell navigation for routed view models.</summary>
public partial class NavigationShell
{
    /// <summary>Determines whether a shell navigation source represents backward navigation.</summary>
    /// <param name="source">The navigation source.</param>
    /// <returns><c>true</c> when the source navigates backward; otherwise, <c>false</c>.</returns>
    internal static bool IsBackNavigation(ShellNavigationSource source) =>
        source is ShellNavigationSource.Pop or ShellNavigationSource.PopToRoot;

    /// <summary>Determines whether a shell navigation source represents forward navigation.</summary>
    /// <param name="source">The navigation source.</param>
    /// <returns><c>true</c> when the source navigates forward; otherwise, <c>false</c>.</returns>
    internal static bool IsForwardNavigation(ShellNavigationSource source) =>
        source is ShellNavigationSource.Push
            or ShellNavigationSource.Insert
            or ShellNavigationSource.ShellItemChanged
            or ShellNavigationSource.ShellSectionChanged;

    /// <summary>Determines whether the shell must cancel a navigation the user started.</summary>
    /// <param name="source">The navigation source.</param>
    /// <param name="canNavigateBack">Whether the history holds an earlier entry.</param>
    /// <param name="hostNavigating">Whether the shell itself is moving the platform stack.</param>
    /// <returns><c>true</c> for a back navigation the shell did not start while there is nothing to go back to.</returns>
    internal static bool ShouldCancelNavigation(ShellNavigationSource source, bool? canNavigateBack, bool hostNavigating) =>
        !hostNavigating && canNavigateBack == false && IsBackNavigation(source);

    /// <summary>Writes shell navigation locations to the debug output.</summary>
    /// <param name="eventArgs">The event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void TraceShellNavigation(ShellNavigatedEventArgs eventArgs) =>
        Debug.WriteLine($"Current {eventArgs.Current.Location.OriginalString}, previous {eventArgs.Previous?.Location.OriginalString}");
}
