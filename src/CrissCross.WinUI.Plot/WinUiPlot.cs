// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using SkiaSharp;
using SkiaSharp.Views.Windows;
using Windows.System;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;
using PlotMultiplot = CrissCross.Plot.Multiplot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>Displays an interactive plot in a WinUI application.</summary>
[System.Diagnostics.DebuggerDisplay("WinUiPlot: {Plot}")]
public partial class WinUiPlot : SKXamlCanvas, IPlotControl
{
    /// <summary>Joins refresh requests from other threads into one redraw on the application thread.</summary>
    private readonly PendingRedraw _redraw;

    /// <summary>The values that change while the object is in use.</summary>
    private WinUiPlotState _state = new() { HandleMouseWheelEvent = true, DisplayScale = 1 };

    /// <summary>Initializes a new instance of the <see cref="WinUiPlot"/> class.</summary>
    public WinUiPlot()
    {
        _redraw = new(Invalidate, PostRedraw);
        Plot = new() { PlotControl = this };
        Multiplot = new PlotMultiplot(Plot);
        DisplayScale = DetectDisplayScale();
        IsTabStop = true;
        PaintSurface += OnPaintSurface;
        PointerPressed += OnPointerPressed;
        PointerReleased += OnPointerReleased;
        PointerMoved += OnPointerMoved;
        PointerWheelChanged += OnPointerWheelChanged;
        KeyDown += OnKeyDown;
        KeyUp += OnKeyUp;
        LostFocus += (_, _) => UserInputProcessor.ProcessLostFocus();
        Loaded += (_, _) => TakeDisplayScale();
    }

    /// <summary>Gets the plot that this control shows.</summary>
    public PlotModel Plot { get; internal set; }

    /// <summary>Gets or sets the subplots that this control draws.</summary>
    public IMultiplot Multiplot { get; set; }

    /// <summary>Gets the graphics context. This control draws to a bitmap, so there is none.</summary>
    public GRContext? GRContext => null;

    /// <summary>Gets or sets the context menu. Set it to <see langword="null"/> to turn the menu off.</summary>
    public IPlotMenu? Menu
    {
        get => _state.IsMenuOff ? null : field ??= new WinUiPlotMenu(this);
        set
        {
            field = value;
            _state = _state with { IsMenuOff = value is null };
        }
    }

    /// <summary>Gets the processor that turns pointer and key input into plot actions.</summary>
    public Interactivity.UserInputProcessor UserInputProcessor => _state.UserInputProcessor ?? CreateInputProcessor();

    /// <summary>Gets or sets the number of device pixels for each layout unit.</summary>
    public float DisplayScale
    {
        get => _state.DisplayScale;
        set => _state = _state with { DisplayScale = value };
    }

    /// <summary>Gets or sets a value indicating whether a mouse wheel event is marked as handled, so a parent does not scroll.</summary>
    public bool HandleMouseWheelEvent
    {
        get => _state.HandleMouseWheelEvent;
        set => _state = _state with { HandleMouseWheelEvent = value };
    }

    /// <summary>Gets or sets what is told the pointer position, in device pixels, each time the pointer moves over the plot.</summary>
    internal Action<Pixel>? PointerPositionObserver { get; set; }

    /// <summary>Replaces the plot with a new, empty one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new());

    /// <summary>Replaces the plot with the one given.</summary>
    /// <param name="plot">The plot to show.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset(PlotModel plot) => PlotControlOperations.ReplacePlot(this, Multiplot, Plot, plot, static (control, next) => control.Plot = next);

