// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Every kind of item, each placed within two units of the middle so that all get the same checks.</summary>
internal static class DrawnItems
{
    /// <summary>The half side of the square an item is placed in.</summary>
    private const double Half = 2;

    /// <summary>The side of a made image, in pixels.</summary>
    private const int ImageSide = 16;

    /// <summary>The points in a zigzag, and the side of a grid.</summary>
    private const int Three = 3;

    /// <summary>A second value.</summary>
    private const double Two = 2;

    /// <summary>A third value.</summary>
    private const double Third = 3;

    /// <summary>The turn of a sector, in degrees.</summary>
    private const double Sector = 250;

    /// <summary>The direction of a phasor, in degrees.</summary>
    private const double Direction = 30;

    /// <summary>The reach of a view close round an item a unit or two across.</summary>
    private const double Close = 1.5;

    /// <summary>The whole view.</summary>
    private static readonly CoordinateRect _everywhere = new(-Picture.Reach, Picture.Reach, -Picture.Reach, Picture.Reach);

    /// <summary>The square an item is placed in.</summary>
    private static readonly CoordinateRect _square = new(-Half, Half, -Half, Half);

    /// <summary>The items.</summary>
    private static readonly Dictionary<string, Item> _items = Create();

    /// <summary>Gets the names of the items.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IEnumerable<string> Names() => _items.Keys;

    /// <summary>Gets an item.</summary>
    /// <param name="name">Its name.</param>
    /// <returns>The item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Item Find(string name) => _items[name];

    /// <summary>Colors every part of an item and sets the width of its lines.</summary>
    /// <param name="item">The item.</param>
    /// <param name="color">The color.</param>
    /// <param name="width">The width.</param>
    private static void Paint(IPlottable item, Color color, float width)
    {
        if (item is IHasLine line)
        {
            line.LineColor = color;
            line.LineWidth = width;
        }

        if (item is IHasFill fill)
        {
            fill.FillColor = color;
        }

        if (item is IHasMarker marker)
        {
            marker.MarkerFillColor = color;
            marker.MarkerLineColor = color;
        }

        if (item is not IHasArrow arrow)
        {
            return;
        }

        arrow.ArrowLineColor = color;
        arrow.ArrowFillColor = color;
        arrow.ArrowLineWidth = width;
    }

    /// <summary>Colors a line style.</summary>
    /// <param name="style">The style.</param>
    /// <param name="color">The color.</param>
    /// <param name="width">The width.</param>
    private static void Style(LineStyle style, Color color, float width)
    {
        style.Color = color;
        style.Width = width;
    }

    /// <summary>Gives an item its own way of being colored.</summary>
    /// <param name="item">The item.</param>
    /// <param name="color">How to color it.</param>
    /// <returns>The item, colored that way.</returns>
    private static Item Colored(Item item, Action<IPlottable, Color, float> color) => item with { Color = color };

    /// <summary>Gives an item its own way of being colored, one that also widens its lines.</summary>
    /// <param name="item">The item.</param>
    /// <param name="color">How to color it.</param>
    /// <returns>The item, marked as having lines.</returns>
    private static Item Widened(Item item, Action<IPlottable, Color, float> color) => item with { Color = color, HasWidth = true };

    /// <summary>Gets three points across the square: low, high and middle.</summary>
    /// <param name="x">The units moved across.</param>
    /// <param name="y">The units moved up.</param>
    /// <returns>The points.</returns>
    private static Coordinates[] Zigzag(double x, double y) => [new(x - Half, y - Half), new(x, y + Half), new(x + Half, y)];

    /// <summary>Gets the horizontal values of points.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double[] Xs(Coordinates[] points) => Array.ConvertAll(points, static point => point.X);

    /// <summary>Gets the vertical values of points.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double[] Ys(Coordinates[] points) => Array.ConvertAll(points, static point => point.Y);

    /// <summary>Makes the table of items.</summary>
    /// <returns>The items by name.</returns>
    private static Dictionary<string, Item> Create()
    {
        var items = new Dictionary<string, Item>(StringComparer.Ordinal);
        AddSeries(items);
        AddSteadySeries(items);
        AddShapes(items);
        AddMarks(items);
        AddBars(items);
        AddPrices(items);
        AddAxisItems(items);
        AddInteractiveLines(items);
        AddInteractiveAreas(items);
        AddPictures(items);
        AddSummaries(items);
        AddRoundItems(items);
        return items;
    }

