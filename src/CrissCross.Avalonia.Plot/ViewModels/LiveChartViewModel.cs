// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>What an Avalonia chart view model needs from its plot control and layout.</summary>
public partial class LiveChartViewModel
{
    /// <summary>The plot control that backs <see cref="AvaPlot1vm"/>.</summary>
    private AvaPlot? _avaPlot1;

    /// <summary>Whether the right property panel is shown.</summary>
    [Reactive]
    private bool _rightPropertyVisibility;

    /// <summary>Gets the zero-copy observable collection view used by Avalonia legend controls.</summary>
    public System.Collections.IList PlotLineItems { get; private set; } = null!;

    /// <summary>Gets or sets the Avalonia plot control that draws the chart. A change raises a property change notification.</summary>
    public AvaPlot? AvaPlot1vm
    {
        get => _avaPlot1;
        set => this.RaiseAndSetIfChanged(ref _avaPlot1, value);
    }

    /// <summary>Gets or sets a value indicating whether the left panel is shown. It starts shown, and setting it raises no change notification.</summary>
    public bool LeftPanelVisibility { get; set; } = true;

    /// <summary>Gets the plot control that the shared chart members draw on.</summary>
    internal AvaPlot? PlotView => AvaPlot1vm;

    /// <summary>Creates the plot control of the chart.</summary>
    /// <param name="hostName">The name of the grid that hosts the plot, which starts the name of the plot.</param>
    /// <returns>The plot control.</returns>
    private AvaPlot CreatePlot(string? hostName)
    {
        AvaPlot plot = new() { Name = $"{hostName}AvaPlot" };
        AvaPlot1vm = plot;
        PlotLineItems = new AvaloniaItemsSource<IPlottableUI>(PlotLinesCollectionUI);
        return plot;
    }

    /// <summary>Sends the pointer position to the listeners each time the pointer moves over the plot.</summary>
    private void InitializeMouseObservable()
    {
        // The handler is removed from the control it was added to, even if the property changes later.
        var control = AvaPlot1vm!;
        _ = EventSignal
            .From<EventHandler<PointerEventArgs>, PointerEventArgs>(
                static handler => handler.Invoke,
                handler => control.PointerMoved += handler,
                handler => control.PointerMoved -= handler)
            .Retry(int.MaxValue)
            .Subscribe(e =>
            {
                var position = e.GetPosition(control);
                SendPointerPosition(new(position.X, position.Y));
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Hides the right property panel.</summary>
    private void CollapseRightPropertyPanel() => RightPropertyVisibility = false;
}
