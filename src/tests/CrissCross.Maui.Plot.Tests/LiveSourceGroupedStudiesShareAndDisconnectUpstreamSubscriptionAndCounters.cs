// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>LiveSourceGroupedStudiesShareAndDisconnectUpstream</c> and the tests like it compare: subscription and counters.</summary>
/// <param name="Subscription">The subscription.</param>
/// <param name="Counters">The counters.</param>
[System.Diagnostics.DebuggerDisplay("LiveSourceGroupedStudiesShareAndDisconnectUpstreamSubscriptionAndCounters: {ToString(),nq}")]
internal readonly record struct LiveSourceGroupedStudiesShareAndDisconnectUpstreamSubscriptionAndCounters(
    IDisposable Subscription,
    ReactivePlotStudiesTests.SubscriptionCounters Counters);