    /// <summary>Adds the items that draw points.</summary>
    /// <param name="items">The table.</param>
    private static void AddSeries(Dictionary<string, Item> items)
    {
        items["Scatter"] = new(static (plot, x, y) => plot.Add.Scatter(Zigzag(x, y)), _square);
        items["ScatterLine"] = new(static (plot, x, y) => plot.Add.ScatterLine(Zigzag(x, y)), _square);
        items["ScatterPoints"] = new Item(static (plot, x, y) => plot.Add.ScatterPoints(Zigzag(x, y)), _square) with { HasWidth = false };
        items["SignalXY"] = new(static (plot, x, y) => plot.Add.SignalXY(Xs(Zigzag(x, y)), Ys(Zigzag(x, y))), _square);
        items["LinePlot"] = new(static (plot, x, y) => plot.Add.Line(x - Half, y - Half, x + Half, y + Half), _square);
        items["ErrorBar"] = new(static (plot, x, y) => plot.Add.ErrorBar([(double)x], [(double)y], [Half]), _square);
        items["FillY"] = new(
            static (plot, x, y) => plot.Add.FillY(Xs(Zigzag(x, y)), Ys(Zigzag(x, y)), [y - Half, y - Half, y - Half]),
            _square);
        items["FunctionPlot"] = new(
            static (plot, x, y) => plot.Add.Function(new FunctionSource(value => y + value - x) { RangeX = new(x - Half, x + Half) }),
            _square);
    }

    /// <summary>Adds the series with even spacing and those that are added to.</summary>
    /// <param name="items">The table.</param>
    private static void AddSteadySeries(Dictionary<string, Item> items)
    {
        items["Signal"] = new(
            static (plot, x, y) =>
            {
                var signal = plot.Add.Signal(Ys(Zigzag(x, y)), Half);
                signal.Data.XOffset = x - Half;
                return signal;
            },
            _square);
        items["SignalConst"] = new(
            static (plot, x, y) =>
            {
                var signal = plot.Add.SignalConst(Ys(Zigzag(x, y)), Half);
                signal.Data.XOffset = x - Half;
                return signal;
            },
            _square);
        items["DataLogger"] = new(
            static (plot, x, y) =>
            {
                var logger = plot.Add.DataLogger([.. Zigzag(x, y)]);
                logger.ManageAxisLimits = false;
                return logger;
            },
            _square);
        items["DataStreamer"] = new(
            static (plot, x, y) =>
            {
                var streamer = plot.Add.DataStreamer(Three, Half);
                streamer.ManageAxisLimits = false;
                streamer.AddRange(Ys(Zigzag(x, y)));
                streamer.Data.OffsetX = x - Half;
                return streamer;
            },
            _square);
        items["DataStreamerXY"] = new(
            static (plot, x, y) =>
            {
                var streamer = plot.Add.DataStreamerXY(Three);
                streamer.ManageAxisLimits = false;
                foreach (var point in Zigzag(x, y))
                {
                    streamer.Add(point);
                }

                return streamer;
            },
            _square);
    }

    /// <summary>Adds the shapes.</summary>
    /// <param name="items">The table.</param>
    private static void AddShapes(Dictionary<string, Item> items)
    {
        items["Rectangle"] = new(static (plot, x, y) => plot.Add.Rectangle(x - Half, x + Half, y - Half, y + Half), _square);
        items["Polygon"] = new(static (plot, x, y) => plot.Add.Polygon(Zigzag(x, y)), _square);
        items["Ellipse"] = new(static (plot, x, y) => plot.Add.Ellipse(x, y, Half, 1), _square);
        items["Arrow"] = new(static (plot, x, y) => plot.Add.Arrow(x - Half, y - Half, x + Half, y + Half), _square);
        items["EllipticalSector"] = new(
            static (plot, x, y) =>
            {
                var start = Angle.FromDegrees(0);
                var sweep = Angle.FromDegrees(Sector);
                return plot.Add.CircleSector(new(x, y), Half, start, sweep);
            },
            _square);
        items["VectorField"] = Widened(
            new(static (plot, x, y) => plot.Add.VectorField([new RootedCoordinateVector(new(x, y), new(1, 1))]), _square),
            Paint);
        items["ContourLines"] = new(
            static (plot, x, y) =>
            {
                var rows = new Coordinates3d[Three][];
                for (var row = 0; row < Three; row++)
                {
                    rows[row] = [new(x - 1, y + 1 - row, row), new(x, y + 1 - row, row + 1), new(x + 1, y + 1 - row, row + Two)];
                }

                return plot.Add.ContourLines(new RectangularGrid<Coordinates3d>(rows), Three);
            },
            _square);
    }

