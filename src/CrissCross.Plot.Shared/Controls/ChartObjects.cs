// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;
using Colors = CrissCross.Plot.Colors;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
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

/// <summary>
/// Holds the appearance and state of a chart item, such as its name and color, with the crosshair, marker and label
/// that highlight the point under the pointer.
/// </summary>
/// <remarks>Thread safety is not guaranteed; access from multiple threads should be synchronized.</remarks>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("ChartObjects: {Crosshair}")]
public partial class ChartObjects : ReactiveObject, IRxObject, IAppearance
{
    /// <summary>The default chart item name.</summary>
    private const string DefaultItemName = "---";

    /// <summary>The default chart item color.</summary>
    private const string DefaultColor = "Green";

    /// <summary>The visible state value.</summary>
    private const string VisibleState = "Visible";

    /// <summary>The invisible state value.</summary>
    private const string InvisibleState = "Invisible";

    /// <summary>The default chart line width.</summary>
    private const double DefaultLineWidth = 3;

    /// <summary>The cursor marker size.</summary>
    private const float CursorMarkerSize = 17;

    /// <summary>The cursor marker stroke width.</summary>
    private const float CursorMarkerLineWidth = 2;

    /// <summary>The cursor marker text offset.</summary>
    private const float CursorMarkerTextOffset = 7;

    /// <summary>Whether the crosshair, marker and marker text are wanted. They stay hidden while the item is invisible. The default is <see langword="false"/>.</summary>
    [Reactive]
    private bool _isCrossHairVisible;

    /// <summary>The icon for the chart item. The default is <see langword="null"/>.</summary>
    [Reactive]
    private string? _icon;

    /// <summary>Whether automatic scaling is wanted for the item. The default is <see langword="false"/>.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>The item color, as a system color name or a hexadecimal color code. An unknown value is drawn as gray. The default is <c>Green</c>.</summary>
    [Reactive]
    private string? _color;

    /// <summary>The text color, as a hexadecimal color code. The default is <c>#FFD3D3D3</c>, a light gray.</summary>
    [Reactive]
    private string? _colorText;

    /// <summary>The number held as the item's displayed value. The default is 0.</summary>
    [Reactive]
    private int _displayedValue;

    /// <summary>Whether the item is selected for display. The default is <see langword="true"/>.</summary>
    [Reactive]
    private bool _isChecked;

    /// <summary>Whether live updates of the item are paused. The default is <see langword="false"/>.</summary>
    [Reactive]
    private bool _isPaused;

    /// <summary>The visibility flag of the item. The default is <see langword="true"/>.</summary>
    [Reactive]
    private bool _isVisible;

    /// <summary>The visibility state, <c>Visible</c> or <c>Invisible</c>. The default is <c>Visible</c>.</summary>
    [Reactive]
    private string? _visibility;

    /// <summary>The display name of the item. The default is <c>---</c>.</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>The width of the plot line. The default is 3.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>The opacity setting for the item's check box, held as text. The default is <c>1</c>.</summary>
    [Reactive]
    private string? _opacityCheckBox;

    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    public ChartObjects()
        : this(DefaultItemName)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    /// <param name="itemName">The name of the chart item to be displayed.</param>
    public ChartObjects(string itemName)
        : this(itemName, DefaultColor)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChartObjects"/> class.</summary>
    /// <param name="itemName">The name of the chart item to be displayed.</param>
    /// <param name="color">The color used to represent the chart item.</param>
    public ChartObjects(string itemName, string color)
    {
        Color = color;
        ItemName = itemName;
        ColorText = "#FFD3D3D3";
        OpacityCheckBox = "1";
        LineWidth = DefaultLineWidth;
        IsVisible = true;
        IsChecked = true;
        DisplayedValue = 0;
        Visibility = VisibleState;
        AutoScale = false;
        IsPaused = false;
        IsCrossHairVisible = false;
        Crosshair = new();
        Marker = new();
        MarkerText = new();
    }

    /// <summary>Gets or sets the crosshair that marks the point under the pointer.</summary>
    public Crosshair Crosshair { get; set; }

    /// <summary>Gets or sets the marker that highlights the point under the pointer.</summary>
    public Marker Marker { get; set; }

    /// <summary>Gets or sets the text label shown next to the marker.</summary>
    public Text MarkerText { get; set; }

