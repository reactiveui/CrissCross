// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>SeriesSettingsMakeTheStyleTheyHold</c> and the tests like it compare: streamer view mode, is paused and is cross hair visible.</summary>
/// <param name="StreamerViewMode">The streamer view mode.</param>
/// <param name="IsPaused">The is paused.</param>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
[System.Diagnostics.DebuggerDisplay("SeriesSettingsMakeTheStyleTheyHoldObservation: {ToString(),nq}")]
internal readonly record struct SeriesSettingsMakeTheStyleTheyHoldObservation(StreamerViewMode StreamerViewMode, bool IsPaused, bool IsCrossHairVisible);
