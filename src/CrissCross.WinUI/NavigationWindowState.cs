// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>The activation and close state of a navigation window.</summary>
/// <param name="CloseRequest">The latest close request, which a later handler may still cancel.</param>
/// <param name="IsActive">Whether the window is active.</param>
/// <param name="IsClosed">Whether a close has gone ahead.</param>
/// <param name="IsDisposed">Whether the window is disposed.</param>
[System.Diagnostics.DebuggerDisplay("NavigationWindowState: active {IsActive}, closed {IsClosed}, disposed {IsDisposed}")]
public readonly record struct NavigationWindowState(WindowEventArgs? CloseRequest, bool IsActive, bool IsClosed, bool IsDisposed);
