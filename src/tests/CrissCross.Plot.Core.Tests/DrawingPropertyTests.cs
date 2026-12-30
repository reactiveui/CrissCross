// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.AutoScalerCases;
using static CrissCross.Plot.Core.Tests.DrawingPrimitiveCases;
using static CrissCross.Plot.Core.Tests.ReportedFaultCases;
using static CrissCross.Plot.Core.Tests.SharedBranchContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares drawn shapes with plain geometry, and checks each shape respects its style.</summary>
public sealed partial class DrawingPropertyTests
{
    /// <summary>The size of the canvas, in pixels.</summary>
    private const int Size = 80;

    /// <summary>The middle of the canvas.</summary>
    private const int Middle = 40;

    /// <summary>How far a shape can be from the middle.</summary>
    private const int MaximumShift = 4;

    /// <summary>The smallest radius.</summary>
    private const int MinimumRadius = 10;

    /// <summary>The largest radius.</summary>
    private const int MaximumRadius = 34;

    /// <summary>The degrees in a full turn.</summary>
    private const int FullTurn = 360;

    /// <summary>The size of the hole in a ring, as a part of the whole.</summary>
    private const double HoleSize = 0.5;

    /// <summary>The distance from the corner of a pixel to its center.</summary>
    private const double PixelCenter = 0.5;

    /// <summary>How close to an edge a pixel can be before its color depends on rounding.</summary>
    private const double EdgeMargin = 2;

    /// <summary>The scale of the canvas in the hairline check.</summary>
    private const float Zoom = 2;

    /// <summary>The bytes in a pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The area each shape is drawn in.</summary>
    private static readonly PixelRect _area = new(MinimumRadius, MaximumRadius, MaximumRadius, MinimumRadius);

    /// <summary>The hole in each ring.</summary>
    private static readonly PixelRect _hole = new(MinimumRadius + MaximumShift, MaximumRadius - MaximumShift, MaximumRadius - MaximumShift, MinimumRadius + MaximumShift);

    /// <summary>The corners of a triangle.</summary>
    private static readonly Pixel[] _corners = [_area.TopLeft, _area.BottomLeft, _area.BottomRight];

    /// <summary>Every way to stroke a shape.</summary>
    private static readonly Dictionary<string, Action<SKCanvas, Paint, LineStyle>> _strokes = new(StringComparer.Ordinal)
    {
        ["Line"] = static (canvas, paint, style) => Drawing.DrawLine(canvas, paint, _area.TopLeft, _area.BottomRight, style),
        ["Pixel line"] = static (canvas, paint, style) => Drawing.DrawLine(canvas, paint, new(_area.TopLeft, _area.BottomRight), style),
        ["Separate lines"] = static (canvas, paint, style) => Drawing.DrawLines(canvas, paint, [new PixelLine(_area.TopLeft, _area.BottomRight)], style),
        ["Joined lines"] = static (canvas, paint, style) => Drawing.DrawLines(canvas, paint, _corners, style),
        ["Open path"] = static (canvas, paint, style) => Drawing.DrawPath(canvas, paint, _corners, style),
        ["Closed path"] = static (canvas, paint, style) => Drawing.DrawPath(canvas, paint, _corners, style, close: true),
        ["Labelled path"] = static (canvas, paint, style) => Drawing.DrawPath(canvas, paint, _corners, style, string.Empty, new LabelStyle { IsVisible = true }, close: true),
        ["Rectangle"] = static (canvas, paint, style) => Drawing.DrawRectangle(canvas, _area, paint, style),
        ["Circle"] = static (canvas, paint, style) => Drawing.DrawCircle(canvas, _area.Center, MinimumRadius, style, paint),
        ["Oval"] = static (canvas, paint, style) => Drawing.DrawOval(canvas, paint, style, _area),
        ["Arc"] = static (canvas, paint, style) => Drawing.DrawArc(canvas, paint, style, _area, 0, Middle),
        ["Elliptical arc"] = static (canvas, paint, style) => Drawing.DrawEllipticalArc(canvas, paint, style, _area, 0, Middle),
        ["Ring"] = static (canvas, paint, style) => Drawing.DrawEllipticalAnnulus(canvas, paint, style, _area, _hole),
        ["Ring slice"] = static (canvas, paint, style) => Drawing.DrawAnnularSector(canvas, paint, style, _area, _hole, 0, Middle),
        ["Slice"] = static (canvas, paint, style) => Drawing.DrawSector(canvas, paint, style, _area, 0, Middle),
    };

