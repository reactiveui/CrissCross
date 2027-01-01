// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Plottables;

/// <summary>Renders a triangulated irregular network and its associated geometric overlays.</summary>
[System.Diagnostics.DebuggerDisplay("TINPlot: {LegendText}")]
public class TINPlot : IPlottable
{
    /// <summary>The data.</summary>
    private TINPlotState _state;

    /// <summary>Initializes a new instance of the <see cref="TINPlot"/> class.</summary>
    /// <param name="coordinates">The three-dimensional points used to create the network.</param>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line.</exception>
    public TINPlot(IEnumerable<Coordinates3d> coordinates) => Update(coordinates);

    /// <summary>Gets or sets the text displayed for this plot in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position and render this network.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend item for this plot.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.Single(this, LegendText, MarkerStyle);

    /// <summary>Gets or sets the contour line interval.</summary>
    public double ContourLineInterval { get; set; } = 0.25;

    /// <summary>Gets or sets the marker style for network points.</summary>
    public MarkerStyle MarkerStyle { get; set; } = new(MarkerShape.FilledCircle, Constants.DefaultMarkerSize, Colors.Red);

    /// <summary>Gets or sets the line style for the network edges.</summary>
    public LineStyle NetworkLineStyle { get; set; } = new(Constants.DefaultLineWidth, Colors.Red);

    /// <summary>Gets or sets the marker style for Voronoi cells.</summary>
    public MarkerStyle VoronoiMarkerStyle { get; set; } = new(MarkerShape.FilledCircle, Constants.DefaultMarkerSize, Colors.Blue);

    /// <summary>Gets or sets the line style for Voronoi cells.</summary>
    public LineStyle VoronoiLineStyle { get; set; } = new(Constants.DefaultLineWidth, Colors.Blue);

    /// <summary>Gets or sets the line style for contour lines.</summary>
    public LineStyle ContourLineStyle { get; set; } = new(Constants.DefaultLineWidth, Colors.Gray, LinePattern.DenselyDashed);

    /// <summary>Gets the axis limits occupied by the triangulated network.</summary>
    /// <returns>The two-dimensional axis limits of the network.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => _state.Network.AxisLimits.AxisLimits2d;

    /// <summary>Replaces the current network points and rebuilds the triangulation.</summary>
    /// <param name="coordinates">The three-dimensional points used to create the network.</param>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line. The plot keeps its old points.</exception>
    public void Update(IEnumerable<Coordinates3d> coordinates) => _state = new(new(coordinates));

    /// <summary>Renders the triangulated network and its overlays.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        DrawNetworkLines(rp, rp.Paint);
        DrawMarkers(rp, rp.Paint);
        DrawVoronoi(rp, rp.Paint);
        DrawContours(rp, rp.Paint);
    }

    /// <summary>Renders the triangulated network edges.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawNetworkLines(RenderPack rp, Paint paint)
    {
        if (!LineStrokePaint.TryApply(rp.Canvas, paint, NetworkLineStyle))
        {
            return;
        }

        _state = TINPlotState.WithEdges(_state);
        foreach (var line in _state.Edges!)
        {
            Drawing.DrawLine(rp.Canvas, paint, Axes.GetPixelLine(line));
        }
    }

    /// <summary>Renders the Voronoi cell outlines and markers.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawVoronoi(RenderPack rp, Paint paint)
    {
        if (!VoronoiLineStyle.CanBeRendered && !PixelDrawing.IsDrawn(VoronoiMarkerStyle))
        {
            return;
        }

        _state = TINPlotState.WithCells(_state);
        foreach (var cell in _state.Cells!)
        {
            using var pixels = RentedPixels.Place(cell.Points, Axes);
            PixelDrawing.DrawMarkers(rp.Canvas, paint, pixels.Pixels, VoronoiMarkerStyle);
            PixelDrawing.DrawLines(rp.Canvas, paint, pixels.Pixels, VoronoiLineStyle);
        }
    }

    /// <summary>Renders the network's input points.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawMarkers(RenderPack rp, Paint paint)
    {
        var points = _state.Network.Points3D;
        using var markers = RentedPixels.Rent(points.Length);
        var markerPixels = markers.Pixels;
        for (var index = 0; index < points.Length; index++)
        {
            markerPixels[index] = Axes.GetPixel(points[index].Coordinates2d());
        }

        PixelDrawing.DrawMarkers(rp.Canvas, paint, markerPixels, MarkerStyle);
    }

    /// <summary>Renders the network's contour lines.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="paint">The paint used for drawing.</param>
    private void DrawContours(RenderPack rp, Paint paint)
    {
        if (!LineStrokePaint.TryApply(rp.Canvas, paint, ContourLineStyle))
        {
            return;
        }

        _state = TINPlotState.WithContours(_state, _state.Network.GetZsByInterval(ContourLineInterval, rp.Plot.ResourceLimits));
        using SKPathBuilder builder = new();
        foreach (var line in _state.Contours!)
        {
            using var pixels = RentedPixels.Place(line.Path.Points, Axes);
            PathStrategies.Straight.AddTo(builder, pixels.Pixels);
        }

        using var path = builder.Detach();
        rp.Canvas.DrawPath(path, paint.SKPaint);
    }

    /// <summary>Contains constants used by triangulated network plots.</summary>
    internal static class Constants
    {
        /// <summary>The default point marker size in pixels.</summary>
        internal const float DefaultMarkerSize = 5;

        /// <summary>The default network line width in pixels.</summary>
        internal const float DefaultLineWidth = 1;
    }
}
