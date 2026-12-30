// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Displays a two-dimensional array of values as a color-mapped heatmap.</summary>
/// <param name="intensities">The intensity values to display.</param>
[System.Diagnostics.DebuggerDisplay("Heatmap: {Intensities}")]

public class Heatmap(RectangularGrid<double> intensities) : IPlottable, IHasColorAxis
{
    /// <summary>What was worked out from the values.</summary>
    private HeatmapState _state = new(null!, null, GetDataRange(intensities));

    /// <summary>Defines a strategy for rendering heatmap data.</summary>
    public interface IRenderStrategy
    {
        /// <summary>Renders the supplied heatmap.</summary>
        /// <param name="rp">The render pack containing the canvas and paint.</param>
        /// <param name="hm">The heatmap to render.</param>
        void Render(RenderPack rp, Heatmap hm);
    }

    /// <summary>Gets the data values displayed by the heatmap. Call <see cref="Update"/> after editing the array.</summary>
    public RectangularGrid<double> Intensities { get; } = intensities;

    /// <summary>Gets or sets whether this plottable is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position and render this heatmap.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets the colormap used to convert intensity values to colors.</summary>
    public IColormap Colormap
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    } = new Colormaps.Viridis();

    /// <summary>Gets or sets the width of one heatmap cell in coordinate units.</summary>
    public double CellWidth
    {
        get => GetExtentOrDefault().Width / Intensities.GetLength(1);
        set
        {
            var across = GetSizedPositions(GetExtentOrDefault().Left, value, Intensities.GetLength(1));
            var up = GetVerticalPositions();
            Extent = new(across.Value1, across.Value2, up.Value1, up.Value2);
        }
    }

    /// <summary>Gets or sets the alignment of each cell relative to its data coordinate.</summary>
    /// <remarks>An upper-right alignment places the cell to the lower-left of its coordinate.</remarks>
    public Alignment CellAlignment
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    } = Alignment.MiddleCenter;

    /// <summary>Gets or sets the coordinate extent used to position heatmap cell centers.</summary>
    public CoordinateRect? Extent
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    }

    /// <summary>Gets or sets gets the aligned bounds when an extent is set, or sets the bounds from which the cell-center extent is calculated.</summary>
    public CoordinateRect? Rectangle
    {
        get => Extent is null ? null : GetAlignedExtent();
        set
        {
            if (value is null)
            {
                Extent = null;
                return;
            }

            var rect = value.Value;
            var columns = Intensities.GetLength(1);
            var rows = Intensities.GetLength(0);
            var offsetX = Math.Abs(rect.Width / columns) * CellAlignment.HorizontalFraction();
            var offsetY = Math.Abs(rect.Height / rows) * CellAlignment.VerticalFraction();
            var across = GetCellPositions(rect.Left + offsetX, rect.Right + offsetX, columns);
            var up = GetCellPositions(rect.Bottom + offsetY, rect.Top + offsetY, rows);
            Extent = new(across.Value1, across.Value2, up.Value1, up.Value2);
        }
    }

    /// <summary>Gets or sets the axis boundaries of the heatmap data.</summary>
    /// <remarks>The rendered heatmap area extends one cell beyond this rectangle.</remarks>
    public CoordinateRect? Position { get => Extent; set => Extent = value; }

    /// <summary>Gets or sets whether the rows are flipped vertically.</summary>
    public bool FlipVertically
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    }

    /// <summary>Gets or sets whether the columns are flipped horizontally.</summary>
    public bool FlipHorizontally
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    }

    /// <summary>Gets or sets whether the columns are flipped horizontally.</summary>
    public bool FlipColumns { get => FlipHorizontally; set => FlipHorizontally = value; }

    /// <summary>Gets or sets whether the rows are flipped vertically.</summary>
    public bool FlipRows { get => FlipVertically; set => FlipVertically = value; }

    /// <summary>Gets or sets whether the rendered image is interpolated for a smooth appearance.</summary>
    /// <remarks>When false, cells retain sharp edges.</remarks>
    public bool Smooth
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    }

    /// <summary>Gets or sets the color used to fill cells containing NaN.</summary>
    public Color NaNCellColor
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    } = Colors.Transparent;

    /// <summary>Gets or sets the transparency of each heatmap cell when specified.</summary>
    /// <remarks>Alpha values range from 0 (transparent) through 255 (opaque).</remarks>
    public RectangularGrid<byte>? AlphaMap
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    }

    /// <summary>Gets or sets the opacity of the entire heatmap from 0 (transparent) to 1 (opaque).</summary>
    public double Opacity
    {
        get => field;
        set
        {
            field = NumericConversion.Clamp(value, 0, 1);
            Update();
        }
    } = 1;

    /// <summary>Gets or sets the strategy used to render heatmap values.</summary>
    public IRenderStrategy RenderStrategy { get; set; } = new RenderStrategies.Bitmap();

    /// <summary>Gets the range of values spanned by the data when the heatmap was created or last updated.</summary>
    public Range DataRange => _state.DataRange;

    /// <summary>Gets or sets the range spanned by the colormap, or null to use the data range.</summary>
    public Range? ManualRange
    {
        get => field;
        set
        {
            field = value;
            Update();
        }
    }

    /// <summary>Gets the legend items associated with this heatmap.</summary>
    public IEnumerable<LegendItem> LegendItems => [];

    /// <summary>Gets or sets the height of one heatmap cell in coordinate units.</summary>
    public double CellHeight
    {
        get => GetExtentOrDefault().Height / Intensities.GetLength(0);
        set
        {
            var up = GetSizedPositions(GetExtentOrDefault().Bottom, value, Intensities.GetLength(0));
            var across = GetHorizontalPositions();
            Extent = new(across.Value1, across.Value2, up.Value1, up.Value2);
        }
    }

    /// <summary>Gets the value range used to map intensity values to colors.</summary>
    /// <returns>The manual range when set, otherwise the most recently calculated data range.</returns>
    public Range GetRange() => ManualRange ?? DataRange;

    /// <summary>Gets the actual extent of the heatmap after cell alignment has been applied.</summary>
    /// <returns>The aligned extent in data coordinates.</returns>
    public CoordinateRect GetAlignedExtent()
    {
        var horizontalOffset = Math.Abs(CellWidth) * CellAlignment.HorizontalFraction();
        var verticalOffset = Math.Abs(CellHeight) * CellAlignment.VerticalFraction();
        Coordinates cellOffset = new(-horizontalOffset, -verticalOffset);
        return GetExtentOrDefault().WithTranslation(cellOffset);
    }

    /// <summary>Regenerates the image using the current settings and data in <see cref="Intensities"/>.</summary>
    public void Update()
    {
        var range = GetDataRange(Intensities);
        _state = _state with { DataRange = range };
        var colors = GetArgbValues();
        _state.Bitmap?.Dispose();
        _state = _state with { CellColors = colors, Bitmap = null };
    }

    /// <summary>Gets the indexes of the cell beneath the specified coordinate.</summary>
    /// <param name="coordinates">The coordinate to locate in the heatmap.</param>
    /// <returns>The column and row indexes of the corresponding cell.</returns>
    public CellIndex GetIndexes(Coordinates coordinates)
    {
        var rect = GetAlignedExtent();
        var column = (int)Math.Floor((coordinates.X - Math.Min(rect.Left, rect.Right)) / Math.Abs(CellWidth));
        var row = (int)Math.Floor((Math.Max(rect.Top, rect.Bottom) - coordinates.Y) / Math.Abs(CellHeight));
        return new(
            FlipHorizontally ^ rect.IsInvertedX ? Intensities.GetLength(1) - 1 - column : column,
            FlipVertically ^ rect.IsInvertedY ? Intensities.GetLength(0) - 1 - row : row);
    }

    /// <summary>Gets the axis limits occupied by the heatmap.</summary>
    /// <returns>The axis limits of the aligned heatmap extent.</returns>
    public AxisLimits GetAxisLimits() => new(GetAlignedExtent());

    /// <summary>Gets the value beneath a coordinate, or NaN if the coordinate is outside the heatmap.</summary>
    /// <param name="coordinates">The coordinate to query.</param>
    /// <returns>The intensity at the corresponding cell, or NaN when outside the heatmap.</returns>
    public double GetValue(Coordinates coordinates)
    {
        var rect = GetAlignedExtent();

        if (!rect.Contains(coordinates))
        {
            return double.NaN;
        }

        var cell = GetIndexes(coordinates);

        // A coordinate on the far edge belongs to the last cell.
        return Intensities[
            NumericConversion.Clamp(cell.Y, 0, Intensities.GetLength(0) - 1),
            NumericConversion.Clamp(cell.X, 0, Intensities.GetLength(1) - 1)];
    }

    /// <summary>Renders the heatmap using its configured render strategy.</summary>
    /// <param name="rp">The render pack containing the canvas and paint.</param>
    public virtual void Render(RenderPack rp)
    {
        if (Intensities.Length == 0)
        {
            return;
        }

        if (_state.CellColors is null)
        {
            // Updating is required before rendering to update colors, generate bitmap, etc.
            // If not called manually before the first render it gets called automatically.
            Update();
        }

        RenderStrategy.Render(rp, this);
    }

    /// <summary>Gets the outer edges of a line of cells.</summary>
    /// <param name="first">The position of the first cell.</param>
    /// <param name="last">The position of the last cell, which is smaller than the first when the line is reversed.</param>
    /// <param name="count">The number of cells. A single cell uses the two positions as its edges, or is one unit long when they are the same.</param>
    /// <returns>The two edges, in the same direction.</returns>
    internal static CoordinateRange GetEdges(double first, double last, int count)
    {
        if (count <= 1)
        {
            return new(first, Math.Abs(last - first) > 0 ? last : first + 1);
        }

        // The cells need one more length than the distance between the first and last positions.
        var length = (last - first) / (count - 1);
        return first > last ? new(first - length, last) : new(first, last + length);
    }

    /// <summary>Gets the positions of the first and last cells from the edges of a line of cells. This undoes <see cref="GetEdges"/>.</summary>
    /// <param name="start">The first edge.</param>
    /// <param name="end">The last edge, which is smaller than the first when the line is reversed.</param>
    /// <param name="count">The number of cells.</param>
    /// <returns>The two positions, in the same direction.</returns>
    internal static CoordinateRange GetCellPositions(double start, double end, int count)
    {
        if (count <= 1)
        {
            return new(start, end);
        }

        var length = (end - start) / count;
        return start > end ? new(start + length, end) : new(start, end - length);
    }

    /// <summary>Gets the positions of the first and last cells of a line of cells of one size.</summary>
    /// <param name="start">The first edge.</param>
    /// <param name="size">The length of one cell.</param>
    /// <param name="count">The number of cells.</param>
    /// <returns>The two positions.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static CoordinateRange GetSizedPositions(double start, double size, int count) =>
        GetCellPositions(start, start + (size * count), count);

    /// <summary>Gets the range of the values that are real numbers.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The range, or zero to zero when there is no real number.</returns>
    internal static Range GetDataRange(RectangularGrid<double> values)
    {
        var minimum = double.PositiveInfinity;
        var maximum = double.NegativeInfinity;
        for (int row = 0; row < values.GetLength(0); row++)
        {
            for (int column = 0; column < values.GetLength(1); column++)
            {
                var value = values[row, column];
                if (!NumericConversion.IsReal(value))
                {
                    continue;
                }

                minimum = Math.Min(minimum, value);
                maximum = Math.Max(maximum, value);
            }
        }

        return minimum <= maximum ? new(minimum, maximum) : default;
    }

    /// <summary>Gets the horizontal positions of the first and last columns.</summary>
    /// <returns>The two positions.</returns>
    private CoordinateRange GetHorizontalPositions() => Extent is { } extent
        ? new(extent.Left, extent.Right)
        : GetCellPositions(0, Intensities.GetLength(1), Intensities.GetLength(1));

    /// <summary>Gets the vertical positions of the bottom and top rows.</summary>
    /// <returns>The two positions.</returns>
    private CoordinateRange GetVerticalPositions() => Extent is { } extent
        ? new(extent.Bottom, extent.Top)
        : GetCellPositions(0, Intensities.GetLength(0), Intensities.GetLength(0));

    /// <summary>Gets the area of every cell before alignment. Cells are one unit in size when no extent is specified.</summary>
    /// <returns>The area.</returns>
    private CoordinateRect GetExtentOrDefault()
    {
        var columns = GetHorizontalPositions();
        var rows = GetVerticalPositions();
        var across = GetEdges(columns.Value1, columns.Value2, Intensities.GetLength(1));
        var up = GetEdges(rows.Value1, rows.Value2, Intensities.GetLength(0));
        return new(across.Value1, across.Value2, up.Value1, up.Value2);
    }

    /// <summary>Gets the heatmap cell colors as ARGB values in bitmap order.</summary>
    /// <returns>The color value for each heatmap cell.</returns>
    private uint[] GetArgbValues()
    {
        var range = GetRange();
        var argb = new uint[Intensities.Length];

        // The XOR disables flipping when the flip property and the extent are inverted.
        var rect = GetExtentOrDefault();
        var flipY = FlipVertically ^ rect.IsInvertedY;
        var flipX = FlipHorizontally ^ rect.IsInvertedX;
        var height = Intensities.GetLength(0);
        var width = Intensities.GetLength(1);

        for (int rowIndex = 0; rowIndex < height; rowIndex++)
        {
            var destinationRowIndex = flipY ? height - 1 - rowIndex : rowIndex;
            for (int columnIndex = 0; columnIndex < width; columnIndex++)
            {
                var sourceColumnIndex = flipX ? width - 1 - columnIndex : columnIndex;
                var destinationIndex = (destinationRowIndex * width) + columnIndex;
                argb[destinationIndex] = GetCellArgb(rowIndex, sourceColumnIndex, range);
            }
        }

        return argb;
    }

    /// <summary>Gets the ARGB color for one heatmap cell.</summary>
    /// <param name="rowIndex">The source row index.</param>
    /// <param name="columnIndex">The source column index.</param>
    /// <param name="range">The intensity range used by the colormap.</param>
    /// <returns>The cell color, including alpha-map and opacity settings.</returns>
    private uint GetCellArgb(int rowIndex, int columnIndex, Range range)
    {
        var intensity = Intensities[rowIndex, columnIndex];
        if (double.IsNaN(intensity))
        {
            return NaNCellColor.ARGB;
        }

        var cellColor = Colormap.GetColor(intensity, range);
        if (AlphaMap is not null)
        {
            cellColor = cellColor.WithAlpha(AlphaMap[rowIndex, columnIndex]);
        }

        if (BitConverter.DoubleToInt64Bits(Opacity) != BitConverter.DoubleToInt64Bits(1D))
        {
            cellColor = cellColor.WithAlpha((byte)(cellColor.Alpha * Opacity));
        }

        return cellColor.ARGB;
    }

    /// <summary>Provides built-in heatmap rendering strategies.</summary>
    public static class RenderStrategies
    {
        /// <summary>Renders the heatmap as a bitmap, allowing interpolation when smoothing is enabled.</summary>
        public class Bitmap() : IRenderStrategy
        {
            /// <inheritdoc/>
            public void Render(RenderPack rp, Heatmap hm)
            {
                var bitmap = hm._state.Bitmap;
                if (bitmap is null)
                {
                    bitmap = Drawing.BitmapFromArgbs(hm._state.CellColors, hm.Intensities.GetLength(1), hm.Intensities.GetLength(0));
                    hm._state = hm._state with { Bitmap = bitmap };
                }

                // disable anti-aliasing for crisp edges
                rp.Paint.IsAntialias = hm.Smooth;

                // filter controls resize anti-aliasing
                rp.Paint.SetResizeFilter(hm.Smooth ? ResizeFilter.Bicubic : ResizeFilter.NearestNeighbor);

                var rect = hm.Axes.GetPixelRect(hm.GetAlignedExtent());

                // The bitmap is drawn for axes that rise to the right and upwards, so a reversed axis needs its mirror image.
                rp.CanvasState.Save();
                rp.Canvas.Scale(
                    hm.Axes.XAxis.IsInverted() ? -1 : 1,
                    hm.Axes.YAxis.IsInverted() ? -1 : 1,
                    rect.HorizontalCenter,
                    rect.VerticalCenter);
                Drawing.DrawImage(rp.Canvas, bitmap, rect, rp.Paint);
                rp.CanvasState.Restore();
            }
        }

        /// <summary>
        /// Render cells as a distinct rectangles instead of pixels on a single bitmap.
        /// This is very inefficient, but may be required for some platforms (like SVG)
        /// where low-pixel bitmaps are rendered with smoothing by default.
        /// </summary>
        [System.Diagnostics.DebuggerDisplay("Rectangles: {_fillStyle}")]
        public class Rectangles : IRenderStrategy
        {
            /// <summary>The reusable fill style used to draw each cell.</summary>
            private readonly FillStyle _fillStyle = new() { AntiAlias = false };

            /// <inheritdoc/>
            public void Render(RenderPack rp, Heatmap hm)
            {
                var rect = hm.GetAlignedExtent();
                var left = Math.Min(rect.Left, rect.Right);
                var top = Math.Max(rect.Bottom, rect.Top);
                var cellWidth = Math.Abs(hm.CellWidth);
                var cellHeight = Math.Abs(hm.CellHeight);
                var height = hm.Intensities.GetLength(0);
                var width = hm.Intensities.GetLength(1);
                for (int h = 0; h < height; h++)
                {
                    var cellTop = top - (h * cellHeight);
                    for (int w = 0; w < width; w++)
                    {
                        var cellLeft = left + (w * cellWidth);
                        var cellRect = hm.Axes.GetPixelRect(new(
                            cellLeft,
                            cellLeft + cellWidth,
                            cellTop - cellHeight,
                            cellTop));
                        _fillStyle.Color = Color.FromARGB(hm._state.CellColors[(h * width) + w]);
                        Drawing.FillRectangle(rp.Canvas, cellRect, rp.Paint, _fillStyle);
                    }
                }
            }
        }
    }
}