    /// <summary>Every way to fill a shape.</summary>
    private static readonly Dictionary<string, Action<SKCanvas, Paint, FillStyle>> _fills = new(StringComparer.Ordinal)
    {
        ["Path"] = static (canvas, paint, style) => Drawing.FillPath(canvas, paint, _corners, style),
        ["Path in an area"] = static (canvas, paint, style) => Drawing.FillPath(canvas, paint, _corners, style, _area),
        ["Rectangle"] = static (canvas, paint, style) => Drawing.FillRectangle(canvas, _area, paint, style),
        ["Circle"] = static (canvas, paint, style) => Drawing.FillCircle(canvas, _area.Center, MinimumRadius, style, paint),
        ["Oval"] = static (canvas, paint, style) => Drawing.FillOval(canvas, paint, style, _area),
        ["Ring"] = static (canvas, paint, style) => Drawing.FillEllipticalAnnulus(canvas, paint, style, _area, _hole),
        ["Ring slice"] = static (canvas, paint, style) => Drawing.FillAnnularSector(canvas, paint, style, _area, _hole, 0, Middle),
        ["Slice"] = static (canvas, paint, style) => Drawing.FillSector(canvas, paint, style, _area, 0, Middle),
    };

    /// <summary>Makes slices of ovals, up to a full turn in either direction from any start.</summary>
    private static readonly Gen<Slice> _slices =
        from x in Gen.Int[Middle - MaximumShift, Middle + MaximumShift]
        from y in Gen.Int[Middle - MaximumShift, Middle + MaximumShift]
        from radiusX in Gen.Int[MinimumRadius, MaximumRadius]
        from radiusY in Gen.Int[MinimumRadius, MaximumRadius]
        from start in Gen.Int[-FullTurn, FullTurn]
        from sweep in Gen.Int[1, FullTurn]
        from backwards in Gen.Bool
        select new Slice(x, y, radiusX, radiusY, start, backwards ? -sweep : sweep);

    /// <summary>Gets the name of each stroked shape.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetStrokes() => [.. _strokes.Keys];

    /// <summary>Gets the name of each filled shape.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetFills() => [.. _fills.Keys];

