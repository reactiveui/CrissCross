// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>The registration state of a navigation shell.</summary>
/// <param name="IsRegistered">Whether the host is registered.</param>
/// <param name="IsDisposed">Whether the shell has released its resources.</param>
internal readonly record struct NavigationShellState(bool IsRegistered, bool IsDisposed);