    /// <summary>Adds the markers and labels.</summary>
    /// <param name="items">The table.</param>
    private static void AddMarks(Dictionary<string, Item> items)
    {
        items["Marker"] = new(static (plot, x, y) => plot.Add.Marker(x, y), _square);
        items["Markers"] = new(static (plot, x, y) => plot.Add.Markers(Zigzag(x, y)), _square);
        items["LollipopPlot"] = new Item(static (plot, x, y) => plot.Add.Lollipop(Zigzag(x, y)), _everywhere) with { MovesUp = false };
        items["Callout"] = new(static (plot, x, y) => plot.Add.Callout("M", x - 1, y - 1, x + 1, y + 1), _square);
        items["Tooltip"] = new(static (plot, x, y) => plot.Add.Tooltip(x - 1, y - 1, "M", x + 1, y + 1), _square);
        items["Text"] = Colored(
            new Item(static (plot, x, y) => plot.Add.Text("MM", x, y), _square) with { HasWidth = false },
            static (item, color, _) => ((Plottables.Text)item).LabelFontColor = color);
        items["Bracket"] = Widened(
            new(static (plot, x, y) => plot.Add.Bracket(x - 1, y, x + 1, y), _square),
            static (item, color, width) => Style(((Plottables.Bracket)item).LineStyle, color, width));
    }

    /// <summary>Adds the bars and boxes.</summary>
    /// <param name="items">The table.</param>
    private static void AddBars(Dictionary<string, Item> items)
    {
        items["BarPlot"] = Colored(
            new(static (plot, x, y) => plot.Add.Bar(new Bar { Position = x, ValueBase = y - Half, Value = y + Half }), _square),
            static (item, color, _) => ((Plottables.BarPlot)item).Color = color);
        items["BoxPlot"] = Widened(
            new(
                static (plot, x, y) =>
                {
                    var box = new Box { Position = x, WhiskerMin = y - Half, BoxMin = y - 1, BoxMiddle = y, BoxMax = y + 1, WhiskerMax = y + Half };
                    return plot.Add.Box(box);
                },
                _square),
            static (item, color, width) =>
            {
                var boxes = (Plottables.BoxPlot)item;
                boxes.FillColor = color;
                boxes.LineColor = color;
                boxes.LineWidth = width;
            });
    }

    /// <summary>Adds the prices.</summary>
    /// <param name="items">The table.</param>
    private static void AddPrices(Dictionary<string, Item> items)
    {
        items["CandlestickPlot"] = Widened(
            new(static (plot, x, y) => plot.Add.Candlestick((OHLC[])[Price(x, y)]), _square),
            static (item, color, width) =>
            {
                var candles = (Plottables.CandlestickPlot)item;
                candles.RisingColor = color;
                candles.FallingColor = color;
                candles.RisingLineStyle.Width = width;
            });
        items["OhlcPlot"] = Widened(
            new(static (plot, x, y) => plot.Add.OHLC([Price(x, y)]), _square),
            static (item, color, width) =>
            {
                var prices = (Plottables.OhlcPlot)item;
                Style(prices.RisingStyle, color, width);
                Style(prices.FallingStyle, color, width);
            });
    }

    /// <summary>Makes a rising price for one day.</summary>
    /// <param name="x">The day, as a plot number.</param>
    /// <param name="y">The middle price.</param>
    /// <returns>The price.</returns>
    private static OHLC Price(int x, int y) => new(y - 1, y + Half, y - Half, y + 1, NumericConversion.ToDateTime(x), TimeSpan.FromDays(1));

