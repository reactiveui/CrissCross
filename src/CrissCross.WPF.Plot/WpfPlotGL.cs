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

    /// <summary>The values that change while the object is in use.</summary>
    private WpfPlotGLState _state;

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
        var previous = _state.RenderElement;
        base.OnApplyTemplate();
        var nextRenderElement = GetTemplateChild(PartSKElement) as SKGLElement;
        _state = _state with { RenderElement = nextRenderElement };
        Input.Move(previous, _state.RenderElement);
        MovePainting(previous, _state.RenderElement);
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

    /// <summary>Renders the current multiplot onto the OpenGL surface.</summary>
    /// <param name="sender">The rendering element.</param>
    /// <param name="e">The paint event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void OnPaintSurface(object? sender, SKPaintGLSurfaceEventArgs e) => WpfPlotOperations.Paint(Multiplot, e.Surface.Canvas);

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
    private GRContext? ElementContext() => _state.RenderElement?.GRContext;

    /// <summary>Asks the OpenGL element to draw again, if there is one.</summary>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void InvalidateElement() => _state.RenderElement?.InvalidateVisual();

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

    /// <summary>Makes the input processor when it is first asked for.</summary>
    /// <returns>The processor.</returns>
    private Interactivity.UserInputProcessor CreateInputProcessor()
    {
        Interactivity.UserInputProcessor processor = new(this);
        _state = _state with { InputProcessor = processor };
        return processor;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct WpfPlotGLState
    {
        /// <summary>Gets the lazily initialized input processor.</summary>
        public Interactivity.UserInputProcessor? InputProcessor { get; init; }

        /// <summary>Gets the current template's rendering element.</summary>
        public SKGLElement? RenderElement { get; init; }
    }
}