    /// <summary>Gets or sets the command to run when the checked state changes, or null if none is set.</summary>
    /// <remarks>You can bind this command to a user interface element, such as a check box.
    /// This class does not run it, but disposes it when the object is disposed.</remarks>
    public ReactiveCommand<Unit, Unit>? IsCheckedCmd { get; set; }

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _state.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _state, value);
    }

    /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _state);

    /// <summary>Gets the subscriptions that are disposed with this instance.</summary>
    protected CompositeDisposable Disposables => _state.Disposables;

    /// <summary>Does nothing. The appearance subscription methods handle crosshair visibility.</summary>
    public void CrosshairSubscription() { }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Releases unmanaged and - optionally - managed resources, including <see cref="IsCheckedCmd"/>.</summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources; otherwise, <see langword="false"/>. The checked command is disposed in both cases.</param>
    protected virtual void Dispose(bool disposing)
    {
        IsCheckedCmd?.Dispose();
        RxObjectOperations.Dispose(in _state, disposing);
    }

    /// <summary>Adds a hidden crosshair, marker and text label to the plot, used to highlight the point under the pointer.</summary>
    /// <param name="plot">The plot control that receives the elements. If it is null, nothing happens.</param>
    /// <param name="colorName">A system color name or a hexadecimal color code.</param>
    private void AddCursorValues(PlotHost plot, string colorName)
    {
        if (plot is null)
        {
            return;
        }

        // Create a crosshair to highlight the point under the cursor
        Crosshair = plot.Plot.Add.Crosshair(0, 0);
        Crosshair.IsVisible = false;
        Crosshair!.LineColor = ColorNames.Resolve(colorName);

        // Create a marker to highlight the point under the cursor
        Marker = plot.Plot.Add.Marker(0, 0);
        Marker.Shape = MarkerShape.OpenCircle;
        Marker.Size = CursorMarkerSize;
        Marker.LineWidth = CursorMarkerLineWidth;
        Marker.IsVisible = false;
        Marker!.Color = ColorNames.Resolve(colorName);

        // Create a text label to place near the highlighted value
        MarkerText = plot.Plot.Add.Text(" ", 0, 0);
        MarkerText.LabelAlignment = Alignment.LowerLeft;
        MarkerText.LabelBold = true;
        MarkerText.OffsetX = CursorMarkerTextOffset;
        MarkerText.OffsetY = -CursorMarkerTextOffset;
        MarkerText.IsVisible = false;
        MarkerText!.LabelFontColor = ColorNames.Resolve(colorName);
        MarkerText.LabelStyle.BackgroundColor = Colors.White;
    }

    /// <summary>Follows these settings until this object is disposed.</summary>
    /// <param name="plot">The plot control to refresh.</param>
    /// <param name="applyBeforeCheckState">Applies the settings to a series before the checked state follows the visibility.</param>
    /// <param name="applyAfterCheckState">Applies the settings to a series after the checked state follows the visibility.</param>
    private void Follow(PlotHost plot, Action<LineAppearance> applyBeforeCheckState, Action<LineAppearance> applyAfterCheckState)
    {
        _ = this.WhenAnyValue(static x => x.LineWidth, static x => x.Color, static x => x.Visibility, static (width, color, visibility) => new LineAppearance(width, color, visibility))
            .SubscribeSynchronized(plot.Plot, x =>
            {
                var color = ColorNames.Resolve(x.Color);
                applyBeforeCheckState(x);
                IsChecked = x.Visibility != InvisibleState;
                applyAfterCheckState(x);
                Crosshair!.LineColor = color;
                Marker!.Color = color;
                MarkerText!.LabelFontColor = color;
                plot.Refresh();
            })
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsChecked)
            .Subscribe(x => Visibility = !x ? InvisibleState : VisibleState)
            .DisposeWith(Disposables);

        _ = this.WhenAnyValue(static x => x.IsCrossHairVisible, static x => x.Visibility, static (visible, visibility) => new CrosshairState(visible, visibility))
            .SubscribeSynchronized(plot.Plot, x =>
            {
                var visibility = x.IsRequested && x.Visibility != InvisibleState;
                Marker.IsVisible = visibility;
                Crosshair.IsVisible = visibility;
                MarkerText.IsVisible = visibility;
            })
            .DisposeWith(Disposables);
    }
}