    /// <summary>Redraws the plot. It can be called from any thread.</summary>
    public void Refresh()
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            _redraw.Request();
            return;
        }

        Invalidate();
    }

    /// <summary>Shows the context menu at a position.</summary>
    /// <param name="position">The position, in device pixels.</param>
    public void ShowContextMenu(Pixel position)
    {
        if (_state.IsMenuOff)
        {
            return;
        }

        Menu!.ShowContextMenu(position);
    }

    /// <summary>Reads the display scale of the window that holds the control.</summary>
    /// <returns>The number of device pixels for each layout unit, or 1 before the control is in a window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DetectDisplayScale() => WinUiPlotInput.DisplayScaleOf(XamlRoot?.RasterizationScale);

    /// <summary>Shows a cursor while the pointer is over the plot.</summary>
    /// <param name="cursor">The cursor.</param>
    public void SetCursor(PlotCursor cursor) => ProtectedCursor = InputSystemCursor.Create(WinUiPlotInput.ToCursorShape(cursor));

    /// <summary>Draws the subplots on a surface.</summary>
    /// <param name="multiplot">The subplots.</param>
    /// <param name="surface">The surface to draw on.</param>
    internal static void Paint(IMultiplot multiplot, SKSurface surface)
    {
        surface.Canvas.Clear();
        multiplot.Render(surface);
    }

    /// <summary>Takes the display scale of the window, and tells the plot to draw at it.</summary>
    internal void TakeDisplayScale()
    {
        DisplayScale = DetectDisplayScale();
        Plot.ScaleFactor = DisplayScale;
    }

    /// <summary>Starts a press and takes the keyboard focus.</summary>
    /// <param name="pixel">The position, in device pixels.</param>
    /// <param name="kind">What changed about the pointer.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    internal void HandlePointerPressed(Pixel pixel, PointerUpdateKind kind, VirtualKeyModifiers modifiers)
    {
        _ = Focus(FocusState.Pointer);
        UserInputProcessor.ProcessPointerPressed(pixel, kind, modifiers);
    }

    /// <summary>Follows the pointer, and tells the listeners where it is.</summary>
    /// <param name="pixel">The position, in device pixels.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    internal void HandlePointerMoved(Pixel pixel, VirtualKeyModifiers modifiers)
    {
        UserInputProcessor.ProcessPointerMoved(pixel, modifiers);
        PointerPositionObserver?.Invoke(pixel);
    }

    /// <summary>Gets a pointer position in device pixels.</summary>
    /// <param name="e">The pointer event.</param>
    /// <returns>The position.</returns>
    [ExcludeFromCodeCoverage]
    internal Pixel ToPixel(PointerRoutedEventArgs e)
    {
        var position = e.GetCurrentPoint(this).Position;
        return WinUiPlotInput.ToPixel(position.X, position.Y, DisplayScale);
    }

    /// <summary>Draws the plot when the canvas asks for it.</summary>
    /// <param name="sender">The canvas.</param>
    /// <param name="e">The surface to draw on.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e) => Paint(Multiplot, e.Surface);

    /// <summary>Starts a press and keeps the pointer until it is released.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    private void OnPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        HandlePointerPressed(ToPixel(e), e.GetCurrentPoint(this).Properties.PointerUpdateKind, e.KeyModifiers);
        _ = CapturePointer(e.Pointer);
    }

    /// <summary>Ends a press and lets the pointer go.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    private void OnPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        UserInputProcessor.ProcessPointerReleased(ToPixel(e), e.GetCurrentPoint(this).Properties.PointerUpdateKind, e.KeyModifiers);
        ReleasePointerCapture(e.Pointer);
    }

    /// <summary>Follows the pointer.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPointerMoved(object sender, PointerRoutedEventArgs e) => HandlePointerMoved(ToPixel(e), e.KeyModifiers);

    /// <summary>Zooms with the mouse wheel.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The pointer event.</param>
    [ExcludeFromCodeCoverage]
    private void OnPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        UserInputProcessor.ProcessPointerWheel(ToPixel(e), e.GetCurrentPoint(this).Properties.MouseWheelDelta, e.KeyModifiers);
        e.Handled = HandleMouseWheelEvent;
    }

    /// <summary>Passes a key press to the plot.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The key event.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnKeyDown(object sender, KeyRoutedEventArgs e) => UserInputProcessor.Process(new Interactivity.UserActions.KeyDown(WinUiPlotInput.ToPlotKey(e.Key)));

    /// <summary>Passes a key release to the plot.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="e">The key event.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnKeyUp(object sender, KeyRoutedEventArgs e) => UserInputProcessor.Process(new Interactivity.UserActions.KeyUp(WinUiPlotInput.ToPlotKey(e.Key)));

    /// <summary>Queues a redraw on the application thread.</summary>
    /// <param name="redraw">The redraw.</param>
    /// <returns>Whether the redraw was queued.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool PostRedraw(Action redraw) => DispatcherQueue.TryEnqueue(() => redraw());

    /// <summary>Makes the input processor when it is first asked for.</summary>
    /// <returns>The processor.</returns>
    private Interactivity.UserInputProcessor CreateInputProcessor()
    {
        Interactivity.UserInputProcessor processor = new(this);
        _state = _state with { UserInputProcessor = processor };
        return processor;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct WinUiPlotState
    {
        /// <summary>Gets the input processor, made when it is first asked for.</summary>
        public Interactivity.UserInputProcessor? UserInputProcessor { get; init; }

        /// <summary>Gets a value indicating whether the menu was set to <see langword="null"/>, which turns the context menu off.</summary>
        public bool IsMenuOff { get; init; }

        /// <summary>Gets a value indicating whether a mouse wheel event is marked as handled, so a parent does not scroll.</summary>
        public bool HandleMouseWheelEvent { get; init; }

        /// <summary>Gets the number of device pixels for each layout unit.</summary>
        public float DisplayScale { get; init; }
    }
}
