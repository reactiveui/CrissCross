// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Diagnostics.CodeAnalysis;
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

/// <summary>Displays an interactive plot using an OpenGL rendering surface.</summary>
[System.Diagnostics.DebuggerDisplay("WpfPlotGL: {GRContext}")]
[System.ComponentModel.ToolboxItem(false)]
[System.ComponentModel.DesignTimeVisible(true)]
[TemplatePart(Name = PartSKElement, Type = typeof(SKGLElement))]
public partial class WpfPlotGL : System.Windows.Controls.Control, IWpfPlot
{
    /// <summary>The name of the rendering element in the control template.</summary>
    private const string PartSKElement = "PART_SKElement";

    /// <summary>The lazily initialized input processor.</summary>
    private Interactivity.UserInputProcessor? _inputProcessor;

    /// <summary>The current template's rendering element.</summary>
    private SKGLElement? _renderElement;

    /// <summary>Initializes static metadata for the control.</summary>
    static WpfPlotGL() => DefaultStyleKeyProperty.OverrideMetadata(typeof(WpfPlotGL), new FrameworkPropertyMetadata(typeof(WpfPlotGL)));

    /// <summary>Initializes a new instance of the <see cref="WpfPlotGL"/> class.</summary>
    public WpfPlotGL()
    {
        Plot = new() { PlotControl = this };
        Multiplot = new Multiplot(Plot);
        DisplayScale = DetectDisplayScale();
        Focusable = true;
        Redraw = WpfPlotOperations.CreateRedraw(Dispatcher, Refresh);
    }

    /// <inheritdoc/>
    public virtual GRContext? GRContext => ElementContext();

    /// <summary>Gets or sets a value indicating whether a menu was created or assigned, so that a null menu stays off.</summary>
    private bool IsMenuAssigned { get; set; }

    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        var previous = _renderElement;
        base.OnApplyTemplate();
        _renderElement = GetTemplateChild(PartSKElement) as SKGLElement;
        Input.Move(previous, _renderElement);
        MovePainting(previous, _renderElement);
    }

    /// <inheritdoc/>
    public virtual void Refresh()
    {
        if (!CheckAccess())
        {
            Redraw.Request();
            return;
        }

        InvalidateElement();
    }

    /// <summary>Gets the drawing element that the template gave the control.</summary>
    /// <param name="element">The element, or <see langword="null"/> when the template gave none.</param>
    /// <returns>The element.</returns>
    /// <exception cref="InvalidOperationException">There is no element.</exception>
    internal static FrameworkElement RequireElement(FrameworkElement? element) =>
        element ?? throw new InvalidOperationException("The plot template has not been applied.");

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

    /// <summary>Gets the graphics context of the OpenGL element, if there is one.</summary>
    /// <returns>The context, or <see langword="null"/>.</returns>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private GRContext? ElementContext() => _renderElement?.GRContext;

    /// <summary>Asks the OpenGL element to draw again, if there is one.</summary>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void InvalidateElement() => _renderElement?.InvalidateVisual();

    /// <summary>Moves the painting from the old OpenGL element to the new one.</summary>
    /// <param name="previous">The element of the old template, if there was one.</param>
    /// <param name="next">The element of the new template, if it has one.</param>
    [ExcludeFromCodeCoverage]
    private void MovePainting(SKGLElement? previous, SKGLElement? next)
    {
        if (previous is not null)
        {
            previous.PaintSurface -= OnPaintSurface;
        }

        if (next is not null)
        {
            next.PaintSurface += OnPaintSurface;
        }
    }

    /// <summary>Renders the current multiplot onto the OpenGL surface.</summary>
    /// <param name="sender">The rendering element.</param>
    /// <param name="e">The paint event arguments.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPaintSurface(object? sender, SKPaintGLSurfaceEventArgs e) => WpfPlotOperations.Paint(Multiplot, e.Surface.Canvas);
}
