// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <content>The WinUI plot control that the adapter draws on.</content>
internal sealed partial class WinUiReactivePlotAdapter
{
    /// <summary>Gets the plot control of the chart, or <see langword="null"/> when the chart has none.</summary>
    private WinUiPlot? CurrentSurface => _chart.WinUiPlot1vm;
}
