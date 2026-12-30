// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>The times of the last two button presses, as the ticks of the event times.</summary>
/// <param name="LatestTicks">The newest press, or zero when there is none.</param>
/// <param name="PreviousTicks">The press before it, or zero when there is none.</param>
[System.Diagnostics.DebuggerDisplay("DoubleClickState: {LatestTicks} {PreviousTicks}")]
public readonly record struct DoubleClickState(long LatestTicks, long PreviousTicks);
