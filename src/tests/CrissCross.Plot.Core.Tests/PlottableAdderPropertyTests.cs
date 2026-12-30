// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using Amber = CrissCross.Plot.Palettes.Amber;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ways of adding things to a plot keep what they are given.</summary>
public sealed partial class PlottableAdderPropertyTests
{
    /// <summary>The largest number tried.</summary>
    private const int Maximum = 10;

    /// <summary>The width and height of each drawing.</summary>
    private const int Size = 300;

    /// <summary>The number of values in each radar series.</summary>
    private const int Spokes = 3;

    /// <summary>The degrees of a full turn.</summary>
    private const int FullTurn = 360;

    /// <summary>The rounding allowed at the edge of limits.</summary>
    private const double Slack = 0.001;

    /// <summary>Two places in order.</summary>
    private static readonly Gen<Spot> _spots = Gen.Select(Gen.Int[1, Maximum], Gen.Int[1, Maximum], Gen.Int[1, Maximum], Gen.Int[1, Maximum], Drawn.Of)
        .Select(static input => new Spot(input.First, input.Second, input.Third, input.Fourth));

    /// <summary>Checks a chosen color is used, and another is picked when none is chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colors_AreTakenOrPicked()
    {
        var number = Gen.Int[-Maximum, Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, Gen.UInt, Gen.Bool, Drawn.Of), static input =>
        {
            var (x, y, argb, chooses) = input;
            using var plot = new Plot();
            Color? color = chooses ? Color.FromARGB(argb) : null;
            double[] xs = [x, x + 1];
            double[] ys = [y, y + 1];
            Coordinates[] points = [new(x, y), new(x + 1, y + 1)];
            var used = new[]
            {
                plot.Add.Marker(x, y, MarkerShape.FilledSquare, Maximum, color).Color,
                plot.Add.Markers(xs, ys, MarkerShape.FilledSquare, Maximum, color).Color,
                plot.Add.Markers(points, MarkerShape.FilledSquare, Maximum, color).Color,
                plot.Add.Markers(new List<Coordinates>(points), MarkerShape.FilledSquare, Maximum, color).Color,
                plot.Add.SignalXY(xs, ys, color).Color,
                plot.Add.HorizontalSpan(x, x + 1, color).FillStyle.Color,
                plot.Add.VerticalSpan(y, y + 1, color).FillStyle.Color,
            };
            var taken = color is not { } chosen || Array.TrueForAll(used, value => value.Red == chosen.Red && value.Green == chosen.Green && value.Blue == chosen.Blue);
            var bracket = plot.Add.Bracket(x, y, x + 1, y + 1);
            CoordinateLine line = new(points[0], points[1]);
            var named = plot.Add.Bracket(line, "named");
            var text = plot.Add.Text(null!, x, y);
            var tip = plot.Add.Tooltip(x, y, "tip", x + 1, y + 1);
            return taken && bracket.Point1 == points[0] && bracket.Point2 == points[1] && bracket.Text.Length == 0 && named.Text == "named"
                && text.LabelText.Length == 0 && text.Location == points[0] && tip.TipLocation == points[0] && tip.LabelLocation == points[1];
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks two lines of background text share the background, and a legend panel can be added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Annotations_AreLaidOut()
    {
        using var plot = new Plot();
        var (first, second) = plot.Add.BackgroundText("first", "second");
        var legend = plot.Add.Legend();
        var without = plot.GetImage(Size, Size).GetImageBytes();

        await Assert.That(Drawn.Of(first.Alignment, second.Alignment)).IsEqualTo(Drawn.Of(Alignment.LowerCenter, Alignment.UpperCenter));
        await Assert.That(Drawn.Of(first.LabelText, second.LabelText)).IsEqualTo(Drawn.Of("first", "second"));
        await Assert.That(legend.IsVisible).IsTrue();
        await Assert.That(without).IsNotEmpty();
        await Assert.That(() => plot.Add.Bars([1D, 1D], [1D])).Throws<ArgumentException>();
    }

    /// <summary>Checks a radar takes series of one length, and refuses anything else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Radar_NeedsSeriesOfOneLength()
    {
        var series = Gen.Int[1, Maximum].Array[Spokes].Array[1, Spokes];

        var checks = PropertyCheck.HoldsForSlowRule(series, static input =>
        {
            var values = Array.ConvertAll(input, static row => Array.ConvertAll(row, static value => (double)value));
            using var plot = new Plot();
            var radar = plot.Add.Radar((IEnumerable<IEnumerable<double>>)values);
            var drawn = plot.GetImage(Size, Size).GetImageBytes();
            radar.IsVisible = false;
            var hidden = plot.GetImage(Size, Size).GetImageBytes();
            return radar.Series.Count == values.Length && !drawn.AsSpan().SequenceEqual(hidden);
        });

        await Assert.That(checks).IsGreaterThan(0);

        var lengths = Gen.Int[0, Spokes].Array[0, Spokes];
        var refusals = PropertyCheck.HoldsForSlowRule(lengths, static input =>
        {
            var series = new IEnumerable<double>[input.Length];
            var wanted = input.Length == 0;
            for (var index = 0; index < input.Length; index++)
            {
                series[index] = new double[input[index]];
                wanted |= input[index] == 0 || input[index] != input[0];
            }

            using var plot = new Plot();
            try
            {
                _ = plot.Add.Radar(series);
                return !wanted;
            }
            catch (InvalidOperationException)
            {
                return wanted;
            }
        });
        await Assert.That(refusals).IsGreaterThan(0);

        using var empty = new Plot();
        var bare = empty.Add.Radar();
        await Assert.That(bare.Series).IsEmpty();
        _ = empty.GetImage(Size, Size);
        IEnumerable<double>[] none = [];
        IEnumerable<double>[] blank = [[]];
        IEnumerable<double>[] ragged = [[1], [1, 1]];
        IEnumerable<double>[] gap = [[1, double.NaN]];
        await Assert.That(() => empty.Add.Radar(none)).Throws<InvalidOperationException>();
        await Assert.That(() => empty.Add.Radar(blank)).Throws<InvalidOperationException>();
        await Assert.That(() => empty.Add.Radar(ragged)).Throws<InvalidOperationException>();

        var unknown = empty.Add.Radar(gap);
        await Assert.That(unknown.Series).Count().IsEqualTo(1);
    }

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new PlottableAdder(new Plot()),
                SettingCheck.Of<PlottableAdder, IPalette>(
                    nameof(PlottableAdder.Palette),
                    Gen.Const(static () => (IPalette)new Amber()),
                    static (owner, value) => owner.Palette = value,
                    static owner => owner.Palette)) > 0).IsTrue();

