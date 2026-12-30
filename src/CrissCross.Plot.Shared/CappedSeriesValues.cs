// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>A batch of Y values for one series that keeps a limited number of points.</summary>
/// <param name="Name">The series name.</param>
/// <param name="Values">The Y values.</param>
/// <param name="Axis">The Y-axis index.</param>
/// <param name="MaximumPoints">The most points to keep.</param>
[System.Diagnostics.DebuggerDisplay("CappedSeriesValues: {ToString(),nq}")]
public readonly record struct CappedSeriesValues(string? Name, IList<double>? Values, int Axis, int MaximumPoints);
