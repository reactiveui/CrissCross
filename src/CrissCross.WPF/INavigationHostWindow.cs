// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>A window that hosts routed navigation.</summary>
public interface INavigationHostWindow : ISetNavigation, IUseNavigation
{
    /// <summary>Gets the name requests are routed by.</summary>
    new string? Name { get; }

    /// <summary>Gets or sets the name used to route requests to the window.</summary>
    string? HostName { get; set; }

    /// <summary>Gets or sets a value indicating whether the window permits backward navigation.</summary>
    bool? NavigateBackIsEnabled { get; set; }

    /// <summary>Gets a stream that reports whether the history has a previous view.</summary>
    IObservable<bool?> CanNavigateBack { get; }

    /// <summary>Gets the frame that shows the views, or <see langword="null"/> before a template supplies it.</summary>
    ViewModelRoutedViewHost? NavigationFrame { get; }

    /// <summary>Shows the window.</summary>
    void Show();
}
