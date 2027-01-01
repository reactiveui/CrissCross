// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataViews;
#if PLOT_MAUI && REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.Maui.Plot.MauiPlot;
#elif PLOT_MAUI
using PlatformControl = CrissCross.Maui.Plot.MauiPlot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.Avalonia.Plot.AvaPlot;
#elif PLOT_AVALONIA
using PlatformControl = CrissCross.Avalonia.Plot.AvaPlot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.WinUI.Plot.WinUiPlot;
#elif PLOT_WINUI
using PlatformControl = CrissCross.WinUI.Plot.WinUiPlot;
#elif REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.WPF.Plot.WpfPlot;
#else
using PlatformControl = CrissCross.WPF.Plot.WpfPlot;
#endif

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

/// <summary>Holds what changes while a reactive plot adapter draws its series.</summary>
internal readonly record struct ReactivePlotAdapterState
{
    /// <summary>Gets the plot control that the series is drawn on.</summary>
    public PlatformControl? Surface { get; init; }

    /// <summary>Gets the series UI element, or <see langword="null"/> when the series does not use one.</summary>
    public IPlottableUI? Ui { get; init; }

    /// <summary>Gets the drawn item of a chart type that is redrawn in full on each update, such as a line or bar series.</summary>
    public IPlottable? SnapshotPlottable { get; init; }

    /// <summary>Gets the arrays that a scatter or signal XY series is drawn from, or <see langword="null"/> before its first points.</summary>
    public ReactivePlotArrays? Arrays { get; init; }

    /// <summary>Gets the view that the adapter gave the streamer, or <see langword="null"/> before it gave one.</summary>
    public IDataStreamerView? StreamerView { get; init; }

    /// <summary>Gets the view mode that <see cref="StreamerView"/> was made for.</summary>
    public StreamerViewMode StreamerViewMode { get; init; }

    /// <summary>Gets a value indicating whether the points of a line were last placed as tick values.</summary>
    public bool ShownAsTicks { get; init; }

    /// <summary>Gets the X-axis kind that the signal UI element was created for.</summary>
    public PlotXAxisKind? SignalXAxisKind { get; init; }

    /// <summary>Gets the X-axis kind of the latest update, used to redraw kept data.</summary>
    public PlotXAxisKind LastXAxisKind { get; init; }

    /// <summary>Gets a value indicating whether the series settings have taken their starting values from an update.</summary>
    public bool SettingsInitialized { get; init; }

    /// <summary>Gets a value indicating whether the latest update carries a full set of kept points that replaces the earlier ones.</summary>
    public bool IncomingSnapshot { get; init; }

    /// <summary>Gets a value indicating whether the series has made its first Y axis visible.</summary>
    public bool AxisAssigned { get; init; }

    /// <summary>Gets a value indicating whether settings are being copied to the UI element, so that its change events are ignored.</summary>
    public bool ApplyingSettings { get; init; }

    /// <summary>Gets a value indicating whether a point limit keeps the oldest points rather than the newest.</summary>
    public bool KeepsOldestPoints { get; init; }
}