    /// <summary>Checks each line, shape and mark is added once and its limits reach the points it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShapesAndMarks_AreAddedWhereTheyWereAsked()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Shapes().Length - 1], _spots, Drawn.Of), static input =>
        {
            var (which, spot) = input;
            return Lands(Shapes()[which], spot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each plot of a series is added once and its limits reach the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Series_AreAddedOverTheirData()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Series().Length - 1], _spots, Drawn.Of), static input =>
        {
            var (which, spot) = input;
            return Lands(Series()[which], spot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot adds the parts it names, removes by type, saves and gives its control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Plots_AddRemoveAndSaveParts()
    {
        var folder = Directory.CreateTempSubdirectory();
        var path = Path.Combine(folder.FullName, "plot.png");
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, PartCases.Most], count =>
        {
            var plot = new Plot();
            PlottableAdder adder = new(plot);
            var first = adder.GetNextColor(false);
            var taken = adder.GetNextColor();
            var legend = adder.Legend();
            var (line1, line2) = adder.BackgroundText("one", "two", Colors.Red, count, count);
            var heatmap = adder.Heatmap(new RectangularGrid<double>([[0, 1], [1, 0]]));
            var bar = adder.ColorBar(heatmap, Edge.Left);
            var control = MockPlotControl.Create();
            var ok = ReferenceEquals(adder.Plot, plot) && first.Equals(taken) && legend.IsVisible && !ReferenceEquals(legend, plot.Legend) && line1 is not null && line2 is not null
                && ReferenceEquals(bar.Source, heatmap) && plot.PlotControl is null && control.Plot.PlotControl is not null;

            var saved = plot.Save(path, PartCases.Side, PartCases.Side);
            ok &= saved.Path == path && saved.FileSize > 0;
            var kind = count > 0 ? typeof(Annotation) : typeof(Heatmap);
            plot.Remove(kind);
            var left = 0;
            foreach (var item in plot.PlottableList)
            {
                left += item is Annotation ? 1 : 0;
            }

            plot.Dispose();
            return ok && left == 0;
        });
        folder.Delete(true);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the ways to add lines, shapes and marks, each with the points its limits must reach.</summary>
    /// <returns>The ways.</returns>
    private static Placement[] Shapes() =>
    [
        new(nameof(PlottableAdder.Arrow), static (add, s) => add.Arrow(s.Low, s.High), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.Bar), static (add, s) => add.Bar(s.X1, s.Y1), static s => [new(s.X1, 0), s.Low]),
        new(nameof(PlottableAdder.Box), static (add, s) => add.Box(new() { Position = s.X1, WhiskerMin = s.Y1, WhiskerMax = s.Y2 }), static s => [s.Low, new(s.X1, s.Y2)]),
        new(nameof(PlottableAdder.Boxes), static (add, s) => add.Boxes([new() { Position = s.X1, WhiskerMin = s.Y1, WhiskerMax = s.Y2 }]), static s => [s.Low, new(s.X1, s.Y2)]),
        new(nameof(PlottableAdder.Bracket), static (add, s) => add.Bracket(s.Low, s.High), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.Callout), static (add, s) => add.Callout("note", s.Low, s.High), static s => [s.High]),
        new(nameof(PlottableAdder.Circle), static (add, s) => add.Circle(s.Low, s.Width), static s => [new(s.X1 - s.Width, s.Y1), new(s.X1, s.Y1 + s.Width)]),
        new(nameof(PlottableAdder.Ellipse), static (add, s) => add.Ellipse(s.Low, s.Width, s.Height), static s => [new(s.X1 + s.Width, s.Y1), new(s.X1, s.Y1 - s.Height)]),
        new(nameof(PlottableAdder.Arc), static (add, s) => add.Arc(s.Low, s.Width, Angle.FromDegrees(0), Angle.FromDegrees(FullTurn)), static s => [new(s.X1 + s.Width, s.Y1)]),
        new(
            nameof(PlottableAdder.EllipticalArc),
            static (add, s) => add.EllipticalArc(s.Low, s.Width, s.Height, Angle.FromDegrees(0), Angle.FromDegrees(FullTurn)),
            static s => [new(s.X1, s.Y1 + s.Height)]),
        new(nameof(PlottableAdder.CircleSector), static (add, s) => add.CircleSector(s.Low, s.Width, Angle.FromDegrees(0), Angle.FromDegrees(FullTurn)), static s => [new(s.X1 - s.Width, s.Y1)]),
        new(
            nameof(PlottableAdder.EllipticalSector),
            static (add, s) => add.EllipticalSector(s.Low, s.Width, s.Height, Angle.FromDegrees(0), Angle.FromDegrees(FullTurn)),
            static s => [new(s.X1, s.Y1 - s.Height)]),
        new(nameof(PlottableAdder.Line), static (add, s) => add.Line(s.Low, s.High), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.Rectangle), static (add, s) => add.Rectangle(s.X1, s.X2, s.Y1, s.Y2), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.Polygon), static (add, s) => add.Polygon([s.Low, new(s.X2, s.Y1), s.High]), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.InteractiveHorizontalLineSegment), static (add, s) => add.InteractiveHorizontalLineSegment(s.X1, s.X2, s.Y1), static s => [s.Low, new(s.X2, s.Y1)]),
        new(nameof(PlottableAdder.InteractiveVerticalLineSegment), static (add, s) => add.InteractiveVerticalLineSegment(s.X1, s.Y1, s.Y2), static s => [s.Low, new(s.X1, s.Y2)]),
        new(nameof(PlottableAdder.InteractiveLineSegment), static (add, s) => add.InteractiveLineSegment(new(s.Low, s.High)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.InteractiveTrendLine), static (add, s) => add.InteractiveTrendLine(new(s.Low, s.High)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.InteractiveRectangle), static (add, s) => add.InteractiveRectangle(new(s.X1, s.X2, s.Y1, s.Y2)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.InteractiveMarker), static (add, s) => add.InteractiveMarker(s.Low), static s => [s.Low]),
        new(nameof(PlottableAdder.InteractiveHorizontalLine), static (add, s) => add.InteractiveHorizontalLine(s.Y1), static s => [s.Low]),
        new(nameof(PlottableAdder.InteractiveVerticalLine), static (add, s) => add.InteractiveVerticalLine(s.X1), static s => [s.Low]),
        new(nameof(PlottableAdder.InteractiveHorizontalSpan), static (add, s) => add.InteractiveHorizontalSpan(s.X1, s.X2), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.InteractiveVerticalSpan), static (add, s) => add.InteractiveVerticalSpan(s.Y1, s.Y2), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.HorizontalLine), static (add, s) => add.HorizontalLine(s.Y1), static s => [s.Low]),
        new(nameof(PlottableAdder.VerticalLine), static (add, s) => add.VerticalLine(s.X1), static s => [s.Low]),
        new(nameof(PlottableAdder.ImageRect), static (add, s) => add.ImageRect(new(1, 1, Colors.Red), new(s.X1, s.X2, s.Y1, s.Y2)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.ImageMarker), static (add, s) => add.ImageMarker(s.Low, new(1, 1, Colors.Red)), static s => [s.Low]),
        new(nameof(PlottableAdder.ScaleBar), static (add, s) => add.ScaleBar(s.Width, s.Height), static _ => []),
        new(nameof(PlottableAdder.SmithChartAxis), static (add, _) => add.SmithChartAxis(), static _ => []),
        new(nameof(PlottableAdder.TriangularAxis), static (add, _) => add.TriangularAxis(), static _ => []),
        new(nameof(PlottableAdder.PolarAxis), static (add, s) => add.PolarAxis(s.Width), static _ => [Coordinates.Origin]),
    ];

    /// <summary>Gets the ways to add plots of data, each with the points its limits must reach.</summary>
    /// <returns>The ways.</returns>
    private static Placement[] Series() =>
    [
        new(nameof(PlottableAdder.Scatter), static (add, s) => add.Scatter(Two(s.X1, s.X2), Two(s.Y1, s.Y2)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.ScatterLine), static (add, s) => add.ScatterLine(Both(s)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.ScatterPoints), static (add, s) => add.ScatterPoints(Two(s.X1, s.X2), Two(s.Y1, s.Y2)), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.Signal), static (add, s) => add.Signal([s.Y1, s.Y2]), static s => [new(0, s.Y1), new(1, s.Y2)]),
        new(nameof(PlottableAdder.DataLogger), static (add, s) => add.DataLogger([s.Low, s.High]), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.DataStreamerXY), static (add, _) => add.DataStreamerXY(Maximum), static _ => []),
        new(nameof(PlottableAdder.ErrorBar), static (add, s) => add.ErrorBar([s.X1], [s.Y1], [s.Height]), static s => [new(s.X1, s.Y1 - s.Height), new(s.X1, s.Y1 + s.Height)]),
        new(nameof(PlottableAdder.FillY), static (add, s) => add.FillY([s.X1, s.X2], [s.Y1, s.Y1], [s.Y2, s.Y2]), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.Function), static (add, _) => add.Function(Math.Sin), static _ => []),
        new(nameof(PlottableAdder.Histogram), static (add, s) => add.Histogram(Statistics.Histogram.WithBinCount(Spokes, [s.X1, s.X2])), static s => [new(s.X1, 0), new(s.X2, 0)]),
        new(nameof(PlottableAdder.Lollipop), static (add, s) => add.Lollipop([s.Low, s.High]), static s => [s.Low, s.High]),
        new(nameof(PlottableAdder.OHLC), static (add, s) => add.OHLC([Price(s)]), static s => [new(s.Start, s.Y1), new(s.Start, s.Y2)]),
        new(nameof(PlottableAdder.Candlestick), static (add, s) => add.Candlestick(Prices(s)), static s => [new(s.Start, s.Y1), new(s.Start, s.Y2)]),
        new(nameof(PlottableAdder.Population), static (add, s) => add.Population([s.Y1, s.Y2], s.X1), static s => [s.Low, new(s.X1, s.Y2)]),
        new(nameof(PlottableAdder.Ranges), static (add, s) => add.Ranges([new("a", new CoordinateRange(s.Y1, s.Y2))]), static s => [new(0, s.Y1), new(0, s.Y2)]),
        new(nameof(PlottableAdder.StackedRanges), static (add, s) => add.StackedRanges([new("a", [s.Y1, s.Y2])])[0], static s => [new(0, s.Y1), new(0, s.Y2)]),
        new(nameof(PlottableAdder.VectorField), static (add, s) => add.VectorField([new(s.Low, System.Numerics.Vector2.One)]), static s => [s.Low]),
        new(nameof(PlottableAdder.Phasor), static (add, s) => add.Phasor([new PolarCoordinates(s.Width, Angle.FromDegrees(0))]), static s => [new(s.Width, 0)]),
        new(nameof(PlottableAdder.Pie), static (add, s) => add.Pie([s.Width, s.Height]), static _ => [Coordinates.Origin]),
        new(nameof(PlottableAdder.Coxcomb), static (add, s) => add.Coxcomb([s.Width, s.Height]), static _ => [Coordinates.Origin]),
        new(nameof(PlottableAdder.RadialGaugePlot), static (add, s) => add.RadialGaugePlot([s.Width]), static _ => [Coordinates.Origin]),
        new(
            nameof(PlottableAdder.ContourLines),
            static (add, s) => add.ContourLines([new(s.X1, s.Y1, 0), new(s.X2, s.Y1, 1), new(s.X1, s.Y2, 1), new(s.X2, s.Y2, 0)]),
            static s => [s.Low, s.High]),
    ];

    /// <summary>Makes an array of two numbers.</summary>
    /// <param name="first">The first.</param>
    /// <param name="second">The second.</param>
    /// <returns>The array.</returns>
    private static double[] Two(double first, double second) => [first, second];

    /// <summary>Gets both places.</summary>
    /// <param name="spot">The numbers chosen.</param>
    /// <returns>The places.</returns>
    private static Coordinates[] Both(Spot spot) => [spot.Low, spot.High];

    /// <summary>Gets one period of prices in an array.</summary>
    /// <param name="spot">The numbers chosen.</param>
    /// <returns>The prices.</returns>
    private static OHLC[] Prices(Spot spot) => [Price(spot)];

    /// <summary>Makes one period of prices whose low and high are the two heights.</summary>
    /// <param name="spot">The numbers chosen.</param>
    /// <returns>The prices.</returns>
    private static OHLC Price(Spot spot) => new(spot.Y1, spot.Y2, spot.Y1, spot.Y2, DateTime.FromOADate(spot.Start), TimeSpan.FromDays(1));

    /// <summary>Adds one item and checks it is the only one, was returned and reaches its points.</summary>
    /// <param name="placement">The way to add it.</param>
    /// <param name="spot">The numbers chosen.</param>
    /// <returns>Whether it does.</returns>
    /// <exception cref="InvalidOperationException">The item is not where it was asked for.</exception>
    private static bool Lands(Placement placement, Spot spot)
    {
        using var plot = new Plot();
        var item = placement.Add(plot.Add, spot);
        var limits = item.GetAxisLimits();
        if (plot.PlottableList.Count != 1 || !ReferenceEquals(plot.PlottableList[0], item))
        {
            throw new InvalidOperationException($"{placement.Name} was not added once");
        }

        foreach (var point in placement.Reaches(spot))
        {
            var across = double.IsNaN(limits.Left) || (limits.Left - Slack <= point.X && point.X <= limits.Right + Slack);
            var up = double.IsNaN(limits.Bottom) || (limits.Bottom - Slack <= point.Y && point.Y <= limits.Top + Slack);
            if (!across || !up)
            {
                throw new InvalidOperationException($"{placement.Name} has limits {limits.Left} {limits.Right} {limits.Bottom} {limits.Top} which miss {point.X} {point.Y}");
            }
        }

        return true;
    }

    /// <summary>A way to add one item.</summary>
    /// <param name="Name">The name of the method.</param>
    /// <param name="Add">Adds it.</param>
    /// <param name="Reaches">The points its limits must reach.</param>
    private sealed record Placement(string Name, Func<PlottableAdder, Spot, IPlottable> Add, Func<Spot, Coordinates[]> Reaches);

    /// <summary>Two places, the first below and to the left of the second.</summary>
    /// <param name="X1">The left.</param>
    /// <param name="Y1">The bottom.</param>
    /// <param name="Width">The distance across.</param>
    /// <param name="Height">The distance up.</param>
    private sealed record Spot(double X1, double Y1, double Width, double Height)
    {
        /// <summary>A day of the calendar well after its start.</summary>
        private const int FirstDay = 45_000;

        /// <summary>Gets the right.</summary>
        public double X2 => X1 + Width;

        /// <summary>Gets the top.</summary>
        public double Y2 => Y1 + Height;

        /// <summary>Gets a day far enough from the start of the calendar.</summary>
        public double Start => FirstDay + X1;

        /// <summary>Gets the lower left place.</summary>
        public Coordinates Low => new(X1, Y1);

        /// <summary>Gets the upper right place.</summary>
        public Coordinates High => new(X2, Y2);
    }
}
