// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>What a host holds and has announced at one moment.</summary>
/// <param name="Content">The content.</param>
/// <param name="Entries">The number of history entries.</param>
/// <param name="CanGoBack">The back state.</param>
/// <param name="Arrivals">The number of view models announced.</param>
/// <param name="BackStates">The number of back states announced.</param>
[System.Diagnostics.DebuggerDisplay("HostCapture: {Content}")]
internal readonly record struct HostCapture(object? Content, int Entries, bool? CanGoBack, int Arrivals, int BackStates);
