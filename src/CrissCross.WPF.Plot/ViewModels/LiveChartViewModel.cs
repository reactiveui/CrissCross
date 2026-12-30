// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Windows;
using System.Windows.Input;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>What a WPF chart view model needs from its plot control and layout.</summary>
[SupportedOSPlatform("windows")]
public partial class LiveChartViewModel
{
    /// <summary>The plot control that backs <see cref="WpfPlot1vm"/>.</summary>
    private WpfPlot? _wpfPlot1;

    /// <summary>The visibility of the right properties panel. The default is collapsed.</summary>
    [Reactive]
    private Visibility _rightPropertyVisibility = Visibility.Collapsed;

    /// <summary>Gets or sets the WPF plot control that draws the chart.</summary>
    /// <remarks>Setting a different control raises a property change notification.</remarks>
    public WpfPlot? WpfPlot1vm
    {
        get => _wpfPlot1;
        set => this.RaiseAndSetIfChanged(ref _wpfPlot1, value);
    }

    /// <summary>Gets or sets the visibility of the left panel. It starts visible, and setting it raises no change notification.</summary>
    public Visibility LeftPanelVisibility { get; set; } = Visibility.Visible;

    /// <summary>Gets the plot control that the shared chart members draw on.</summary>
    internal WpfPlot? PlotView => WpfPlot1vm;

    /// <summary>Creates the plot control of the chart.</summary>
    /// <param name="hostName">The name of the grid that hosts the plot, which starts the name of the plot.</param>
    /// <returns>The plot control.</returns>
    private WpfPlot CreatePlot(string? hostName)
    {
        WpfPlot plot = new() { Name = $"{hostName}WpfPlot" };
        WpfPlot1vm = plot;
        return plot;
    }

    /// <summary>Sends the pointer position to the listeners each time the mouse moves over the plot.</summary>
    private void InitializeMouseObservable()
    {
        // The property can be changed or cleared later, so the handler is removed from the control it was added to.
        var plot = WpfPlot1vm!;
        _ = EventSignal
            .From<MouseEventHandler, MouseEventArgs>(
                static handler => handler.Invoke,
                handler => plot.MouseMove += handler,
                handler => plot.MouseMove -= handler)
            .Retry(int.MaxValue)
            .Subscribe(_ => SendPointerPosition(plot.GetCurrentPlotPixelPosition()))
            .DisposeWith(Disposables);
    }

    /// <summary>Collapses the right property panel.</summary>
    private void CollapseRightPropertyPanel() => RightPropertyVisibility = Visibility.Collapsed;
}