    /// <summary>Checks a slice of an oval fills the angles it is given, wherever the oval is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Slice_FillsItsAngles()
    {
        var checks = PropertyCheck.Holds(_slices, static slice => Fills(slice, 0, static (canvas, paint, style, slice) =>
            Drawing.FillSector(canvas, paint, style, slice.GetArea(1), slice.Start, slice.Sweep)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a slice of a ring fills the angles it is given, and leaves its hole empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RingSlice_FillsItsAngles()
    {
        var checks = PropertyCheck.Holds(_slices, static slice => Fills(slice, HoleSize, static (canvas, paint, style, slice) =>
            Drawing.FillAnnularSector(canvas, paint, style, slice.GetArea(1), slice.GetArea(HoleSize), slice.Start, slice.Sweep)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a stroke shows, and that a style without a width, a color or visibility draws nothing.</summary>
    /// <param name="name">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetStrokes))]
    public async Task Stroke_ShowsOnlyWithItsStyle(string name)
    {
        var stroke = _strokes[name];

        await Assert.That(IsBlank(Draw(stroke, new(1, Colors.Black)))).IsFalse();
        await Assert.That(IsBlank(Draw(stroke, new(0, Colors.Black)))).IsTrue();
        await Assert.That(IsBlank(Draw(stroke, new(1, Colors.Transparent)))).IsTrue();
        await Assert.That(IsBlank(Draw(stroke, new(1, Colors.Black) { IsVisible = false }))).IsTrue();
    }

    /// <summary>Checks a hairline stays one pixel wide when the canvas is enlarged.</summary>
    /// <param name="name">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetStrokes))]
    public async Task Hairline_IsOnePixelWide(string name)
    {
        var stroke = _strokes[name];

        var hairline = Draw(stroke, new(MaximumShift, Colors.Black) { Hairline = true }, Zoom);
        var onePixel = Draw(stroke, new(1 / Zoom, Colors.Black), Zoom);

        await Assert.That(hairline.AsSpan().SequenceEqual(onePixel)).IsTrue();
    }

    /// <summary>Checks a fill shows, and that a style without a color or visibility draws nothing.</summary>
    /// <param name="name">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(GetFills))]
    public async Task Fill_ShowsOnlyWithItsStyle(string name)
    {
        var fill = _fills[name];

        await Assert.That(IsBlank(Draw(fill, new(Colors.Black)))).IsFalse();
        await Assert.That(IsBlank(Draw(fill, new(Colors.Transparent)))).IsTrue();
        await Assert.That(IsBlank(Draw(fill, new(Colors.Black) { IsVisible = false }))).IsTrue();
    }

    /// <summary>Checks every way of scaling works on items just added, which have no axes until something gives them some.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scaling_WorksBeforeTheFirstDrawing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Scalings.Length - 1], Gen.Int[0, AutoScalerCases.Most], Gen.Int[0, AutoScalerCases.Most], Drawn.Of), static input =>
        {
            var (way, x, y) = input;
            using var plot = new Plot();
            var left = (double)x + Past;
            var bottom = (double)y + Past;
            _ = plot.Add.Marker(left, bottom);
            _ = plot.Add.Marker(left + 1, bottom + 1);
            var (scale, scalesX, scalesY) = Scalings[way];
            scale(plot.Axes);
            var limits = plot.Axes.GetLimits();
            var across = !scalesX || (limits.Left <= left && limits.Right >= left + 1);
            var up = !scalesY || (limits.Bottom <= bottom && limits.Top >= bottom + 1);
            return across && up;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks items added but not yet drawn are scaled on the plot's default axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_UsesTheDefaultAxesBeforeTheFirstDrawing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Past], Gen.Int[1, Past], Drawn.Of), static input =>
        {
            var (x, y) = input;
            using var plot = new Plot();
            using var expected = new Plot();
            var added = plot.Add.Marker(x, y);
            _ = plot.Add.Scatter(-x, -y);
            _ = expected.Add.Marker(x, y);
            _ = expected.Add.Scatter(-x, -y);
            plot.Axes.AutoScaler.AutoScaleAll(plot.PlottableList);
            expected.Axes.AutoScale();
            return added.Axes.XAxis == plot.Axes.Bottom
                && added.Axes.YAxis == plot.Axes.Left
                && plot.Axes.GetLimits() == expected.Axes.GetLimits();
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of drawing a line leaves a mark.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_AreDrawn()
    {
        var checks = PropertyCheck.Holds(Rect, static rect =>
        {
            Pixel from = new(rect.Left, rect.Top);
            Pixel to = new(rect.Right, rect.Bottom);
            PixelLine line = new(from, to);
            LineStyle style = new(DrawingPrimitiveCases.Width, Colors.Black);
            Pixel[] pixels = [from, to];
            PixelLine[] lines = [line];
            return DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawLine(canvas, paint, line, style))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawLine(canvas, paint, from, to, style))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawLine(canvas, paint, new(from, to), Colors.Black, DrawingPrimitiveCases.Width, true, LinePattern.Solid))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawLines(canvas, paint, lines, style))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawLines(canvas, paint, pixels, style))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Inked(paint, () => Drawing.DrawLine(canvas, paint, line)))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Inked(paint, () => Drawing.DrawLine(canvas, paint, from, to)))
                && LineStylesMark(style, line, rect);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of drawing a path leaves a mark.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paths_AreDrawn()
    {
        var checks = PropertyCheck.Holds(Rect, static rect =>
        {
            Pixel[] pixels = [new(rect.Left, rect.Top), new(rect.Right, rect.Top), new(rect.Right, rect.Bottom)];
            var outline = new PixelPath(pixels, true);
            LineStyle line = new(DrawingPrimitiveCases.Width, Colors.Black);
            FillStyle fill = new() { Color = Colors.Black };
            LabelStyle label = new() { ForeColor = Colors.Black };
            ArrowStyle arrow = new();
            arrow.LineStyle.Color = Colors.Black;
            arrow.LineStyle.Width = DrawingPrimitiveCases.Width;
            arrow.FillStyle.Color = Colors.Black;
            using SKPathBuilder builder = new();
            builder.MoveTo(rect.Left, rect.Top);
            builder.LineTo(rect.Right, rect.Top);
            builder.LineTo(rect.Right, rect.Bottom);
            builder.Close();
            using var path = builder.Detach();
            return DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawLines(canvas, paint, path, line))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawArrow(canvas, paint, path, arrow))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawPath(canvas, paint, outline, line, "a", label))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawPath(canvas, paint, path, line))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.FillPath(canvas, paint, path, fill))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.FillPath(canvas, paint, path, fill, rect))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Inked(paint, () => Drawing.DrawTextOnPath(canvas, paint, path, "abc", 0, 0)))
                && DrawingPrimitiveCases.Marks((canvas, paint) => line.Render(canvas, path, paint));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of drawing a rectangle or a round shape leaves a mark.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shapes_AreDrawn()
    {
        var checks = PropertyCheck.Holds(Rect, static rect =>
        {
            LineStyle line = new(DrawingPrimitiveCases.Width, Colors.Black);
            FillStyle fill = new() { Color = Colors.Black };
            var middle = rect.Center;
            var radius = rect.Width / DrawingPrimitiveCases.Halves;
            PixelRect inner = new(
                rect.Left + DrawingPrimitiveCases.Width,
                rect.Right - DrawingPrimitiveCases.Width,
                rect.Bottom - DrawingPrimitiveCases.Width,
                rect.Top + DrawingPrimitiveCases.Width);
            return DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.FillRectangle(canvas, rect, paint, fill))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Inked(paint, () => Drawing.DrawRoundRectangle(canvas, rect, paint, DrawingPrimitiveCases.Width, DrawingPrimitiveCases.Width)))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawRectangle(canvas, rect, paint, line))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawDebugRectangle(canvas, paint, rect, middle, Colors.Black))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawCircle(canvas, middle, radius, line, paint))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.FillCircle(canvas, middle, radius, fill, paint))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawOval(canvas, paint, line, rect))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.FillOval(canvas, paint, fill, rect))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawArc(canvas, paint, line, rect, 0, Sweep))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawEllipticalArc(canvas, paint, line, rect, 0, Sweep))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawAnnularSector(canvas, paint, line, rect, inner, 0, Sweep))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawEllipticalAnnulus(canvas, paint, line, rect, inner))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.FillEllipticalAnnulus(canvas, paint, fill, rect, inner))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawSector(canvas, paint, line, rect, 0, Sweep));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a vector drawing refuses use once it has been turned into text, and can be released twice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VectorDrawings_EndOnce()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, EdgeCases.Most], static size =>
        {
            SvgImage image = new(size, size);
            var text = image.GetXml();
            var again = image.GetXml();
            var refused = false;
            try
            {
                _ = image.Canvas;
            }
            catch (InvalidOperationException)
            {
                refused = true;
            }

            image.Dispose();
            image.Dispose();
            return refused && text.Length > 0 && again.Length >= text.Length;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks switches that change how things are drawn leave a plot drawable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DrawingSwitches_AreFollowed()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, OptionCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (size, on) = input;
            using var plot = new Plot();
            double[] values = [0, size, 0];
            var line = plot.Add.Line(0, 0, size, size);
            line.LineOnTop = on;
            var symbol = plot.Add.Population([0, size, size]);
            symbol.Marker.IsVisible = on;
            symbol.Bar.IsVisible = on;
            var radar = plot.Add.Radar([[1, size, 1]]);
            radar.PolarAxis.IsVisible = true;
            radar.IsAxisAboveData = on;
            radar.Axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
            var coxcomb = plot.Add.Coxcomb([size]);
            var arrow = plot.Add.Arrow(new(0, 0), new(size, size));
            arrow.ArrowOffset = on ? size : 0;
            var axisLine = plot.Add.HorizontalLine(size);
            axisLine.LegendText = "line";
            axisLine.ExcludeFromLegend = on;
            List<OHLC> prices = [new(1, size + 1, 0, size, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), TimeSpan.FromDays(1))];
            var candles = plot.Add.Candlestick(prices);
            var fill = plot.Add.FillY((double[])[], [], []);
            var lollipop = plot.Add.Lollipop(values);
            lollipop.Orientation = on ? Orientation.Horizontal : Orientation.Vertical;
            var gauge = plot.Add.RadialGaugePlot([1, size]);
            gauge.CircularBackground = on;
            var vectors = plot.Add.VectorField([new RootedCoordinateVector(new(0, 0), new(0, 0))]);
            var triangle = plot.Add.TriangularAxis(on);
            var open = plot.Add.Marker(size, size, MarkerShape.OpenCircleWithDot);
            open.MarkerStyle.LineStyle.Width = on ? 1 : 0;

            // The circular charts above hide the axes.
            plot.Axes.Bottom.IsVisible = true;
            plot.Axes.Left.IsVisible = true;
            plot.Axes.Bottom.ShowDebugInformation = on;
            plot.Axes.Left.ShowDebugInformation = on;
            ((IStandardAxis)plot.Axes.Bottom).ClipLabel = on;
            ((IStandardAxis)plot.Axes.Left).ClipLabel = on;
            plot.Axes.Title.Label.Text = "title";
            plot.Axes.Bottom.Label.Text = "across";
            plot.Axes.Left.Label.Text = "up";
            plot.Axes.Bottom.MajorTickStyle.Hairline = on;
            plot.Grid.XAxisStyle.MajorLineStyle.Hairline = on;
            plot.Grid.IsBeneathPlottables = on;
            plot.RenderManager.ClearCanvasBeforeEachRender = true;
            plot.FigureBackground.Color = on ? Colors.Red.WithAlpha((byte)size) : Colors.White;
            plot.Axes.SetLimits(-size, size + size, -size, size + size);
            plot.RenderInMemory(OptionCases.Side, OptionCases.Side);
            if (on)
            {
                // A view narrower than a candle's pixel draws only its wick.
                plot.Axes.SetLimitsX(-OptionCases.Side * OptionCases.Side, OptionCases.Side * OptionCases.Side);
                plot.RenderInMemory(OptionCases.Side, OptionCases.Side);
            }

            return coxcomb is not null && candles is not null && fill.GetAxisLimits().Equals(AxisLimits.NoLimits) && vectors is not null && triangle is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a renderer can be switched off, and a multiplot runs its steps before drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Renderers_CopeWithMissingParts()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            var plot = new Plot();
            _ = plot.Add.Marker(size, size);
            plot.RenderInMemory(SharedBranchContractCases.Side, SharedBranchContractCases.Side);
            var drawn = plot.RenderManager.RenderCount;
            plot.RenderManager.EnableRendering = false;
            plot.RenderInMemory(SharedBranchContractCases.Side, SharedBranchContractCases.Side);
            var skipped = plot.RenderManager.RenderCount == drawn;
            plot.Dispose();

            Multiplot multiplot = new();
            var ran = 0;
            CountingAction counting = new();
            multiplot.PreRenderActions.Add(counting);
            using var surface = Drawing.CreateSurface(SharedBranchContractCases.Side, SharedBranchContractCases.Side);
            PixelRect figure = new(0, SharedBranchContractCases.Side, SharedBranchContractCases.Side, 0);
            multiplot.Render(surface.Canvas, figure);
            ran += counting.Runs;
            return skipped && ran == 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks markers, pictures and text leave a mark, and a saved surface is a PNG file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarkersPicturesAndText_AreDrawn()
    {
        var checks = PropertyCheck.Holds(Rect, static rect =>
        {
            var middle = rect.Center;
            MarkerStyle marker = new(MarkerShape.FilledCircle, DrawingPrimitiveCases.Least) { FillColor = Colors.Black, LineColor = Colors.Black };
            Pixel[] pixels = [middle];
            uint[] argbs = [0xFF000000, 0xFF000000, 0xFF000000, 0xFF000000];
            using var bitmap = Drawing.BitmapFromArgbs(argbs, DrawingPrimitiveCases.Halves, DrawingPrimitiveCases.Halves);
            using var picture = SKImage.FromBitmap(bitmap);
            using Image image = new(bitmap);
            using var mask = Drawing.GetMaskColorFilter(Colors.Black, Colors.White);
            return mask is not null
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawMarker(canvas, paint, middle, marker))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawMarkers(canvas, paint, pixels, marker))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawMarkers(canvas, paint, (IReadOnlyList<Pixel>)pixels, marker, new Colormaps.Viridis()))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawImage(canvas, bitmap, rect, paint))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawImage(canvas, picture, rect, paint))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Drawing.DrawImage(canvas, image, rect, paint))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Inked(paint, () => Drawing.DrawText(canvas, "abc", middle, paint)))
                && DrawingPrimitiveCases.Marks((canvas, paint) => Inked(paint, () => DrawShaped(canvas, middle, paint)));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks drawing or filling a path of no points does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paths_OfNoPointsDrawNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.UInt, Gen.Bool, Drawn.Of), static input =>
        {
            var (argb, close) = input;
            using SKBitmap bitmap = new(ReportedFaultCases.Maximum, ReportedFaultCases.Maximum);
            using SKCanvas canvas = new(bitmap);
            using var paint = Paint.NewDisposablePaint();
            var color = Color.FromARGB(argb | Opaque);
            LineStyle line = new() { Width = 1, Color = color };
            FillStyle fill = new() { Color = color };
            Pixel[] none = [];
            Drawing.DrawPath(canvas, paint, none, line, close);
            Drawing.DrawPath(canvas, paint, none, line, "label", new(), close);
            Drawing.FillPath(canvas, paint, none, fill);
            Drawing.FillPath(canvas, paint, none, fill, new(0, ReportedFaultCases.Maximum, ReportedFaultCases.Maximum, 0));
            return bitmap.GetPixel(0, 0).Alpha == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares every pixel of a slice with the slice's geometry, apart from those too near an edge to tell.</summary>
    /// <param name="slice">The slice.</param>
    /// <param name="hole">The size of its hole, as a part of the whole.</param>
    /// <param name="fill">Fills the slice.</param>
    /// <returns>Whether they match.</returns>
    private static bool Fills(Slice slice, double hole, Action<SKCanvas, Paint, FillStyle, Slice> fill)
    {
        var pixels = Draw((canvas, paint, style) => fill(canvas, paint, style, slice), new FillStyle(Colors.Black));
        for (var index = 0; index < Size * Size; index++)
        {
            var isFilled = pixels[(index * BytesPerPixel) + BytesPerPixel - 1] > byte.MaxValue / EdgeMargin;
            var row = Math.DivRem(index, Size, out var column);
            if (slice.Contains(column + PixelCenter, row + PixelCenter, hole) is { } expected && expected != isFilled)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Draws on an empty canvas.</summary>
    /// <typeparam name="TStyle">The type of style.</typeparam>
    /// <param name="draw">Draws the shape.</param>
    /// <param name="style">The style.</param>
    /// <param name="scale">The scale of the canvas.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] Draw<TStyle>(Action<SKCanvas, Paint, TStyle> draw, TStyle style, float scale = 1)
    {
        using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear();
        canvas.Scale(scale);
        draw(canvas, paint, style);
        canvas.Flush();
        return bitmap.Bytes;
    }

    /// <summary>Checks nothing was drawn.</summary>
    /// <param name="picture">The bytes of the picture.</param>
    /// <returns>Whether every byte is zero.</returns>
    private static bool IsBlank(byte[] picture) => !picture.AsSpan().ContainsAnyExcept((byte)0);

    /// <summary>A slice of an oval.</summary>
    /// <param name="X">The horizontal position of its center.</param>
    /// <param name="Y">The vertical position of its center.</param>
    /// <param name="RadiusX">The horizontal radius.</param>
    /// <param name="RadiusY">The vertical radius.</param>
    /// <param name="Start">The angle of the first edge, in degrees.</param>
    /// <param name="Sweep">The angle to the second edge, in degrees.</param>
    private sealed record Slice(int X, int Y, int RadiusX, int RadiusY, int Start, int Sweep)
    {
        /// <summary>Gets the area around the oval.</summary>
        /// <param name="size">The size, as a part of the whole.</param>
        /// <returns>The area.</returns>
        internal PixelRect GetArea(double size)
        {
            var width = (float)(RadiusX * size);
            var height = (float)(RadiusY * size);
            return new(X - width, X + width, Y + height, Y - height);
        }

        /// <summary>Decides whether a position is in the slice.</summary>
        /// <param name="x">The horizontal position.</param>
        /// <param name="y">The vertical position.</param>
        /// <param name="hole">The size of the hole, as a part of the whole.</param>
        /// <returns>The answer, or <see langword="null"/> too near an edge to tell.</returns>
        internal bool? Contains(double x, double y, double hole)
        {
            var across = x - X;
            var down = y - Y;
            var distance = Math.Sqrt((across * across) + (down * down));
            var size = Math.Sqrt((across * across / (RadiusX * RadiusX)) + (down * down / (RadiusY * RadiusY)));
            var margin = EdgeMargin / Math.Min(RadiusX, RadiusY);
            var angle = Math.Atan2(down, across) * FullTurn / Math.Tau;
            var turned = (((angle - Math.Min(Start, Start + Sweep)) % FullTurn) + FullTurn) % FullTurn;
            var sweep = Math.Abs(Sweep);
            var fromEdge = Math.Min(Math.Min(turned, FullTurn - turned), Math.Abs(turned - sweep)) * Math.Tau / FullTurn * distance;
            return distance < EdgeMargin || fromEdge < EdgeMargin || Math.Abs(size - 1) < margin || Math.Abs(size - hole) < margin
                ? null
                : size < 1 && size > hole && turned < sweep;
        }
    }
}