    /// <summary>Makes an image of one color.</summary>
    /// <param name="color">The color.</param>
    /// <returns>The image.</returns>
    private static Image Solid(Color color)
    {
        using var surface = Drawing.CreateSurface(ImageSide, ImageSide);
        surface.Canvas.Clear(color.ToSKColor());
        return new(surface);
    }

    /// <summary>Adds the lines and bands that reach across the whole view.</summary>
    /// <param name="items">The table.</param>
    private static void AddAxisItems(Dictionary<string, Item> items)
    {
        items["HorizontalLine"] = new Item(static (plot, _, y) => plot.Add.HorizontalLine(y), _everywhere) with { MovesAcross = false };
        items["VerticalLine"] = new Item(static (plot, x, _) => plot.Add.VerticalLine(x), _everywhere) with { MovesUp = false };
        items["HorizontalSpan"] = new Item(static (plot, x, _) => plot.Add.HorizontalSpan(x - Half, x + Half), _everywhere) with { MovesUp = false };
        items["VerticalSpan"] = new Item(static (plot, _, y) => plot.Add.VerticalSpan(y - Half, y + Half), _everywhere) with { MovesAcross = false };
    }

    /// <summary>Adds the lines a user can drag.</summary>
    /// <param name="items">The table.</param>
    private static void AddInteractiveLines(Dictionary<string, Item> items)
    {
        items["InteractiveHorizontalLine"] = Widened(
            new Item(static (plot, _, y) => plot.Add.InteractiveHorizontalLine(y), _everywhere) with { MovesAcross = false },
            static (item, color, width) => Style(((InteractiveHorizontalLine)item).LineStyle, color, width));
        items["InteractiveVerticalLine"] = new Item(static (plot, x, _) => plot.Add.InteractiveVerticalLine(x), _everywhere) with { MovesUp = false };
        items["InteractiveHorizontalLineSegment"] = Widened(
            new(static (plot, x, y) => plot.Add.InteractiveHorizontalLineSegment(x - Half, x + Half, y), _square),
            static (item, color, width) => Style(((InteractiveHorizontalLineSegment)item).LineStyle, color, width));
        items["InteractiveVerticalLineSegment"] = Widened(
            new(static (plot, x, y) => plot.Add.InteractiveVerticalLineSegment(x, y - Half, y + Half), _square),
            static (item, color, width) => Style(((InteractiveVerticalLineSegment)item).LineStyle, color, width));
        items["InteractiveLineSegment"] = Widened(
            new(static (plot, x, y) => plot.Add.InteractiveLineSegment(new(x - Half, y - Half, x + Half, y + Half)), _square),
            static (item, color, width) =>
            {
                var segment = (InteractiveLineSegment)item;
                segment.Color = color;
                segment.LineStyle.Width = width;
            });

        // A trend line runs on to the edges of the view, so its marks do not move as a shape does.
        items["InteractiveTrendLine"] = Widened(
            new Item(static (plot, x, y) => plot.Add.InteractiveTrendLine(new(x - Half, y - Half, x + Half, y + Half)), _everywhere) with { MovesAcross = false, MovesUp = false },
            static (item, color, width) =>
            {
                var trend = (InteractiveTrendLine)item;
                trend.Color = color;
                trend.LineStyle.Width = width;
            });
    }

