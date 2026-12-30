// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Threading;
using CrissCross.Plot.Grids;
using CrissCross.Plot.Rendering;
using CrissCross.Plot.Stylers;

namespace CrissCross.Plot;

/// <summary>Owns the plottables, axes, layout, and rendering state for a figure.</summary>
[System.Diagnostics.DebuggerDisplay("Plot: {PlottableList}")]
public class Plot : IDisposable
{
    /// <summary>The radius used when none is given.</summary>
    private const float DefaultRadius = 10;

    /// <summary>The y used when none is given.</summary>
    private const float DefaultY = 10;

    /// <summary>The width used when none is given.</summary>
    private const int DefaultWidth = 400;

    /// <summary>The height used when none is given.</summary>
    private const int DefaultHeight = 300;

    /// <summary>The quality used when none is given.</summary>
    private const int DefaultQuality = 85;

    /// <summary>The lock shared by drawing, user input and edits. It is entered through <see cref="EnterSync"/>.</summary>
    private readonly Lock _sync = new();

    /// <summary>Gets or sets style for the background of the entire figure.</summary>
    public BackgroundStyle FigureBackground { get; set; } = new() { Color = Colors.White };

    /// <summary>Gets or sets style for the data area within the axis frames.</summary>
    public BackgroundStyle DataBackground { get; set; } = new() { Color = Colors.Transparent };

    /// <summary>Gets the plottables in their rendering order.</summary>
    /// <remarks>Hold <see cref="EnterSync"/> before changing this list directly. <see cref="Add"/>, <c>Remove</c>, <c>Clear</c> and the
    /// <c>Move</c> methods take that lock themselves.</remarks>
    public List<IPlottable> PlottableList { get; } = [];

    /// <summary>Gets the helper used to add plottables to this plot.</summary>
    public PlottableAdder Add { get => field ?? Interlocked.CompareExchange(ref field, new(this), null) ?? field; }

    /// <summary>Gets the manager responsible for rendering this plot.</summary>
    public RenderManager RenderManager { get => field ?? Interlocked.CompareExchange(ref field, new(this), null) ?? field; }

    /// <summary>Gets the layout and render details from the most recent render.</summary>
    public RenderDetails LastRender => RenderManager.LastRender;

    /// <summary>Gets the layout manager for this plot.</summary>
    public LayoutManager Layout { get => field ?? Interlocked.CompareExchange(ref field, new(this), null) ?? field; }

    /// <summary>Gets or sets the border style drawn around the figure.</summary>
    public LineStyle FigureBorder { get; set; } = LineStyle.None;

    /// <summary>Gets or sets the border style drawn around the data area.</summary>
    public LineStyle DataBorder { get; set; } = LineStyle.None;

    /// <summary>Gets or sets the interactive zoom rectangle used by this plot.</summary>
    public IZoomRectangle ZoomRectangle { get => field ?? Interlocked.CompareExchange(ref field, new Plottables.ZoomRectangle(this), null) ?? field; set; }

    /// <summary>Gets or sets the scale applied when converting between screen pixels and plot pixels.</summary>
    public double ScaleFactor { get => ScaleFactorF; set => ScaleFactorF = (float)value; }

    /// <summary>Gets the axes and panels associated with this plot.</summary>
    public AxisManager Axes { get => field ?? Interlocked.CompareExchange(ref field, new(this), null) ?? field; }

    /// <summary>Gets the font styler for this plot.</summary>
    public FontStyler Font { get => field ?? Interlocked.CompareExchange(ref field, new(this), null) ?? field; }

    /// <summary>Gets or sets the legend for this plot.</summary>
    public Legend Legend { get => field ?? Interlocked.CompareExchange(ref field, new(this), null) ?? field; set; }

    /// <summary>Gets the default grid for this plot.</summary>
    public DefaultGrid Grid => Axes.DefaultGrid;

    /// <summary>Gets or sets the benchmark plottable used to measure rendering performance.</summary>
    public IPlottable Benchmark { get; set; } = new Plottables.Benchmark();

    /// <summary>Gets a value indicating whether this thread holds the lock that drawing takes.</summary>
    public bool IsSyncEntered => PlotSyncScope.IsEntered(_sync);

    /// <summary>Gets or sets the interactive control associated with this plot, if any.</summary>
    public IPlotControl? PlotControl { get; set; }

    /// <summary>Gets or sets the limits for what this plot draws and saves. <see langword="null"/> follows <see cref="PlotResourceLimits.Default"/>.</summary>
    public PlotResourceLimits? ResourceLimits { get; set; }

    /// <summary>Gets or sets the callback raised when the hovered interactive handle changes.</summary>
    public EventHandler<InteractiveHandle?>? HandleHoverChanged { get; set; }

    /// <summary>Gets or sets the callback raised when an interactive handle is pressed.</summary>
    public EventHandler<InteractiveHandle>? HandlePressed { get; set; }

    /// <summary>Gets or sets the callback raised when an interactive handle is moved.</summary>
    public EventHandler<InteractiveHandle>? HandleMoved { get; set; }

