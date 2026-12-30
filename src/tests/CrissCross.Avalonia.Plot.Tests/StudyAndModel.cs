// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>StudiesFollowTheRetainedPoints</c> and the tests like it compare: study and model.</summary>
/// <param name="Study">The study.</param>
/// <param name="Model">The model.</param>
[System.Diagnostics.DebuggerDisplay("StudyAndModel: {ToString(),nq}")]
internal readonly record struct StudyAndModel(IReactivePlotSource Study, Func<PlotSeriesData, PlotSeriesData> Model);