    /// <summary>Adds the areas and markers a user can drag.</summary>
    /// <param name="items">The table.</param>
    private static void AddInteractiveAreas(Dictionary<string, Item> items)
    {
        items["InteractiveHorizontalSpan"] = Widened(
            new Item(static (plot, x, _) => plot.Add.InteractiveHorizontalSpan(x - Half, x + Half), _everywhere) with { MovesUp = false },
            static (item, color, width) =>
            {
                var span = (InteractiveHorizontalSpan)item;
                Style(span.LineStyle, color, width);
                span.FillStyle.Color = color;
            });
        items["InteractiveVerticalSpan"] = Widened(
            new Item(static (plot, _, y) => plot.Add.InteractiveVerticalSpan(y - Half, y + Half), _everywhere) with { MovesAcross = false },
            static (item, color, width) =>
            {
                var span = (InteractiveVerticalSpan)item;
                Style(span.LineStyle, color, width);
                span.FillStyle.Color = color;
            });
        items["InteractiveRectangle"] = Widened(
            new(static (plot, x, y) => plot.Add.InteractiveRectangle(new(x - Half, x + Half, y - Half, y + Half)), _square),
            static (item, color, width) =>
            {
                var rectangle = (InteractiveRectangle)item;
                Style(rectangle.LineStyle, color, width);
                rectangle.FillStyle.Color = color;
            });
        items["InteractiveMarker"] = Colored(
            new(static (plot, x, y) => plot.Add.InteractiveMarker(new(x, y)), _square),
            static (item, color, _) =>
            {
                var marker = (InteractiveMarker)item;
                marker.MarkerStyle.FillColor = color;
                marker.MarkerStyle.LineColor = color;
            });
    }

    /// <summary>Adds the pictures and grids of values.</summary>
    /// <param name="items">The table.</param>
    private static void AddPictures(Dictionary<string, Item> items)
    {
        items["ImageRect"] = Colored(
            new(static (plot, x, y) => plot.Add.ImageRect(Solid(Colors.Black), new(x - Half, x + Half, y - Half, y + Half)), _square),
            static (item, color, _) => ((Plottables.ImageRect)item).Image = Solid(color));
        items["ImageMarker"] = Colored(
            new(static (plot, x, y) => plot.Add.ImageMarker(new(x, y), Solid(Colors.Black)), _square),
            static (item, color, _) => ((Plottables.ImageMarker)item).Image = Solid(color));
        items["Heatmap"] = Colored(
            new(
                static (plot, x, y) =>
                {
                    double[][] rows = [[0, 1], [1, 0]];
                    var map = plot.Add.Heatmap(new RectangularGrid<double>(rows));
                    map.Rectangle = new CoordinateRect(x - Half, x + Half, y - Half, y + Half);
                    return map;
                },
                _square),
            static (item, color, _) => ((Plottables.Heatmap)item).Colormap = new OneColor(color));
    }

    /// <summary>Adds the summaries of values.</summary>
    /// <param name="items">The table.</param>
    private static void AddSummaries(Dictionary<string, Item> items)
    {
        // The height of a bar is its count, so only moving across moves it.
        items["HistogramBars"] = Colored(
            new Item(
                static (plot, x, _) =>
                {
                    var histogram = Statistics.Histogram.WithBinCount(1, x - 1D, x + 1D);
                    histogram.Add(x);
                    return plot.Add.Histogram(histogram, null, false);
                },
                _square) with { MovesUp = false },
            static (item, color, _) =>
            {
                foreach (var bar in ((Plottables.HistogramBars)item).Bars)
                {
                    bar.FillColor = color;
                    bar.LineColor = color;
                }
            });

        // Its bar stands on zero, so only moving across moves the whole of it.
        items["PopulationSymbol"] = Colored(
            new Item(static (plot, x, y) => plot.Add.Population([y - 1, y, y + 1], x), _square) with { MovesUp = false },
            static (item, color, _) =>
            {
                var symbol = (Plottables.PopulationSymbol)item;
                symbol.Bar.FillColor = color;
                symbol.Bar.LineColor = color;
                symbol.Marker.MarkerFillColor = color;
                symbol.Marker.MarkerLineColor = color;
                symbol.Marker.MarkerColor = color;
            });
    }

