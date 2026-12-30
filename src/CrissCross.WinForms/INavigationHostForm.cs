// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>A form that hosts routed navigation.</summary>
public interface INavigationHostForm : ISetNavigation, IUseNavigation
{
    /// <summary>Gets the name requests are routed by.</summary>
    new string? Name { get; }

    /// <summary>Gets or sets the name used to route requests to the form.</summary>
    string? HostName { get; set; }

    /// <summary>Gets or sets a value indicating whether the navigation frame accepts back requests.</summary>
    bool NavigateBackIsEnabled { get; set; }

    /// <summary>Gets or sets how the navigation frame docks inside the form.</summary>
    DockStyle NavigationFrameDock { get; set; }

    /// <summary>Gets a stream that reports when the history has an earlier entry.</summary>
    IObservable<bool> CanNavigateBack { get; }

    /// <summary>Gets the frame that shows the views.</summary>
    ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Shows the form.</summary>
    void Show();
}