    /// <summary>Gets or sets the callback raised when an interactive handle is released.</summary>
    public EventHandler<InteractiveHandle>? HandleReleased { get; set; }

    /// <summary>Gets the single-precision scale factor used by pixel-coordinate conversion.</summary>
    internal float ScaleFactorF { get; private set; } = 1.0F;

    /// <summary>Takes the lock that drawing takes, until the result is disposed.</summary>
    /// <returns>The held lock.</returns>
    /// <remarks>Hold it to make several edits appear in one drawing, or to edit a plot from another thread.
    /// A thread that already holds the lock can take it again. Do not wait for another thread while holding it.</remarks>
    public PlotSyncScope EnterSync() => new(_sync);

    /// <summary>Disposes the resources owned by this plot.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Maps plot coordinates to screen pixels using the default axes and most recent layout.</summary>
    /// <param name="coordinates">The plot coordinates to map.</param>
    /// <returns>The corresponding screen pixel.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel GetPixel(Coordinates coordinates) => GetPixel(coordinates, Axes.Bottom, Axes.Left);

    /// <summary>Maps plot coordinates to screen pixels using the specified axes and most recent layout.</summary>
    /// <param name="coordinates">The plot coordinates to map.</param>
    /// <param name="horizontalAxis">The horizontal axis used for the mapping.</param>
    /// <param name="verticalAxis">The vertical axis used for the mapping.</param>
    /// <returns>The corresponding screen pixel.</returns>
    public Pixel GetPixel(Coordinates coordinates, IXAxis horizontalAxis, IYAxis verticalAxis)
    {
        var pixelX = horizontalAxis.GetPixel(coordinates.X, RenderManager.LastRender.DataRect);
        var pixelY = verticalAxis.GetPixel(coordinates.Y, RenderManager.LastRender.DataRect);

        return new Pixel(pixelX, pixelY).Multiply(ScaleFactorF);
    }

    /// <summary>Maps a screen pixel to plot coordinates using the most recent layout.</summary>
    /// <param name="pixel">The screen pixel to map.</param>
    /// <returns>The corresponding plot coordinates.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Coordinates GetCoordinates(Pixel pixel) =>
        GetCoordinates(pixel, null, null);

    /// <summary>Maps a screen pixel to plot coordinates using the most recent layout.</summary>
    /// <param name="pixel">The screen pixel to map.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <returns>The corresponding plot coordinates.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Coordinates GetCoordinates(Pixel pixel, IXAxis? horizontalAxis) =>
        GetCoordinates(pixel, horizontalAxis, null);

    /// <summary>Maps a screen pixel to plot coordinates using the most recent layout.</summary>
    /// <param name="pixel">The screen pixel to map.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <param name="verticalAxis">The vertical axis to use, or <see langword="null"/> to use the left axis.</param>
    /// <returns>The corresponding plot coordinates.</returns>
    public Coordinates GetCoordinates(Pixel pixel, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        var scaledPixel = pixel.Divide(ScaleFactorF);
        var dataRect = RenderManager.LastRender.DataRect;
        var coordinateX = (horizontalAxis ?? Axes.Bottom).GetCoordinate(scaledPixel.X, dataRect);
        var coordinateY = (verticalAxis ?? Axes.Left).GetCoordinate(scaledPixel.Y, dataRect);
        return new(coordinateX, coordinateY);
    }

    /// <summary>Maps screen pixel coordinates to plot coordinates using the most recent layout.</summary>
    /// <param name="x">The horizontal screen-pixel position.</param>
    /// <param name="y">The vertical screen-pixel position.</param>
    /// <returns>The corresponding plot coordinates.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Coordinates GetCoordinates(float x, float y) =>
        GetCoordinates(x, y, null, null);

    /// <summary>Maps screen pixel coordinates to plot coordinates using the most recent layout.</summary>
    /// <param name="x">The horizontal screen-pixel position.</param>
    /// <param name="y">The vertical screen-pixel position.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <returns>The corresponding plot coordinates.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Coordinates GetCoordinates(float x, float y, IXAxis? horizontalAxis) =>
        GetCoordinates(x, y, horizontalAxis, null);

