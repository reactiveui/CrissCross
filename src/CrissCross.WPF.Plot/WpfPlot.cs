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

    /// <summary>The lazily initialized input processor.</summary>
    private Interactivity.UserInputProcessor? _inputProcessor;

    /// <summary>The current template's rendering element.</summary>
    private SKElement? _renderElement;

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
        var previous = _renderElement;
        base.OnApplyTemplate();
        _renderElement = GetTemplateChild(PartSKElement) as SKElement;
        Input.Move(previous, _renderElement);
        if (previous is not null)
        {
            previous.PaintSurface -= OnPaintSurface;
        }

        if (_renderElement is null)
        {
            return;
        }

        _renderElement.PaintSurface += OnPaintSurface;
    }

    /// <inheritdoc/>
    public virtual void Refresh()
    {
        if (!CheckAccess())
        {
            Redraw.Request();
            return;
        }

        _renderElement?.InvalidateVisual();
    }

    /// <summary>Renders the current multiplot onto the software surface.</summary>
    /// <param name="sender">The rendering element.</param>
    /// <param name="e">The paint event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e) => WpfPlotOperations.Paint(Multiplot, e.Surface.Canvas);
}
