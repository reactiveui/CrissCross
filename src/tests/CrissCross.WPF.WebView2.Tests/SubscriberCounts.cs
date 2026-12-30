// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>How many handlers stay subscribed and how many leave.</summary>
/// <param name="Kept">The handlers that stay.</param>
/// <param name="Removed">The handlers that leave.</param>
[System.Diagnostics.DebuggerDisplay("SubscriberCounts: {Kept}")]
internal readonly record struct SubscriberCounts(int Kept, int Removed);
