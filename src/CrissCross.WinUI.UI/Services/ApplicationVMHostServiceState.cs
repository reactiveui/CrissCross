// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of the view model host service that change.</summary>
internal readonly record struct ApplicationVMHostServiceState
{
    /// <summary>Gets the window that the service opened, or null before it opens one.</summary>
    internal INavigationHostWindow? NavigationWindow { get; init; }
}