    /// <summary>Maps screen pixel coordinates to plot coordinates using the most recent layout.</summary>
    /// <param name="x">The horizontal screen-pixel position.</param>
    /// <param name="y">The vertical screen-pixel position.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <param name="verticalAxis">The vertical axis to use, or <see langword="null"/> to use the left axis.</param>
    /// <returns>The corresponding plot coordinates.</returns>
    public Coordinates GetCoordinates(float x, float y, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        Pixel pixel = new(x, y);
        return GetCoordinates(pixel, horizontalAxis, verticalAxis);
    }

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="x">The horizontal center position in screen pixels.</param>
    /// <param name="y">The vertical center position in screen pixels.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(float x, float y) =>
        GetCoordinateRect(x, y, DefaultRadius, null, null);

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="x">The horizontal center position in screen pixels.</param>
    /// <param name="y">The vertical center position in screen pixels.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(float x, float y, float radius) =>
        GetCoordinateRect(x, y, radius, null, null);

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="x">The horizontal center position in screen pixels.</param>
    /// <param name="y">The vertical center position in screen pixels.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(float x, float y, float radius, IXAxis? horizontalAxis) =>
        GetCoordinateRect(x, y, radius, horizontalAxis, null);

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="x">The horizontal center position in screen pixels.</param>
    /// <param name="y">The vertical center position in screen pixels.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <param name="verticalAxis">The vertical axis to use, or <see langword="null"/> to use the left axis.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    public CoordinateRect GetCoordinateRect(float x, float y, float radius, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        var leftPixel = (x - radius) / ScaleFactorF;
        var rightPixel = (x + radius) / ScaleFactorF;
        var topPixel = (y - radius) / ScaleFactorF;
        var bottomPixel = (y + radius) / ScaleFactorF;

        var dataRect = RenderManager.LastRender.DataRect;
        var firstXCoordinate = (horizontalAxis ?? Axes.Bottom).GetCoordinate(leftPixel, dataRect);
        var secondXCoordinate = (horizontalAxis ?? Axes.Bottom).GetCoordinate(rightPixel, dataRect);
        var firstYCoordinate = (verticalAxis ?? Axes.Left).GetCoordinate(topPixel, dataRect);
        var secondYCoordinate = (verticalAxis ?? Axes.Left).GetCoordinate(bottomPixel, dataRect);

        // rectify rectangles for inverted axes
        var left = Math.Min(firstXCoordinate, secondXCoordinate);
        var right = Math.Max(firstXCoordinate, secondXCoordinate);
        var bottom = Math.Min(firstYCoordinate, secondYCoordinate);
        var top = Math.Max(firstYCoordinate, secondYCoordinate);

