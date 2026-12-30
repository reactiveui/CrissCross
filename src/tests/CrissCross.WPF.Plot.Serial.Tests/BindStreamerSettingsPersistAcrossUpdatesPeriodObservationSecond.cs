// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>BindStreamerSettingsPersistAcrossUpdates</c> and the tests like it compare: period, length, newest point and streamer view mode.</summary>
/// <param name="Period">The period.</param>
/// <param name="Length">The length.</param>
/// <param name="NewestPoint">The newest point.</param>
/// <param name="StreamerViewMode">The streamer view mode.</param>
[System.Diagnostics.DebuggerDisplay("BindStreamerSettingsPersistAcrossUpdatesPeriodObservationSecond: {ToString(),nq}")]
internal readonly record struct BindStreamerSettingsPersistAcrossUpdatesPeriodObservationSecond(
    double Period,
    int Length,
    double NewestPoint,
    StreamerViewMode StreamerViewMode);
