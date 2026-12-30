// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>The part of the adapter that knows the plot control of this package.</summary>
internal sealed partial class AvaloniaReactivePlotAdapter
{
    /// <summary>Gets the plot control that the chart has now, or <see langword="null"/> when it has none.</summary>
    private AvaPlot? CurrentSurface => _chart.AvaPlot1vm;
}
