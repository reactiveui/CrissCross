// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>SeriesSettingsMakeTheStyleTheyHold</c> and the tests like it compare: key, series name, series label and plot type.</summary>
/// <param name="Key">The key.</param>
/// <param name="SeriesName">The series name.</param>
/// <param name="SeriesLabel">The series label.</param>
/// <param name="PlotType">The plot type.</param>
[System.Diagnostics.DebuggerDisplay("SeriesSettingsMakeTheStyleTheyHoldKeyObservationSecond: {ToString(),nq}")]
internal readonly record struct SeriesSettingsMakeTheStyleTheyHoldKeyObservationSecond(
    PlotSeriesKey Key,
    string SeriesName,
    string SeriesLabel,
    PlotType PlotType);