    /// <summary>Adds the items drawn round the middle of the plot, which do not move.</summary>
    /// <param name="items">The table.</param>
    private static void AddRoundItems(Dictionary<string, Item> items)
    {
        items["Pie"] = Fixed(static (plot, _, _) => plot.Add.Pie([1D, Two]), Slices) with { HasWidth = true };
        items["Coxcomb"] = Fixed(static (plot, _, _) => plot.Add.Coxcomb([1D, Two]), Slices) with { HasWidth = true };
        items["Radar"] = Fixed(
            static (plot, _, _) => plot.Add.Radar([1D, Two, Third]),
            static (item, color, width) =>
            {
                foreach (var series in ((Plottables.Radar)item).Series)
                {
                    series.FillColor = color;
                    series.LineColor = color;
                    series.LineWidth = width;
                }
            });
        items["RadialGaugePlot"] = Fixed(
            static (plot, _, _) => plot.Add.RadialGaugePlot([1D, Two]),
            static (item, color, _) => ((Plottables.RadialGaugePlot)item).Colors = [color, color]);
        items["Phasor"] = Fixed(
            static (plot, _, _) => plot.Add.Phasor([new PolarCoordinates(Half, Angle.FromDegrees(Direction))]),
            Paint) with { HasWidth = true };
        items["PolarAxis"] = Fixed(
            static (plot, _, _) => plot.Add.PolarAxis(Half),
            static (item, color, _) => ((Plottables.PolarAxis)item).FillColor = color);

        // These are a unit or two across, so the view is brought in to see them.
        items["SmithChartAxis"] = Fixed(
            static (plot, _, _) =>
            {
                var chart = plot.Add.SmithChartAxis();
                plot.Axes.SetLimits(-Close, Close, -Close, Close);
                return chart;
            },
            static (item, color, width) =>
            {
                foreach (var circle in ((Plottables.SmithChartAxis)item).RealTicks)
                {
                    Style(circle.LineStyle, color, width);
                }
            }) with { HasWidth = true };
        items["TriangularAxis"] = Fixed(
            static (plot, _, _) =>
            {
                var triangle = plot.Add.TriangularAxis(true, false, false);
                plot.Axes.SetLimits(-Close, Close, -Close, Close);
                return triangle;
            },
            static (item, color, _) => ((Plottables.TriangularAxis)item).FillStyle.Color = color);
    }

    /// <summary>Colors the slices of a pie and widens its lines.</summary>
    /// <param name="item">The pie.</param>
    /// <param name="color">The color.</param>
    /// <param name="width">The width.</param>
    private static void Slices(IPlottable item, Color color, float width)
    {
        Paint(item, color, width);
        foreach (var slice in ((IPie)item).Slices)
        {
            slice.FillColor = color;
        }
    }

    /// <summary>Makes an item that stays at the middle.</summary>
    /// <param name="make">Adds it.</param>
    /// <param name="color">Colors it.</param>
    /// <returns>The item, which does not move.</returns>
    private static Item Fixed(Func<Plot, int, int, IPlottable> make, Action<IPlottable, Color, float> color) =>
        new(make, _everywhere) { MovesAcross = false, MovesUp = false, Color = color };

    /// <summary>A colormap of one color.</summary>
    /// <param name="color">The color.</param>
    private sealed class OneColor(Color color) : IColormap
    {
        /// <summary>Gets the name.</summary>
        public string Name => nameof(OneColor);

        /// <summary>Gets the color of a position, which is always the one.</summary>
        /// <param name="position">The position.</param>
        /// <returns>The color.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color GetColor(double position) => color;
    }

    /// <summary>One kind of item.</summary>
    /// <param name="Make">Adds it to a plot, moved by whole units.</param>
    /// <param name="Bounds">The data it covers.</param>
    internal sealed record Item(Func<Plot, int, int, IPlottable> Make, CoordinateRect Bounds)
    {
        /// <summary>Gets a value indicating whether moving across moves its marks.</summary>
        public bool MovesAcross { get; init; } = true;

        /// <summary>Gets a value indicating whether moving up moves its marks.</summary>
        public bool MovesUp { get; init; } = true;

        /// <summary>Gets a value indicating whether it draws lines that can be widened, where its type does not say so.</summary>
        public bool? HasWidth { get; init; }

        /// <summary>Gets how to color it, where its type does not say so.</summary>
        public Action<IPlottable, Color, float>? Color { get; init; }

        /// <summary>Adds it to a plot.</summary>
        /// <param name="plot">The plot.</param>
        /// <param name="x">The units moved across.</param>
        /// <param name="y">The units moved up.</param>
        /// <param name="color">Its color.</param>
        /// <param name="width">The width of its lines.</param>
        /// <returns>The item.</returns>
        internal IPlottable Add(Plot plot, int x, int y, Color color, float width)
        {
            var item = Make(plot, x, y);
            (Color ?? Paint)(item, color, width);
            return item;
        }
    }
}
