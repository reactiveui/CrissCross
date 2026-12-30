// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>A subscription that is only known after the object holding it exists.</summary>
/// <param name="Subscription">The subscription, or <see langword="null"/> before it is made.</param>
/// <remarks>It holds one reference, so a thread that reads it sees a whole value.</remarks>
internal readonly record struct SubscriptionState(IDisposable? Subscription);
