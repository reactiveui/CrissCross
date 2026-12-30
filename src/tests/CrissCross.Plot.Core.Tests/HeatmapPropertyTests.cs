// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;
using static CrissCross.Plot.Core.Tests.PlottablePlacementCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each heatmap cell is drawn where its value is found, in any direction and by either way of drawing.</summary>
public sealed partial class HeatmapPropertyTests
{
    /// <summary>The most rows or columns.</summary>
    private const int MaximumCells = 5;

    /// <summary>The largest coordinate.</summary>
    private const int Maximum = 20;

    /// <summary>The side of a drawing.</summary>
    private const int Size = 100;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Halves a length.</summary>
    private const double Half = 0.5;

    /// <summary>Half of the strongest alpha.</summary>
    private const byte HalfAlpha = 128;

    /// <summary>Makes a line of cells: its start, its end and the number of cells.</summary>
    private static readonly Gen<Drawn<int, int, int>> _lines =
        from start in Gen.Int[-Maximum, Maximum]
        from length in Gen.Int[1, Maximum]
        from reversed in Gen.Bool
        from count in Gen.Int[1, MaximumCells]
        select reversed ? Drawn.Of(start + length, start, count) : Drawn.Of(start, start + length, count);

    /// <summary>Makes heatmaps: both lines of cells, the alignment, two flips and whether each axis is reversed.</summary>
    private static readonly Gen<Drawn<Drawn<int, int, int>, Drawn<int, int, int>, Alignment, Drawn<bool, bool, bool, bool>>> _heatmaps =
        Gen.Select(_lines, _lines, Gen.Enum<Alignment>(), Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), Drawn.Of);

    /// <summary>Checks the edges and the positions of a line of cells undo each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EdgesAndPositions_UndoEachOther()
    {
        var checks = PropertyCheck.Holds(_lines, static line =>
        {
            var positions = Heatmap.GetCellPositions(line.First, line.Second, line.Third);
            var edges = Heatmap.GetEdges(positions.Value1, positions.Value2, line.Third);
            return IsNear(edges.Value1, line.First) && IsNear(edges.Value2, line.Second);
        });

        await Assert.That(checks).IsGreaterThan(0);
        CoordinateRange oneUnit = new(1D, 1D + 1);
        await Assert.That(Heatmap.GetEdges(1, 1, 1)).IsEqualTo(oneUnit);
    }

    /// <summary>Checks a rectangle or cell size that is set can be read back, and one size does not change the other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sizes_ReadBackAsTheyWereSet()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_heatmaps, Gen.Int[1, Maximum], Drawn.Of), static input =>
        {
            var (setup, size) = input;
            var heatmap = Create(setup);
            var area = heatmap.Rectangle!.Value;
            var width = heatmap.CellWidth;
            var height = heatmap.CellHeight;
            if (!IsNear(area.Left, setup.First.First) || !IsNear(area.Right, setup.First.Second) || !IsNear(area.Bottom, setup.Second.First) || !IsNear(area.Top, setup.Second.Second))
            {
                return false;
            }

            heatmap.CellWidth = size;
            var isWidthOnly = IsNear(heatmap.CellWidth, size) && IsNear(heatmap.CellHeight, height);
            heatmap.CellHeight = size;
            heatmap.CellWidth = width;
            return isWidthOnly && IsNear(heatmap.CellHeight, size) && IsNear(heatmap.CellWidth, width);
        });

        await Assert.That(checks).IsGreaterThan(0);
        Heatmap plain = new(CreateGrid(1 + 1, 1)) { CellWidth = Maximum };
        await Assert.That(IsNear(plain.CellWidth, Maximum) && IsNear(plain.CellHeight, 1)).IsTrue();
        plain.Rectangle = null;
        await Assert.That(plain.Rectangle).IsNull();
        plain.CellHeight = Maximum;
        await Assert.That(IsNear(plain.CellHeight, Maximum) && IsNear(plain.CellWidth, 1)).IsTrue();
    }

    /// <summary>Checks the color drawn at the middle of each cell is the color of the value found there, for both ways of drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Cells_AreDrawnWhereTheirValuesAreFound()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_heatmaps, static setup =>
        {
            using var plot = new Plot();
            plot.HideAxesAndGrid();
            var heatmap = Create(setup);
            plot.PlottableList.Add(heatmap);
            var area = heatmap.GetAlignedExtent();
            var left = Math.Min(area.Left, area.Right);
            var right = Math.Max(area.Left, area.Right);
            var bottom = Math.Min(area.Bottom, area.Top);
            var top = Math.Max(area.Bottom, area.Top);
            plot.Axes.SetLimits(
                setup.Fourth.Third ? right : left,
                setup.Fourth.Third ? left : right,
                setup.Fourth.Fourth ? top : bottom,
                setup.Fourth.Fourth ? bottom : top);
            var isRight = DrawsEveryCell(plot, heatmap, new(left, right, bottom, top));
            heatmap.RenderStrategy = new Heatmap.RenderStrategies.Rectangles();
            return isRight && DrawsEveryCell(plot, heatmap, new(left, right, bottom, top));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every corner has the value of the corner cell, and nothing is found outside.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Corners_HaveTheirCellValues()
    {
        Heatmap heatmap = new(CreateGrid(MaximumCells, MaximumCells)) { Extent = new(0, Maximum, 0, Maximum) };
        var area = heatmap.GetAlignedExtent();

        await Assert.That(heatmap.GetValue(area.TopLeft)).IsEqualTo(heatmap.Intensities[0, 0]);
        await Assert.That(heatmap.GetValue(area.BottomRight)).IsEqualTo(heatmap.Intensities[MaximumCells - 1, MaximumCells - 1]);
        await Assert.That(double.IsNaN(heatmap.GetValue(area.TopRight.WithDelta(1, 0)))).IsTrue();
        await Assert.That(heatmap.GetAxisLimits()).IsEqualTo(new(area));
    }

    /// <summary>Checks missing and endless values are drawn, and do not count towards the range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValuesThatAreNotReal_AreLeftOutOfTheRange()
    {
        using var plot = new Plot();
        var mixed = plot.Add.Heatmap(new RectangularGrid<double>([[double.NaN, 1], [double.PositiveInfinity, Maximum]]));
        var missing = plot.Add.Heatmap(new RectangularGrid<double>([[double.NaN]]));
        missing.NaNCellColor = Colors.Red;
        _ = plot.Add.ColorBar(missing);
        plot.PlottableList.Add(new Heatmap(CreateGrid(0, 0)));
        plot.RenderInMemory();

        await Assert.That(mixed.GetRange()).IsEqualTo(new(1, Maximum));
        await Assert.That(missing.GetRange()).IsEqualTo(default);
        missing.ManualRange = new(0, 1);
        await Assert.That(missing.GetRange()).IsEqualTo(new(0, 1));
        await Assert.That(mixed.LegendItems).IsEmpty();
    }

    /// <summary>Checks the transparency settings change what is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Transparency_LetsTheBackgroundShow()
    {
        using var plot = new Plot();
        plot.HideAxesAndGrid();
        Heatmap heatmap = new(CreateGrid(1, 1)) { Smooth = true };
        plot.PlottableList.Add(heatmap);
        plot.Axes.SetLimits(-Half, Half, -Half, Half);
        var solid = GetMiddle(plot);
        heatmap.Opacity = Half;
        var faded = GetMiddle(plot);
        heatmap.Opacity = 1;
        heatmap.AlphaMap = new([[HalfAlpha]]);
        var mapped = GetMiddle(plot);

        await Assert.That(faded).IsNotEqualTo(solid);
        await Assert.That(Math.Abs(mapped.G - faded.G)).IsLessThanOrEqualTo(MaximumCells);
    }

    /// <summary>Checks a heatmap's placement, range and transparency settings change which cell is where and what is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Heatmap_FollowsItsPlacementAndRange()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Gen.Bool, Drawn.Of), static input =>
        {
            var (left, width, shapes) = input;
            using var plot = new Plot();
            RectangularGrid<double> values = new([[0, 1], [PlottableMemberCases.Two, width + PlottableMemberCases.Two]]);
            var heatmap = plot.Add.Heatmap(values);
            var ranged = PlottableMemberCases.Near(heatmap.DataRange.Min, 0) && PlottableMemberCases.Near(heatmap.DataRange.Max, width + PlottableMemberCases.Two) && heatmap.ManualRange is null;
            plot.Axes.AddPanel(new Panels.ColorBar(heatmap));
            var firstPicture = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size).GetImageBytes();
            ranged &= firstPicture.AsSpan().SequenceEqual(plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size).GetImageBytes());
            CoordinateRect area = new(left, left + width, left, left + width);
            heatmap.Position = area;
            var placed = heatmap.Extent.Equals(area) && heatmap.Position.Equals(area);
            var index = heatmap.GetIndexes(new(left + (width / (double)PlottableMemberCases.Few), left + (width / (double)PlottableMemberCases.Few)));
            heatmap.ManualRange = new(0, 1);
            heatmap.AlphaMap = new([[byte.MaxValue, byte.MaxValue], [byte.MaxValue, byte.MaxValue]]);
            heatmap.Intensities[0, 0] = width + PlottableMemberCases.Few;
            heatmap.Update();
            heatmap.RenderStrategy = shapes ? new Heatmap.RenderStrategies.Rectangles() : new Heatmap.RenderStrategies.Bitmap();

            // The view keeps its first limits, so it is moved to where the map now is.
            plot.Axes.AutoScale();
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            var strategy = heatmap.RenderStrategy;
            var drawn = PlottableMemberCases.Paints(plot, pack => strategy.Render(pack, heatmap))
                && PlottableMemberCases.Paints(plot, pack => new Heatmap.RenderStrategies.Bitmap().Render(pack, heatmap))
                && PlottableMemberCases.Paints(plot, pack => new Heatmap.RenderStrategies.Rectangles().Render(pack, heatmap));
            return ranged && placed && index.X == 0 && index.Y == 1 && drawn
                && heatmap.ManualRange is { } manual && PlottableMemberCases.Near(manual.Max, 1) && heatmap.AlphaMap is not null
                && PlottableMemberCases.Near(heatmap.DataRange.Max, width + PlottableMemberCases.Few);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks flipping a heat map moves a cell to the mirrored place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Heatmap_FlipsMirrorItsCells()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, 1], Gen.Int[0, 1], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (row, column, acrossFlipped, upFlipped) = input;
            double[][] values = [[1, 1], [1, 1]];
            values[row][column] = 0;
            using var plot = Picture.Blank();
            var map = plot.Add.Heatmap(new RectangularGrid<double>(values));
            map.Colormap = new Colormaps.Grayscale();
            map.Extent = new CoordinateRect(-Cell - Cell, Cell + Cell, -Cell - Cell, Cell + Cell);
            map.FlipHorizontally = acrossFlipped;
            map.FlipVertically = upFlipped;

            // The first row is at the top and the first column at the left until flipped.
            var x = (column == 0) ^ acrossFlipped ? -Cell : Cell;
            var y = (row == 0) ^ upFlipped ? Cell : -Cell;
            var picture = Picture.Of(plot);
            return picture.Shows(x, y, Colors.Black) && !picture.Shows(-x, y, Colors.Black) && !picture.Shows(x, -y, Colors.Black);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a heat map is drawn by its render strategy, with itself, on each render.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Heatmap_IRenderStrategy_DrawsTheMapEachRender()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, 4], static renders =>
        {
            using var plot = Picture.Blank();
            var map = plot.Add.Heatmap(new RectangularGrid<double>([[0, 1]]));
            PlottableSettingDrawingCases.Counting strategy = new();
            map.RenderStrategy = strategy;
            var drawn = true;
            for (var index = 0; index < renders; index++)
            {
                var before = strategy.Calls;
                _ = Picture.Of(plot);
                drawn &= strategy.Calls > before;
            }

            return drawn && ReferenceEquals(strategy.Last, map);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an opacity stays between clear and solid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeatmapOpacity_StaysAShare()
    {
        using var plot = new Plot();
        var heatmap = plot.Add.Heatmap(new RectangularGrid<double>([[1, PlottableSettingsCases.Maximum]]));

        var checks = PropertyCheck.Holds(Gen.Double[-PlottableSettingsCases.Maximum, PlottableSettingsCases.Maximum], opacity =>
        {
            heatmap.Opacity = opacity;
            return Math.Abs(heatmap.Opacity - Math.Clamp(opacity, 0, 1)) < PlottableSettingsCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a heatmap.</summary>
    /// <param name="setup">The cells, alignment and flips.</param>
    /// <returns>The heatmap.</returns>
    private static Heatmap Create(in Drawn<Drawn<int, int, int>, Drawn<int, int, int>, Alignment, Drawn<bool, bool, bool, bool>> setup) =>
        new(CreateGrid(setup.Second.Third, setup.First.Third))
        {
            CellAlignment = setup.Third,
            FlipColumns = setup.Fourth.First,
            FlipRows = setup.Fourth.Second,
            Rectangle = new(setup.First.First, setup.First.Second, setup.Second.First, setup.Second.Second),
        };

    /// <summary>Makes a grid where every value is different.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<double> CreateGrid(int rows, int columns)
    {
        RectangularGrid<double> grid = new(rows, columns);
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                grid[row, column] = (row * columns) + column;
            }
        }

        return grid;
    }

    /// <summary>Checks the middle of every cell has the color of the value found there.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="heatmap">The heatmap, which fills the plot.</param>
    /// <param name="area">The area of the heatmap.</param>
    /// <returns>Whether every cell is right.</returns>
    private static bool DrawsEveryCell(Plot plot, Heatmap heatmap, in CoordinateRect area)
    {
        using var image = plot.GetImage(Size, Size);
        var pixels = image.GetArrayRGB();
        var width = area.Width / heatmap.Intensities.GetLength(1);
        var height = area.Height / heatmap.Intensities.GetLength(0);
        for (int row = 0; row < heatmap.Intensities.GetLength(0); row++)
        {
            for (int column = 0; column < heatmap.Intensities.GetLength(1); column++)
            {
                Coordinates middle = new(area.Left + ((column + Half) * width), area.Bottom + ((row + Half) * height));
                var pixel = heatmap.Axes.GetPixel(middle);
                var expected = heatmap.Colormap.GetColor(heatmap.GetValue(middle), heatmap.GetRange());
                if (pixels[(int)pixel.Y, (int)pixel.X] != expected)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Gets the color in the middle of a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The color.</returns>
    private static Color GetMiddle(Plot plot)
    {
        using var image = plot.GetImage(Size, Size);
        return image.GetArrayRGB()[(int)(Size * Half), (int)(Size * Half)];
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The first number.</param>
    /// <param name="expected">The second number.</param>
    /// <returns>Whether they are the same.</returns>
    private static bool IsNear(double actual, double expected) => Math.Abs(actual - expected) <= Tolerance;
}
