// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SkiaSharp;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>A base class for your own WPF plot controls.</summary>
[System.Diagnostics.DebuggerDisplay("WpfPlotBase: {GRContext}")]
[ExcludeFromCodeCoverage]
public abstract class WpfPlotBase : System.Windows.Controls.Control, IWpfPlot
{
    /// <summary>The lazily initialized input processor.</summary>
    private Interactivity.UserInputProcessor? _inputProcessor;

    /// <summary>Initializes static metadata for the control.</summary>
    static WpfPlotBase() => DefaultStyleKeyProperty.OverrideMetadata(typeof(WpfPlotBase), new FrameworkPropertyMetadata(typeof(WpfPlotBase)));

    /// <summary>Initializes a new instance of the <see cref="WpfPlotBase"/> class.</summary>
    protected WpfPlotBase()
    {
        Plot = new() { PlotControl = this };
        Multiplot = new Multiplot(Plot);
        DisplayScale = DetectDisplayScale();
        Focusable = true;
        Redraw = WpfPlotOperations.CreateRedraw(Dispatcher, Refresh);
    }

    /// <inheritdoc/>
    public abstract GRContext? GRContext { get; }

    /// <inheritdoc/>
    public PlotModel Plot { get; internal set; }

    /// <inheritdoc/>
    public IMultiplot Multiplot { get; set; }

    /// <inheritdoc/>
    public float DisplayScale { get; set; }

    /// <inheritdoc/>
    public IPlotMenu? Menu
    {
        get
        {
            if (!IsMenuAssigned)
            {
                Menu = new WpfPlotMenu(this);
            }

            return field;
        }

        set
        {
            field = value;
            IsMenuAssigned = true;
        }
    }

    /// <inheritdoc/>
    public Interactivity.UserInputProcessor UserInputProcessor => _inputProcessor ??= new(this);

    /// <inheritdoc/>
    FrameworkElement IWpfPlot.Host => this;

    /// <inheritdoc/>
    FrameworkElement IWpfPlot.Surface => PlotFrameworkElement;

    /// <summary>Gets the handlers of the input of the drawing element.</summary>
    internal WpfPlotInput Input => field ??= new(this);

    /// <summary>Gets the one redraw queued for callers on other threads.</summary>
    internal PendingRedraw Redraw { get; }

    /// <summary>Gets the element that owns the drawing surface.</summary>
    protected abstract FrameworkElement PlotFrameworkElement { get; }

    /// <summary>Gets or sets a value indicating whether a menu was created or assigned, so that a null menu stays off.</summary>
    private bool IsMenuAssigned { get; set; }

    /// <inheritdoc/>
    public abstract void Refresh();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset(PlotModel plot) => PlotControlOperations.ReplacePlot(this, Multiplot, Plot, plot, static (control, next) => control.Plot = next);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowContextMenu(Pixel position) => Menu?.ShowContextMenu(position);

    /// <inheritdoc/>
    public float DetectDisplayScale() => (float)VisualTreeHelper.GetDpi(this).DpiScaleX;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel GetPlotPixelPosition(MouseEventArgs e) => e.ToPixel(PlotFrameworkElement);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel GetCurrentPlotPixelPosition() => PlotFrameworkElement.ToPixel(Mouse.GetPosition(PlotFrameworkElement));

    /// <inheritdoc/>
    public void SetCursor(PlotCursor cursor) => Cursor = cursor.GetCursor();

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        UserInputProcessor.ProcessKeyDown(e);
        base.OnKeyDown(e);
    }

    /// <inheritdoc/>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        UserInputProcessor.ProcessKeyUp(e);
        base.OnKeyUp(e);
    }
}
