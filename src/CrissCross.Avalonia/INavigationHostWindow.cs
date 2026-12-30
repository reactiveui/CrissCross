// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>A window that hosts routed navigation.</summary>
public interface INavigationHostWindow : INavigationHostControl
{
    /// <summary>Gets or sets the name used to route requests to the window.</summary>
    string? HostName { get; set; }

    /// <summary>Shows the window.</summary>
    void Show();
}
