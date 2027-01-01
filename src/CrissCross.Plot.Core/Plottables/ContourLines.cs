// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Plottables;

/// <summary>Creates and renders contour lines from scattered or gridded data.</summary>
[System.Diagnostics.DebuggerDisplay("ContourLines: {IsVisible}")]
public class ContourLines : IPlottable, IHasLine
{
    /// <summary>The number of endpoint-inclusive levels added to the requested contour count.</summary>
    private const int EndpointLevelCount = 2;

    /// <summary>What was worked out from the last data.</summary>
    private ContourLinesState _state = new(AxisLimits.NoLimits, null, [], 0, 0, false);

    /// <summary>Gets or sets the number of contour lines when explicit levels are not supplied.</summary>
    public int ContourLineCount { get; set; } = 10;

    /// <summary>Gets the explicit contour levels, or <see langword="null"/> when levels are calculated automatically.</summary>
    public IReadOnlyList<double>? ContourLineLevels => _state.Levels;

    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to render and measure this plot.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend items for this plot.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.None;

    /// <summary>Gets the contour lines currently displayed.</summary>
    public List<ContourLine> Lines => _state.Lines;

    /// <summary>Gets or sets the line style used to render contours.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1, Color = Colors.Black };

    /// <summary>Gets or sets the label style used for rectangular-grid contour labels.</summary>
    public LabelStyle LabelStyle { get; set; } = new();

    /// <summary>Gets or sets the contour line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the contour line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the contour line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the colormap used to color contours by height.</summary>
    public IColormap? Colormap { get; set; }

    /// <summary>Gets or sets the limits for the levels made on update. <see langword="null"/> follows <see cref="PlotResourceLimits.Default"/>.</summary>
    public PlotResourceLimits? ResourceLimits { get; set; }

    /// <summary>Gets the minimum z-value in the source data.</summary>
    public double MinZ => _state.MinZ;

    /// <summary>Gets the maximum z-value in the source data.</summary>
    public double MaxZ => _state.MaxZ;

    /// <summary>Gets the axis limits occupied by the contour lines.</summary>
    /// <returns>The cached axis limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => _state.Limits;

    /// <summary>Sets the explicit contour levels.</summary>
    /// <param name="levels">The explicit levels, an empty sequence for no contours, or null to calculate levels automatically.</param>
    public void SetContourLineLevels(IEnumerable<double>? levels)
    {
        var copy = levels?.ToArray();
        _state = _state with { Levels = copy };
    }

    /// <summary>Updates contour lines from arbitrarily placed data points.</summary>
    /// <param name="coordinates">The scattered three-dimensional coordinates.</param>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line. The plot keeps its old lines.</exception>
    public void Update(IEnumerable<Coordinates3d> coordinates)
    {
        Triangulation.TriangulatedIrregularNetwork tin = new(coordinates);
        _state = _state with { MinZ = tin.MinZ, MaxZ = tin.MaxZ, RectangularGrid = false };
        var levels = _state.Levels ?? tin.GetZsByCount(ContourLineCount, ResourceLimits);
        Lines.Clear();
        Lines.AddRange(tin.GetContourLines(levels));
        UpdateAxisLimits();
    }

    /// <summary>Updates contour lines from a rectangular grid of coordinates.</summary>
    /// <param name="coordinateGrid">The rectangular grid of three-dimensional coordinates.</param>
    /// <exception cref="InvalidOperationException">Thrown when <c>!hasCoordinates</c>.</exception>
    public void Update(RectangularGrid<Coordinates3d> coordinateGrid)
    {
        var hasCoordinates = false;
        double minZ = 0;
        double maxZ = 0;

        foreach (var coordinate in coordinateGrid)
        {
            if (!hasCoordinates)
            {
                minZ = coordinate.Z;
                maxZ = coordinate.Z;
                hasCoordinates = true;
                continue;
            }

            minZ = Math.Min(minZ, coordinate.Z);
            maxZ = Math.Max(maxZ, coordinate.Z);
        }

        if (!hasCoordinates)
        {
            throw new InvalidOperationException("Sequence contains no elements");
        }

        _state = _state with { MinZ = minZ, MaxZ = maxZ, RectangularGrid = true };
        var levels = _state.Levels ?? GetAutomaticLevels();
        var lines = Triangulation.RectangularGrid.GetContourLines(coordinateGrid, levels);
        _state = _state with { Lines = lines };
        UpdateAxisLimits();
    }

    /// <summary>Renders the current contour lines.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        if (!IsVisible || Lines.Count == 0)
        {
            return;
        }

        if (_state.RectangularGrid && LabelStyle.IsVisible)
        {
            RenderLabeled(rp);
            return;
        }

        using SKPathBuilder builder = new();
        for (int i = 0; i < Lines.Count; i++)
        {
            using (var pixels = RentedPixels.Place(Lines[i].Path.Points, Axes))
            {
                PathStrategies.Straight.AddTo(builder, pixels.Pixels);
            }

            // Lines of one color are drawn together, so each needs no path and no paint of its own.
            if (!IsLastOfColor(i))
            {
                continue;
            }

            UseColorOf(Lines[i]);
            using var path = builder.Detach();
            Drawing.DrawLines(rp.Canvas, rp.Paint, path, LineStyle);
        }
    }

    /// <summary>Draws each line with its height on it.</summary>
    /// <param name="rp">The render context.</param>
    private void RenderLabeled(RenderPack rp)
    {
        for (var i = 0; i < Lines.Count; i++)
        {
            var line = Lines[i];
            UseColorOf(line);
            Drawing.DrawPath(rp.Canvas, rp.Paint, Axes.GetPixelPath(line.Path), LineStyle, line.Z.ToString("0.###"), LabelStyle);
        }
    }

    /// <summary>Checks whether the line after a line can have another color.</summary>
    /// <param name="index">The place of the line.</param>
    /// <returns>Whether it can, or there is no other line.</returns>
    private bool IsLastOfColor(int index) =>
        index == Lines.Count - 1 || (Colormap is not null && !ExactComparison.AreSameValue(Lines[index].Z, Lines[index + 1].Z));

    /// <summary>Gives the line style the color of a height, when there is a color map.</summary>
    /// <param name="line">The line at that height.</param>
    private void UseColorOf(ContourLine line)
    {
        if (Colormap is null)
        {
            return;
        }

        LineStyle.Color = Colormap.GetColor((line.Z - MinZ) / (MaxZ - MinZ));
    }

    /// <summary>Creates contour levels evenly spaced between the data bounds.</summary>
    /// <returns>The automatically generated contour levels.</returns>
    private double[] GetAutomaticLevels()
    {
        var levels = new double[(ContourLineCount + EndpointLevelCount)];
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i] = MinZ + ((MaxZ - MinZ) * i / (ContourLineCount + 1));
        }

        return levels;
    }

    /// <summary>Recalculates the axis limits from the current contour paths.</summary>
    private void UpdateAxisLimits()
    {
        ExpandingAxisLimits limits = new();
        foreach (var line in Lines)
        {
            var points = line.Path.Points;
            for (var index = 0; index < points.Count; index++)
            {
                var point = points[index];
                limits = limits.Including(point);
            }
        }

        _state = _state with { Limits = limits.AxisLimits };
    }
}
