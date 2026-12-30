// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>The overlay of a web view, and the window it waits for.</summary>
/// <param name="WindowHost">The host of the child window over the browser, or null before it is made.</param>
/// <param name="ParentWindow">The containing window, or null when there is none.</param>
internal readonly record struct BrowserOverlayState(WindowHost<Window>? WindowHost, Window? ParentWindow);
