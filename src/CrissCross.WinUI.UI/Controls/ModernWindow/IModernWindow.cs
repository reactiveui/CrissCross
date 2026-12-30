// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>A window that hosts navigation with a navigation bar, a menu and an app bar.</summary>
public interface IModernWindow : INavigationHostWindow, IListenForMessages, ICanShowMessages, IHaveAppBar, IDisposable
{
    /// <summary>Gets the name of the window.</summary>
    new string? Name { get; }

    /// <summary>Gets the running work by name, with the status text of each item.</summary>
    OrderedDictionary<string, string> BusyCalls { get; }

    /// <summary>Gets a value indicating whether the window is closed and its resources are released.</summary>
    bool IsDisposed { get; }

    /// <summary>Gets or sets the command that navigates back.</summary>
    ICommand? BrowseBack { get; set; }

    /// <summary>Lets the window respond to a theme change.</summary>
    /// <param name="theme">The name of the new theme.</param>
    void ThemeChanged(string theme);
}
