// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Threading;
using CrissCross.Plot;
using SkiaSharp;
using Controls = Avalonia.Controls;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;
using PlotMultiplot = CrissCross.Plot.Multiplot;
using PlotPixelRect = CrissCross.Plot.PixelRect;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Provides an interactive Avalonia plot control.</summary>
[System.Diagnostics.DebuggerDisplay("AvaPlot: {Plot}")]
public class AvaPlot : Controls.Control, IPlotControl
{
    /// <summary>Keeps at most one redraw queued on the UI thread.</summary>
    private readonly PendingRedraw _redraw;

    /// <summary>The values that change while the object is in use.</summary>
    private AvaPlotState _state = new() { HandleMouseWheelEvent = true, DisplayScale = 1 };

    /// <summary>Initializes a new instance of the <see cref="AvaPlot"/> class.</summary>
    public AvaPlot()
    {
        _redraw = new(InvalidateVisual, PostRedraw);
        Plot = new() { PlotControl = this };
        Multiplot = new PlotMultiplot(Plot);
        ClipToBounds = true;
        DisplayScale = DetectDisplayScale();
        Focusable = true;
        Refresh();
    }

    /// <inheritdoc/>
    public PlotModel Plot { get; internal set; }

    /// <inheritdoc/>
    public IMultiplot Multiplot { get; set; }

    /// <inheritdoc/>
    public IPlotMenu? Menu
    {
        get => _state.IsMenuOff ? null : field ??= new AvaPlotMenu(this);
        set
        {
            field = value;
            _state = _state with { IsMenuOff = value is null };
        }
    }

    /// <inheritdoc/>
    public Interactivity.UserInputProcessor UserInputProcessor => _state.UserInputProcessor ?? CreateInputProcessor();

    /// <inheritdoc/>
    public GRContext? GRContext => null;

    /// <summary>Gets or sets whether mouse-wheel events are handled instead of bubbling to parent controls.</summary>
    public bool HandleMouseWheelEvent
    {
        get => _state.HandleMouseWheelEvent;
        set => _state = _state with { HandleMouseWheelEvent = value };
    }

