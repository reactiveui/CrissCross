// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>BindRetentionEditTrimsCurrentAndFutureData</c> and the tests like it compare: immediate, left, right, count and removed.</summary>
/// <param name="Immediate">The immediate.</param>
/// <param name="Left">The left.</param>
/// <param name="Right">The right.</param>
/// <param name="Count">The count.</param>
/// <param name="Removed">The removed.</param>
[System.Diagnostics.DebuggerDisplay("BindRetentionEditTrimsCurrentAndFutureDataImmediateObservationSecond: {ToString(),nq}")]
internal readonly record struct BindRetentionEditTrimsCurrentAndFutureDataImmediateObservationSecond(
    double Immediate,
    double Left,
    double Right,
    int Count,
    bool Removed);
