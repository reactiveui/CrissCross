// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>The overlay of a navigation web view.</summary>
/// <param name="WindowHost">The host of the navigation window layered over the browser, or null before it is made.</param>
internal readonly record struct NavigationOverlayState(WindowHost<NavigationWindow>? WindowHost);