    /// <inheritdoc/>
    public float DisplayScale
    {
        get => _state.DisplayScale;
        set => _state = _state with { DisplayScale = value };
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset(PlotModel plot) => PlotControlOperations.ReplacePlot(this, Multiplot, Plot, plot, static (control, next) => control.Plot = next);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh() => _redraw.Request();

    /// <inheritdoc/>
    public void ShowContextMenu(Pixel position)
    {
        if (_state.IsMenuOff)
        {
            return;
        }

        Menu!.ShowContextMenu(position);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DetectDisplayScale() => 1.0F;

    /// <inheritdoc/>
    public void SetCursor(PlotCursor cursor) => Cursor = cursor.GetCursor();

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        Rect controlBounds = new(Bounds.Size);
        CustomDrawOp customDrawOp = new(controlBounds, Multiplot);
        context.Custom(customDrawOp);
    }

    /// <summary>Lets a later refresh queue again when the dispatcher drops a queued redraw.</summary>
    /// <param name="operation">The queued redraw.</param>
    /// <param name="redraw">What keeps track of the queued redraw.</param>
    /// <returns>False if the dispatcher will not run it.</returns>
    internal static bool Follow(DispatcherOperation operation, PendingRedraw redraw)
    {
        operation.Aborted += redraw.Aborted;
        return operation.Status != DispatcherOperationStatus.Aborted;
    }

    /// <summary>Draws the plot onto a leased Skia canvas. Nothing is drawn without Skia.</summary>
    /// <param name="leaseFeature">The feature that lends the canvas, or <see langword="null"/> when the renderer is not Skia.</param>
    /// <param name="multiplot">The plot renderer.</param>
    /// <param name="bounds">The bounds of the control.</param>
    internal static void Draw(ISkiaSharpApiLeaseFeature? leaseFeature, IMultiplot multiplot, in Rect bounds)
    {
        if (leaseFeature is null)
        {
            return;
        }

        using var lease = leaseFeature.Lease();
        PlotPixelRect plotRect = new(0, (float)bounds.Width, (float)bounds.Height, 0);
        using SKAutoCanvasRestore canvasRestore = new(lease.SkCanvas, false);
        _ = lease.SkCanvas.SaveLayer();
        multiplot.Render(lease.SkCanvas, plotRect);
    }

    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var pixel = e.ToPixel(this);
        var kind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
        UserInputProcessor.ProcessMouseDown(pixel, kind, e.KeyModifiers);
        e.Pointer.Capture(this);
    }

    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        var pixel = e.ToPixel(this);
        var kind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
        UserInputProcessor.ProcessMouseUp(pixel, kind, e.KeyModifiers);
        e.Pointer.Capture(null);
    }

    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        var pixel = e.ToPixel(this);
        UserInputProcessor.ProcessMouseMove(pixel, e.KeyModifiers);
    }

    /// <inheritdoc/>
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        var pixel = e.ToPixel(this);
        var delta = (float)e.Delta.Y;
        if (delta != 0)
        {
            UserInputProcessor.ProcessMouseWheel(pixel, delta, e.KeyModifiers);
        }

        e.Handled = HandleMouseWheelEvent;
    }

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e) => UserInputProcessor.ProcessKeyDown(e);

    /// <inheritdoc/>
    protected override void OnKeyUp(KeyEventArgs e) => UserInputProcessor.ProcessKeyUp(e);

    /// <inheritdoc/>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        UserInputProcessor.ProcessLostFocus();
    }

    /// <summary>Queues a redraw on the UI thread.</summary>
    /// <param name="redraw">The redraw.</param>
    /// <returns>False if the dispatcher will not run it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool PostRedraw(Action redraw) => Follow(Dispatcher.UIThread.InvokeAsync(redraw, DispatcherPriority.Background), _redraw);

    /// <summary>Makes the input processor when it is first asked for.</summary>
    /// <returns>The processor.</returns>
    private Interactivity.UserInputProcessor CreateInputProcessor()
    {
        Interactivity.UserInputProcessor processor = new(this);
        _state = _state with { UserInputProcessor = processor };
        return processor;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct AvaPlotState
    {
        /// <summary>Gets the lazily initialized input processor.</summary>
        public Interactivity.UserInputProcessor? UserInputProcessor { get; init; }

        /// <summary>Gets a value indicating whether the menu was set to <see langword="null"/>, so that no default menu is made.</summary>
        public bool IsMenuOff { get; init; }

        /// <summary>Gets a value indicating whether mouse-wheel events are handled instead of bubbling to parent controls.</summary>
        public bool HandleMouseWheelEvent { get; init; }

        /// <summary>Gets the number of device pixels for each layout unit.</summary>
        public float DisplayScale { get; init; }
    }

    /// <summary>Draws the plot using Avalonia's Skia drawing context.</summary>
    internal sealed class CustomDrawOp : ICustomDrawOperation
    {
        /// <summary>The multiplot rendered by this operation.</summary>
        private readonly IMultiplot _multiplot;

        /// <summary>Initializes a new instance of the <see cref="CustomDrawOp"/> class.</summary>
        /// <param name="bounds">The bounds of the control.</param>
        /// <param name="multiplot">The plot renderer.</param>
        public CustomDrawOp(in Rect bounds, IMultiplot multiplot)
        {
            ArgumentExceptionHelper.ThrowIfNull(multiplot);
            Bounds = bounds;
            _multiplot = multiplot;
        }

        /// <inheritdoc/>
        public Rect Bounds { get; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HitTest(Point p) => true;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ICustomDrawOperation? other) => ReferenceEquals(this, other);

        /// <inheritdoc/>
        public void Dispose()
        {
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(ImmediateDrawingContext context) => Draw(context.TryGetFeature<ISkiaSharpApiLeaseFeature>(), _multiplot, Bounds);

        /// <inheritdoc/>
        public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
    }
}
