// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>The lifetime of a routed view host.</summary>
/// <param name="IsDisposed">Whether the host has released its resources.</param>
internal readonly record struct RoutedHostState(bool IsDisposed);
