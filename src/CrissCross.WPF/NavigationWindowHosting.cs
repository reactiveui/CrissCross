// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>What a navigation window does with the navigation frame its template supplies.</summary>
public static class NavigationWindowHosting
{
    /// <summary>The template name of the frame.</summary>
    private const string FrameName = "NavigationFrame";

    /// <summary>The kind of owner named in a made-up host name.</summary>
    private const string OwnerKind = "NavigationWindow";

    /// <summary>
    /// Gets the theme style key for a window that hosts a frame but does not derive from <see cref="NavigationWindow"/>.
    /// Assign it to <c>DefaultStyleKey</c> to get the same template.
    /// </summary>
    public static ComponentResourceKey HostStyleKey { get; } = new(typeof(NavigationWindow), "NavigationWindowStyle");

    /// <summary>Gets the frame named <c>NavigationFrame</c> in a control's applied template.</summary>
    /// <param name="owner">The templated control.</param>
    /// <returns>The frame, or <see langword="null"/> if the template has none.</returns>
    public static ViewModelRoutedViewHost? FindFrame(Control owner)
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        return owner.Template?.FindName(FrameName, owner) as ViewModelRoutedViewHost;
    }

    /// <summary>Settles the window's host name and registers the frame as its main navigation host.</summary>
    /// <typeparam name="TWindow">The window type.</typeparam>
    /// <param name="window">The window. Its <see cref="ISetNavigation.Name"/> gives the host name kept in the state, when it has one.</param>
    /// <param name="frame">The frame.</param>
    /// <param name="state">The window's name state.</param>
    public static void Register<TWindow>(TWindow window, ViewModelRoutedViewHost frame, ref NavigationHostNameState state)
        where TWindow : Window, ISetNavigation
    {
        ArgumentExceptionHelper.ThrowIfNull(window);
        ArgumentExceptionHelper.ThrowIfNull(frame);
        frame.HostName = NavigationHostNaming.Settle(ref state, window.Name, OwnerKind, RuntimeHelpers.GetHashCode(window));

        // Registration names an unnamed host after its route name.
        window.SetMainNavigationHost(frame);
    }
}