        return new(left, right, bottom, top);
    }

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="pixel">The center point in screen pixels.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Pixel pixel) =>
        GetCoordinateRect(pixel, DefaultY, null, null);

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="pixel">The center point in screen pixels.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Pixel pixel, float radius) =>
        GetCoordinateRect(pixel, radius, null, null);

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="pixel">The center point in screen pixels.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Pixel pixel, float radius, IXAxis? horizontalAxis) =>
        GetCoordinateRect(pixel, radius, horizontalAxis, null);

    /// <summary>Creates a coordinate rectangle centered at a screen pixel, using the most recent layout.</summary>
    /// <param name="pixel">The center point in screen pixels.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <param name="verticalAxis">The vertical axis to use, or <see langword="null"/> to use the left axis.</param>
    /// <returns>The coordinate rectangle corresponding to the pixel hit area.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Pixel pixel, float radius, IXAxis? horizontalAxis, IYAxis? verticalAxis) => GetCoordinateRect(pixel.X, pixel.Y, radius, horizontalAxis, verticalAxis);

    /// <summary>Creates a coordinate rectangle centered at plot coordinates using the most recent layout.</summary>
    /// <param name="coordinates">The center point in plot coordinates.</param>
    /// <returns>The coordinate rectangle corresponding to the hit area.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Coordinates coordinates) =>
        GetCoordinateRect(coordinates, DefaultY, null, null);

    /// <summary>Creates a coordinate rectangle centered at plot coordinates using the most recent layout.</summary>
    /// <param name="coordinates">The center point in plot coordinates.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <returns>The coordinate rectangle corresponding to the hit area.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Coordinates coordinates, float radius) =>
        GetCoordinateRect(coordinates, radius, null, null);

    /// <summary>Creates a coordinate rectangle centered at plot coordinates using the most recent layout.</summary>
    /// <param name="coordinates">The center point in plot coordinates.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <returns>The coordinate rectangle corresponding to the hit area.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRect GetCoordinateRect(Coordinates coordinates, float radius, IXAxis? horizontalAxis) =>
        GetCoordinateRect(coordinates, radius, horizontalAxis, null);

    /// <summary>Creates a coordinate rectangle centered at plot coordinates using the most recent layout.</summary>
    /// <param name="coordinates">The center point in plot coordinates.</param>
    /// <param name="radius">The half-width and half-height of the hit area in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <param name="verticalAxis">The vertical axis to use, or <see langword="null"/> to use the left axis.</param>
    /// <returns>The coordinate rectangle corresponding to the hit area.</returns>
    public CoordinateRect GetCoordinateRect(Coordinates coordinates, float radius, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        radius /= ScaleFactorF;

        var dataRect = RenderManager.LastRender.DataRect;
        var radiusX = (horizontalAxis ?? Axes.Bottom).GetCoordinateDistance(radius, dataRect);
        var radiusY = (verticalAxis ?? Axes.Left).GetCoordinateDistance(radius, dataRect);
        return coordinates.ToRect(radiusX, radiusY);
    }

    /// <summary>Gets the axis containing the specified pixel, if any.</summary>
    /// <param name="pixel">The screen pixel to inspect.</param>
    /// <returns>The axis at the pixel, or <see langword="null"/> when no axis contains it.</returns>
    public IAxis? GetAxis(Pixel pixel)
    {
        var panel = GetPanel(pixel, axesOnly: true);
        return panel is IAxis axis ? axis : null;
    }

    /// <summary>Gets the panel containing the specified pixel, if any.</summary>
    /// <param name="pixel">The screen pixel to inspect.</param>
    /// <param name="axesOnly">Whether to consider only axis panels.</param>
    /// <returns>The panel at the pixel, or <see langword="null"/> when no matching panel contains it.</returns>
    public IPanel? GetPanel(Pixel pixel, bool axesOnly)
    {
        var layout = RenderManager.LastRender.Layout;
        if (layout.PanelSizes is null)
        {
            // Nothing has been drawn yet, so nothing has a place.
            return null;
        }

        using var paint = Paint.NewDisposablePaint();
        var panels = Axes.GetPanels();

        // Reverse here so the "highest" axis is returned in the case some overlap.
        for (int panelIndex = panels.Length - 1; panelIndex >= 0; panelIndex--)
        {
            var panel = panels[panelIndex];

            // A panel added since the last drawing has no size.
            if ((axesOnly && panel is not IAxis) || !layout.PanelSizes.TryGetValue(panel, out var axisPanelSize))
            {
                continue;
            }

            var axisRect = panel.GetPanelRect(layout.DataRect, axisPanelSize, layout.PanelOffsets[panel], paint);
            if (axisRect.Contains(pixel))
            {
                return panel;
            }
        }

        return null;
    }

    /// <summary>Gets the topmost interactive handle within the specified screen-pixel radius.</summary>
    /// <param name="pixelX">The horizontal screen-pixel position to inspect.</param>
    /// <param name="pixelY">The vertical screen-pixel position to inspect.</param>
    /// <returns>The topmost matching handle, or <see langword="null"/> when none is found.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public InteractiveHandle? GetInteractiveHandle(float pixelX, float pixelY) =>
        GetInteractiveHandle(pixelX, pixelY, DefaultRadius, null, null);

    /// <summary>Gets the topmost interactive handle within the specified screen-pixel radius.</summary>
    /// <param name="pixelX">The horizontal screen-pixel position to inspect.</param>
    /// <param name="pixelY">The vertical screen-pixel position to inspect.</param>
    /// <param name="radius">The hit-test radius in screen pixels.</param>
    /// <returns>The topmost matching handle, or <see langword="null"/> when none is found.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public InteractiveHandle? GetInteractiveHandle(float pixelX, float pixelY, float radius) =>
        GetInteractiveHandle(pixelX, pixelY, radius, null, null);

    /// <summary>Gets the topmost interactive handle within the specified screen-pixel radius.</summary>
    /// <param name="pixelX">The horizontal screen-pixel position to inspect.</param>
    /// <param name="pixelY">The vertical screen-pixel position to inspect.</param>
    /// <param name="radius">The hit-test radius in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <returns>The topmost matching handle, or <see langword="null"/> when none is found.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public InteractiveHandle? GetInteractiveHandle(float pixelX, float pixelY, float radius, IXAxis? horizontalAxis) =>
        GetInteractiveHandle(pixelX, pixelY, radius, horizontalAxis, null);

    /// <summary>Gets the topmost interactive handle within the specified screen-pixel radius.</summary>
    /// <param name="pixelX">The horizontal screen-pixel position to inspect.</param>
    /// <param name="pixelY">The vertical screen-pixel position to inspect.</param>
    /// <param name="radius">The hit-test radius in screen pixels.</param>
    /// <param name="horizontalAxis">The horizontal axis to use, or <see langword="null"/> to use the bottom axis.</param>
    /// <param name="verticalAxis">The vertical axis to use, or <see langword="null"/> to use the left axis.</param>
    /// <returns>The topmost matching handle, or <see langword="null"/> when none is found.</returns>
    public InteractiveHandle? GetInteractiveHandle(float pixelX, float pixelY, float radius, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        var rect = GetCoordinateRect(pixelX, pixelY, radius, horizontalAxis, verticalAxis);
        for (int index = PlottableList.Count - 1; index >= 0; index--)
        {
            if (PlottableList[index] is not IHasInteractiveHandles plottable)
            {
                continue;
            }

            var handle = plottable.GetHandle(rect);
            if (handle is not null)
            {
                return handle;
            }
        }

        return null;
    }

    /// <summary>Renders the plot onto an existing canvas with the specified dimensions.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="width">The canvas width in pixels.</param>
    /// <param name="height">The canvas height in pixels.</param>
    public void Render(SKCanvas canvas, int width, int height)
    {
        PixelRect rect = new(0, width, height, 0);
        Render(canvas, rect);
    }

    /// <summary>Renders the plot onto an existing canvas inside the specified rectangle.</summary>
    /// <param name="canvas">The destination canvas.</param>
    /// <param name="rect">The area of the canvas to render into.</param>
    public void Render(SKCanvas canvas, PixelRect rect)
    {
        lock (_sync)
        {
            RenderManager.Render(canvas, rect);
        }
    }

    /// <summary>Renders onto a surface, filling its clip area in the coordinates of its canvas.</summary>
    /// <param name="surface">The destination surface.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(SKSurface surface) => Render(surface.Canvas, CanvasClip.InCanvasUnits(surface.Canvas));

    /// <summary>Renders the plot to an in-memory image to update its layout.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void RenderInMemory() =>
        RenderInMemory(DefaultWidth, DefaultHeight);

    /// <summary>Renders the plot to an in-memory image to update its layout.</summary>
    /// <param name="width">The image width in pixels.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void RenderInMemory(int width) =>
        RenderInMemory(width, DefaultHeight);

    /// <summary>Renders the plot to an in-memory image to update its layout.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    public void RenderInMemory(int width, int height)
    {
        using var image = GetImage(width, height);
    }

    /// <summary>Creates an image of the specified dimensions and renders the plot into it.</summary>
    /// <param name="width">The image width in pixels; must be positive.</param>
    /// <param name="height">The image height in pixels; must be positive.</param>
    /// <returns>The rendered image, which the caller must dispose.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>width &lt; 1</c>.</exception>
    public Image GetImage(int width, int height)
    {
        if (width < 1)
        {
            throw new ArgumentException($"{nameof(width)} must be greater than 0");
        }

        if (height < 1)
        {
            throw new ArgumentException($"{nameof(height)} must be greater than 0");
        }

        (ResourceLimits ?? PlotResourceLimits.Default).ThrowIfTooManyPixels(width, height, nameof(width));
        SKImageInfo info = new(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var surface = Surfaces.Create(info);

        Render(surface.Canvas, width, height);
        return new(surface, ResourceLimits);
    }

    /// <summary>Renders the plot as a PNG and returns an HTML <c>img</c> element containing its Base64 data.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>The HTML image element.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public string GetPngHtml(int width, int height) =>
        GetPngHtml(width, height, string.Empty, string.Empty);

    /// <summary>Renders the plot as a PNG and returns an HTML <c>img</c> element containing its Base64 data.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="classContent">The value of the element's <c>class</c> attribute.</param>
    /// <returns>The HTML image element.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public string GetPngHtml(int width, int height, string classContent) =>
        GetPngHtml(width, height, classContent, string.Empty);

    /// <summary>Renders the plot as a PNG and returns an HTML <c>img</c> element containing its Base64 data.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="classContent">The value of the element's <c>class</c> attribute.</param>
    /// <param name="styleContent">The value of the element's <c>style</c> attribute.</param>
    /// <returns>The HTML image element.</returns>
    public string GetPngHtml(int width, int height, string classContent, string styleContent)
    {
        using var image = GetImage(width, height);
        var bytes = image.GetImageBytes();
        return ImageOperations.GetImageHtml(bytes, "png", classContent, styleContent);
    }

    /// <summary>Renders the plot as SVG and returns markup suitable for insertion into HTML.</summary>
    /// <param name="width">The SVG width in pixels.</param>
    /// <param name="height">The SVG height in pixels.</param>
    /// <returns>The SVG markup.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetSvgHtml(int width, int height) => GetSvgXml(width, height);

    /// <summary>Renders the plot and saves it as a JPEG image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>Information about the saved image and render.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveJpeg(string filePath, int width, int height) =>
        SaveJpeg(filePath, width, height, DefaultQuality);

    /// <summary>Renders the plot and saves it as a JPEG image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="quality">The JPEG quality from 0 to 100.</param>
    /// <returns>Information about the saved image and render.</returns>
    public SavedImageInfo SaveJpeg(string filePath, int width, int height, int quality)
    {
        using var image = GetImage(width, height);
        return image.SaveJpeg(filePath, quality).WithRenderDetails(RenderManager.LastRender);
    }

    /// <summary>Renders the plot and saves it as a PNG image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>Information about the saved image and render.</returns>
    public SavedImageInfo SavePng(string filePath, int width, int height)
    {
        using var image = GetImage(width, height);
        return image.SavePng(filePath).WithRenderDetails(RenderManager.LastRender);
    }

    /// <summary>Renders the plot and saves it as a bitmap image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>Information about the saved image and render.</returns>
    public SavedImageInfo SaveBmp(string filePath, int width, int height)
    {
        using var image = GetImage(width, height);
        return image.SaveBmp(filePath).WithRenderDetails(RenderManager.LastRender);
    }

    /// <summary>Renders the plot and saves it as a WebP image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>Information about the saved image and render.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo SaveWebp(string filePath, int width, int height) =>
        SaveWebp(filePath, width, height, DefaultQuality);

    /// <summary>Renders the plot and saves it as a WebP image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="quality">The WebP quality from 0 to 100.</param>
    /// <returns>Information about the saved image and render.</returns>
    public SavedImageInfo SaveWebp(string filePath, int width, int height, int quality)
    {
        using var image = GetImage(width, height);
        return image.SaveWebp(filePath, quality).WithRenderDetails(RenderManager.LastRender);
    }

    /// <summary>Renders the plot and saves it as an SVG image.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The SVG width in pixels.</param>
    /// <param name="height">The SVG height in pixels.</param>
    /// <returns>Information about the saved image and render.</returns>
    public SavedImageInfo SaveSvg(string filePath, int width, int height)
    {
        var xml = GetSvgXml(width, height);
        File.WriteAllText(filePath, xml);
        return new SavedImageInfo(filePath, Encoding.UTF8.GetByteCount(xml)).WithRenderDetails(RenderManager.LastRender);
    }

    /// <summary>Renders the plot and returns its SVG markup.</summary>
    /// <param name="width">The SVG width in pixels.</param>
    /// <param name="height">The SVG height in pixels.</param>
    /// <returns>The rendered SVG document.</returns>
    public string GetSvgXml(int width, int height)
    {
        RenderInMemory(width, height);
        lock (_sync)
        {
            var originalClearState = RenderManager.ClearCanvasBeforeEachRender;
            try
            {
                RenderManager.ClearCanvasBeforeEachRender = false;
                return SvgImage.Draw(width, height, canvas => Render(canvas, width, height));
            }
            finally
            {
                RenderManager.ClearCanvasBeforeEachRender = originalClearState;
            }
        }
    }

    /// <summary>Saves the plot using the image format inferred from the file extension.</summary>
    /// <param name="filePath">The destination file path, whose extension selects the format.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>Information about the saved image and render.</returns>
    public SavedImageInfo Save(string filePath, int width, int height)
    {
        var format = ImageFormats.FromFilename(filePath);
        return Save(filePath, width, height, format);
    }

    /// <summary>Renders the plot and saves it in the specified image format.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="format">The image format to write.</param>
    /// <returns>Information about the saved image and render.</returns>
    /// <exception cref="ArgumentException">The format is not one of the known formats.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SavedImageInfo Save(string filePath, int width, int height, ImageFormat format) =>
        Save(filePath, width, height, format, DefaultQuality);

    /// <summary>Renders the plot and saves it in the specified image format.</summary>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="format">The image format to write.</param>
    /// <param name="quality">The encoding quality for formats that support it.</param>
    /// <returns>Information about the saved image and render.</returns>
    /// <exception cref="ArgumentException">The format is not one of the known formats.</exception>
    public SavedImageInfo Save(string filePath, int width, int height, ImageFormat format, int quality)
    {
        if (format == ImageFormat.Svg)
        {
            return SaveSvg(filePath, width, height).WithRenderDetails(RenderManager.LastRender);
        }

        // SVG is the only known format that is not made of pixels, and an unknown one is refused before anything is drawn.
        _ = format.IsRasterFormat();
        using var image = GetImage(width, height);
        return image.Save(filePath, format, quality).WithRenderDetails(RenderManager.LastRender);
    }

    /// <summary>Renders the plot and returns the encoded image bytes.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>The encoded image bytes.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public byte[] GetImageBytes(int width, int height) =>
        GetImageBytes(width, height, ImageFormat.Bmp);

    /// <summary>Renders the plot and returns the encoded image bytes.</summary>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <param name="format">The image format to encode.</param>
    /// <returns>The encoded image bytes.</returns>
    public byte[] GetImageBytes(int width, int height, ImageFormat format)
    {
        using var image = GetImage(width, height);
        return image.GetImageBytes(format);
    }

    /// <summary>Creates a raster image containing the legend.</summary>
    /// <returns>The legend image, which the caller must dispose.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Image GetLegendImage() => Legend.GetImage();

    /// <summary>Returns the legend as SVG markup.</summary>
    /// <returns>The legend's SVG document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetLegendSvgXml() => Legend.GetSvgXml();

    /// <summary>Removes every occurrence of the specified plottable from this plot.</summary>
    /// <param name="plottable">The plottable to remove.</param>
    public void Remove(IPlottable plottable)
    {
        lock (_sync)
        {
            while (PlottableList.Contains(plottable))
            {
                _ = PlottableList.Remove(plottable);
            }
        }
    }

    /// <summary>Removes the specified panel from this plot's axes.</summary>
    /// <param name="panel">The panel to remove.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Remove(IPanel panel) => Axes.Remove(panel);

    /// <summary>Removes the specified axis from this plot.</summary>
    /// <param name="axis">The axis to remove.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Remove(IAxis axis) => Axes.Remove(axis);

    /// <summary>Removes plottables whose runtime type exactly matches the specified type.</summary>
    /// <param name="plotType">The exact runtime type to remove.</param>
    public void Remove(Type plotType)
    {
        lock (_sync)
        {
            for (int index = PlottableList.Count - 1; index >= 0; index--)
            {
                if (PlottableList[index].GetType() == plotType)
                {
                    PlottableList.RemoveAt(index);
                }
            }
        }
    }

    /// <summary>Removes plottables of the specified type that satisfy a predicate.</summary>
    /// <typeparam name="T">The plottable type to examine.</typeparam>
    /// <param name="predicate">Returns <see langword="true"/> for each plottable to remove.</param>
    public void Remove<T>(Func<T, bool> predicate)
        where T : IPlottable
    {
        List<T> toRemove = [];
        lock (_sync)
        {
            foreach (var plottable in PlottableList)
            {
                if (plottable is T typedPlottable && predicate(typedPlottable))
                {
                    toRemove.Add(typedPlottable);
                }
            }

            foreach (var plottable in toRemove)
            {
                _ = PlottableList.Remove(plottable);
            }
        }
    }

    /// <summary>Moves the specified plottable to the top of the rendering order.</summary>
    /// <param name="plottable">The plottable to move.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MoveToTop(IPlottable plottable) => MoveToFront(plottable);

    /// <summary>Moves the specified plottable to the bottom of the rendering order.</summary>
    /// <param name="plottable">The plottable to move.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MoveToBottom(IPlottable plottable) => MoveToBack(plottable);

    /// <summary>Moves the specified plottable to the end of the list so it renders last.</summary>
    /// <param name="plottable">The plottable to move.</param>
    public void MoveToFront(IPlottable plottable)
    {
        lock (_sync)
        {
            var index = PlottableList.IndexOf(plottable);
            if (index < 0)
            {
                return;
            }

            PlottableList.RemoveAt(index);
            PlottableList.Add(plottable);
        }
    }

    /// <summary>Moves the specified plottable to the start of the list so it renders first.</summary>
    /// <param name="plottable">The plottable to move.</param>
    public void MoveToBack(IPlottable plottable)
    {
        lock (_sync)
        {
            var index = PlottableList.IndexOf(plottable);
            if (index < 0)
            {
                return;
            }

            PlottableList.RemoveAt(index);
            PlottableList.Insert(0, plottable);
        }
    }

    /// <summary>Disable visibility for all axes and grids.</summary>
    public void HideAxesAndGrid()
    {
        Axes.Frameless();
        HideGrid();
    }

    /// <summary>Enable visibility for all axes and grids.</summary>
    public void ShowAxesAndGrid()
    {
        Axes.Frameless(false);
        ShowGrid();
    }

    /// <summary>Disable visibility for all grids.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void HideGrid() => Axes.AllGrids.ForEach(static x => x.IsVisible = false);

    /// <summary>Enable visibility for all grids.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowGrid() => Axes.AllGrids.ForEach(static x => x.IsVisible = true);

    /// <summary>Shows the legend without changing its current placement.</summary>
    /// <returns>The legend for further configuration.</returns>
    public Legend ShowLegend()
    {
        Legend.IsVisible = true;
        return Legend;
    }

    /// <summary>Shows the legend at the specified alignment.</summary>
    /// <param name="alignment">The legend's alignment within the data area.</param>
    /// <returns>The legend for further configuration.</returns>
    public Legend ShowLegend(Alignment alignment)
    {
        Legend.IsVisible = true;
        Legend.Alignment = alignment;
        return Legend;
    }

    /// <summary>Shows the legend with the specified alignment and orientation.</summary>
    /// <param name="alignment">The legend's alignment within the data area.</param>
    /// <param name="orientation">The direction in which legend items are arranged.</param>
    /// <returns>The legend for further configuration.</returns>
    public Legend ShowLegend(Alignment alignment, Orientation orientation)
    {
        Legend.IsVisible = true;
        Legend.Alignment = alignment;
        Legend.Orientation = orientation;
        return Legend;
    }

    /// <summary>Shows the legend with the specified manual items.</summary>
    /// <param name="items">The items to display in the legend.</param>
    /// <returns>The legend for further configuration.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Legend ShowLegend(IEnumerable<LegendItem> items) =>
        ShowLegend(items, Alignment.LowerRight);

    /// <summary>Shows the legend with the specified manual items.</summary>
    /// <param name="items">The items to display in the legend.</param>
    /// <param name="location">The alignment of the legend within the data area.</param>
    /// <returns>The legend for further configuration.</returns>
    public Legend ShowLegend(IEnumerable<LegendItem> items, Alignment location)
    {
        _ = ShowLegend(location);

        // The entries are read before the list is cleared, because they may be that very list.
        LegendItem[] shown = [.. items];
        Legend.ManualItems.Clear();
        Legend.ManualItems.AddRange(shown);
        return Legend;
    }

    /// <summary>
    /// Hide the default legend (inside the data area) and create a new legend panel
    /// placed on the edge of the figure outside the data area.
    /// </summary>
    /// <param name="edge">The figure edge on which to place the legend panel.</param>
    /// <returns>The added legend panel.</returns>
    public Panels.LegendPanel ShowLegend(Edge edge)
    {
        _ = HideLegend();

        Legend.Orientation = edge.IsVertical()
            ? Orientation.Vertical
            : Orientation.Horizontal;

        Panels.LegendPanel legendPanel = new(Legend) { Edge = edge, Alignment = Alignment.MiddleCenter, };

        Axes.AddPanel(legendPanel);

        return legendPanel;
    }

    /// <summary>Hides the legend.</summary>
    /// <returns>The legend for further configuration.</returns>
    public Legend HideLegend()
    {
        Legend.IsVisible = false;
        return Legend;
    }

    /// <summary>Removes all plottables from the plot.</summary>
    public void Clear()
    {
        lock (_sync)
        {
            PlottableList.Clear();
        }
    }

    /// <summary>Sets the title text and makes the title visible.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Title() =>
        Title(null, null);

    /// <summary>Sets the title text and makes the title visible.</summary>
    /// <param name="text">The new title, or <see langword="null"/> to keep the current text.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Title(string? text) =>
        Title(text, null);

    /// <summary>Sets the title text and makes the title visible.</summary>
    /// <param name="text">The new title, or <see langword="null"/> to keep the current text.</param>
    /// <param name="size">The title font size, or <see langword="null"/> to keep the current size.</param>
    public void Title(string? text, float? size)
    {
        Axes.Title.Label.Text = text ?? Axes.Title.Label.Text;
        Axes.Title.IsVisible = true;
        if (!size.HasValue)
        {
            return;
        }

        Axes.Title.Label.FontSize = size.Value;
    }

    /// <summary>Shows or hides the plot title.</summary>
    /// <param name="show"><see langword="true"/> to show the title; otherwise, <see langword="false"/>.</param>
    public void Title(bool show) => Axes.Title.IsVisible = show;

    /// <summary>Sets the bottom-axis label text and optionally its font size.</summary>
    /// <param name="label">The label text.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void XLabel(string label) =>
        XLabel(label, null);

    /// <summary>Sets the bottom-axis label text and optionally its font size.</summary>
    /// <param name="label">The label text.</param>
    /// <param name="size">The font size, or <see langword="null"/> to leave it unchanged.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void XLabel(string label, float? size) => SetLabel(Axes.Bottom.Label, label, size);

    /// <summary>Sets the left-axis label text and optionally its font size.</summary>
    /// <param name="label">The label text.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void YLabel(string label) =>
        YLabel(label, null);

    /// <summary>Sets the left-axis label text and optionally its font size.</summary>
    /// <param name="label">The label text.</param>
    /// <param name="size">The font size, or <see langword="null"/> to leave it unchanged.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void YLabel(string label, float? size) => SetLabel(Axes.Left.Label, label, size);

    /// <summary>Creates a snapshot of this plot's style settings.</summary>
    /// <returns>The style settings for this plot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PlotStyle GetStyle() => PlotStyle.FromPlot(this);

    /// <summary>Applies the specified style settings to this plot.</summary>
    /// <param name="style">The settings to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetStyle(IPlotStyle style) => PlotStyleRules.Apply(style, this);

    /// <summary>Copies the style settings from another plot to this plot.</summary>
    /// <param name="otherPlot">The plot whose style settings are copied.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetStyle(Plot otherPlot) => SetStyle(otherPlot.GetStyle());

    /// <summary>Shows or hides diagnostic details for every axis panel.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Developer_ShowAxisDetails() =>
        Developer_ShowAxisDetails(true);

    /// <summary>Shows or hides diagnostic details for every axis panel.</summary>
    /// <param name="enable"><see langword="true"/> to show diagnostic details; otherwise, <see langword="false"/>.</param>
    public void Developer_ShowAxisDetails(bool enable)
    {
        foreach (IPanel panel in Axes.GetAxes())
        {
            panel.ShowDebugInformation = enable;
        }
    }

    /// <summary>Sets the text of a label, and its font size when one is given.</summary>
    /// <param name="style">The style of the label.</param>
    /// <param name="text">The text.</param>
    /// <param name="size">The font size, or <see langword="null"/> to leave it unchanged.</param>
    internal static void SetLabel(LabelStyle style, string text, float? size)
    {
        style.Text = text;
        if (size is not { } wanted)
        {
            return;
        }

        style.FontSize = wanted;
    }

    /// <summary>Adds a plottable to the end of the rendering order, without overlapping a drawing in progress.</summary>
    /// <param name="plottable">The plottable to add.</param>
    internal void Attach(IPlottable plottable)
    {
        lock (_sync)
        {
            PlottableList.Add(plottable);
        }
    }

    /// <summary>Adds a plottable to the start of the rendering order, so it is drawn behind the others.</summary>
    /// <param name="plottable">The plottable to add.</param>
    internal void AttachBehind(IPlottable plottable)
    {
        lock (_sync)
        {
            PlottableList.Insert(0, plottable);
        }
    }

    /// <summary>Disposes the managed resources owned by this plot.</summary>
    /// <param name="disposing"><see langword="true"/> to dispose managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        lock (_sync)
        {
            // A background set to null draws nothing, and there is then nothing to release.
            DataBackground?.Dispose();
            FigureBackground?.Dispose();

            foreach (var plottable in PlottableList)
            {
                if (plottable is IDisposable disposablePlottable)
                {
                    disposablePlottable.Dispose();
                }
            }

            PlottableList.Clear();
        }
    }
}
