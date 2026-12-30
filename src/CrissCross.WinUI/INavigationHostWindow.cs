// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>A window that hosts routed navigation.</summary>
public interface INavigationHostWindow : ISetNavigation, IUseNavigation
{
    /// <summary>Gets the name requests are routed by.</summary>
    new string? Name { get; }

    /// <summary>Gets or sets the name used to route requests to the window.</summary>
    string HostName { get; set; }

    /// <summary>Gets or sets whether the window permits backwards navigation.</summary>
    bool? NavigateBackIsEnabled { get; set; }

    /// <summary>Gets a stream that reports whether back navigation is possible.</summary>
    IObservable<bool?> CanNavigateBack { get; }

    /// <summary>Gets the frame that shows the views.</summary>
    ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Shows and activates the window.</summary>
    void Activate();
}
