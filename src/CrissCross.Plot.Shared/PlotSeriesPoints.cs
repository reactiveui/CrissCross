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

/// <summary>A batch of paired X and Y values for one series, as a stream sends them or a control takes them.</summary>
/// <param name="Name">The series name. A blank name leaves the naming to the consumer.</param>
/// <param name="X">The horizontal values. A date and time axis holds OLE Automation dates or ticks here.</param>
/// <param name="Y">The vertical values.</param>
/// <param name="Axis">The Y-axis index.</param>
[System.Diagnostics.DebuggerDisplay("PlotSeriesPoints: {ToString(),nq}")]
public readonly record struct PlotSeriesPoints(string? Name, IList<double>? X, IList<double>? Y, int Axis);
