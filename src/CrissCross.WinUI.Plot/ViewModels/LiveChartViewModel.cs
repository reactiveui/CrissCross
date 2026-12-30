// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>What a WinUI chart view model needs from its plot control and layout.</summary>
public partial class LiveChartViewModel
{
    /// <summary>The plot control that backs <see cref="WinUiPlot1vm"/>.</summary>
    private WinUiPlot? _winUiPlot1;

    /// <summary>The visibility of the right properties panel. The default is collapsed.</summary>
    [Reactive]
    private Visibility _rightPropertyVisibility = Visibility.Collapsed;

    /// <summary>Gets or sets the WinUI plot control that draws the chart.</summary>
    /// <remarks>Setting a different control raises a property change notification.</remarks>
    public WinUiPlot? WinUiPlot1vm
    {
        get => _winUiPlot1;
        set => this.RaiseAndSetIfChanged(ref _winUiPlot1, value);
    }

    /// <summary>Gets or sets the visibility of the left panel. It starts visible, and setting it raises no change notification.</summary>
    public Visibility LeftPanelVisibility { get; set; } = Visibility.Visible;

    /// <summary>Gets the plot control that the shared chart members draw on.</summary>
    internal WinUiPlot? PlotView => WinUiPlot1vm;

    /// <summary>Creates the plot control of the chart.</summary>
    /// <param name="hostName">The name of the grid that hosts the plot, which starts the name of the plot.</param>
    /// <returns>The plot control.</returns>
    private WinUiPlot CreatePlot(string? hostName)
    {
        WinUiPlot plot = new() { Name = $"{hostName}WinUiPlot" };
        WinUiPlot1vm = plot;
        return plot;
    }

    /// <summary>Sends the pointer position to the listeners each time the pointer moves over the plot.</summary>
    private void InitializeMouseObservable()
    {
        // The property can be changed or cleared later, so the handler is removed from the control it was added to.
        var plot = WinUiPlot1vm!;
        plot.PointerPositionObserver = SendPointerPosition;
        _ = Disposable.Create(plot, static observed => observed.PointerPositionObserver = null).DisposeWith(Disposables);
    }

    /// <summary>Collapses the right property panel.</summary>
    private void CollapseRightPropertyPanel() => RightPropertyVisibility = Visibility.Collapsed;
}
