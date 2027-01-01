// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SkiaSharp;
using SkiaSharp.Views.Desktop;
using SkiaSharp.Views.WPF;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Displays an interactive plot using software rendering.</summary>
[System.Diagnostics.DebuggerDisplay("WpfPlot: {GRContext}")]
[System.ComponentModel.ToolboxItem(true)]
[System.ComponentModel.DesignTimeVisible(true)]
[TemplatePart(Name = PartSKElement, Type = typeof(SKElement))]
public partial class WpfPlot : System.Windows.Controls.Control, IWpfPlot
{
    /// <summary>The name of the rendering element in the control template.</summary>
    private const string PartSKElement = "PART_SKElement";

    /// <summary>The values that change while the object is in use.</summary>
    private WpfPlotState _state;

    /// <summary>Initializes static metadata for the control.</summary>
    static WpfPlot() => DefaultStyleKeyProperty.OverrideMetadata(typeof(WpfPlot), new FrameworkPropertyMetadata(typeof(WpfPlot)));

    /// <summary>Initializes a new instance of the <see cref="WpfPlot"/> class.</summary>
    public WpfPlot()
    {
        Plot = new() { PlotControl = this };
        Multiplot = new Multiplot(Plot);
        DisplayScale = DetectDisplayScale();
        Focusable = true;
        Redraw = WpfPlotOperations.CreateRedraw(Dispatcher, Refresh);
    }

    /// <inheritdoc/>
    public virtual GRContext? GRContext => null;

    /// <summary>Gets or sets a value indicating whether a menu was created or assigned, so that a null menu stays off.</summary>
    private bool IsMenuAssigned { get; set; }

    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        var previous = _state.RenderElement;
        base.OnApplyTemplate();
        var nextRenderElement = GetTemplateChild(PartSKElement) as SKElement;
        _state = _state with { RenderElement = nextRenderElement };
        Input.Move(previous, _state.RenderElement);
        if (previous is not null)
        {
            previous.PaintSurface -= OnPaintSurface;
        }

        if (_state.RenderElement is null)
        {
            return;
        }

        _state.RenderElement.PaintSurface += OnPaintSurface;
    }

    /// <inheritdoc/>
    public virtual void Refresh()
    {
        if (!CheckAccess())
        {
            Redraw.Request();
            return;
        }

        _state.RenderElement?.InvalidateVisual();
    }

    /// <summary>Renders the current multiplot onto the software surface.</summary>
    /// <param name="sender">The rendering element.</param>
    /// <param name="e">The paint event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e) => WpfPlotOperations.Paint(Multiplot, e.Surface.Canvas);

    /// <summary>Makes the input processor when it is first asked for.</summary>
    /// <returns>The processor.</returns>
    private Interactivity.UserInputProcessor CreateInputProcessor()
    {
        Interactivity.UserInputProcessor processor = new(this);
        _state = _state with { InputProcessor = processor };
        return processor;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct WpfPlotState
    {
        /// <summary>Gets the lazily initialized input processor.</summary>
        public Interactivity.UserInputProcessor? InputProcessor { get; init; }

        /// <summary>Gets the current template's rendering element.</summary>
        public SKElement? RenderElement { get; init; }
    }
}
