// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the bar, box and markers of a population stay in their own part of its width.</summary>
public sealed partial class PopulationSymbolPropertyTests
{
    /// <summary>The largest position, width and value.</summary>
    private const int Maximum = 20;

    /// <summary>Halves a width.</summary>
    private const double Half = 0.5;

    /// <summary>The largest rounding error allowed, in coordinates.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Makes a position, a width, and the part of the width that is used.</summary>
    private static readonly Gen<Drawn<int, double, double, HorizontalAlignment>> _layouts =
        Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Double[0.05, Maximum], Gen.Double[0.05, 1], Gen.Enum<HorizontalAlignment>(), Drawn.Of);

    /// <summary>Checks the bar and box take their fraction of the space for their side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BarAndBox_FillTheirSpace() =>
        await Assert.That(static () => Gen.Select(_layouts, Gen.Double[0, Maximum].Array[1, Maximum], Drawn.Of).Sample(static input =>
        {
            var (layout, values) = input;
            using var plot = new Plot();
            var symbol = plot.Add.Population(values, layout.First);
            symbol.Width = layout.Second;
            symbol.BarWidthFraction = layout.Third;
            symbol.BarAlignment = layout.Fourth;
            symbol.Box.IsVisible = true;
            plot.DrawLayout();
            var space = GetSpace(layout.First, layout.Second, layout.Fourth);
            return Math.Abs(symbol.Bar.Size - (space.Span * layout.Third)) < Tolerance
                && Math.Abs(symbol.Bar.Position - space.Center) < Tolerance
                && Math.Abs(symbol.Box.Width - symbol.Bar.Size) < Tolerance
                && Math.Abs(symbol.Box.Position - space.Center) < Tolerance
                && Math.Abs(symbol.Bar.Value - symbol.Population.Mean) < Tolerance;
        })).ThrowsNothing();

    /// <summary>Checks the box shows the chosen statistics.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Box_ShowsTheChosenStatistics()
    {
        var population = new Population([1, 0, Maximum]);
        var box = new Box();
        _ = PopulationSymbol.BoxValueConfigurator_MeanStdErrStDev(box, population);
        await Assert.That(box.BoxMiddle).IsEqualTo(population.Mean);
        await Assert.That(Math.Abs(box.BoxMax - box.BoxMin - (population.StandardError / Half))).IsLessThan(Tolerance);
        await Assert.That(box.WhiskerMin).IsEqualTo(population.Mean - population.StandardDeviation);
        await Assert.That(box.WhiskerMax).IsEqualTo(population.Mean + population.StandardDeviation);

        _ = PopulationSymbol.BoxValueConfigurator_MedianQuantileExtrema(box, population);
        await Assert.That(box.BoxMiddle).IsEqualTo(1D);
        await Assert.That(box.WhiskerMin).IsEqualTo(0D);
        await Assert.That(box.WhiskerMax).IsEqualTo((double)Maximum);
    }

    /// <summary>Checks unknown alignments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownAlignment_IsRefused()
    {
        Action<PopulationSymbol>[] changes =
        [
            static symbol => symbol.MarkerAlignment = (HorizontalAlignment)(-1),
            static symbol => symbol.BoxAlignment = (HorizontalAlignment)(-1),
        ];
        foreach (var change in changes)
        {
            using var plot = new Plot();
            change(plot.Add.Population([1]));
            await Assert.That(() => plot.DrawLayout()).Throws<ArgumentOutOfRangeException>();
        }
    }

    /// <summary>Checks overlays, populations and triangle axes report their settings and draw.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OverlaysAndPopulations_AreDrawn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Gen.Bool, Drawn.Of), static input =>
        {
            var (x, y, clockwise) = input;
            using var plot = new Plot();
            TINPlot mesh = new([new(0, 0, 0), new(PlottableMemberCases.Largest, 0, 1), new(0, PlottableMemberCases.Largest, x)]);
            plot.PlottableList.Add(mesh);
            var zoom = plot.ZoomRectangle;
            double[] sample = [x, y, x + y];
            var symbol = plot.Add.Population(sample, x);
            var phasor = plot.Add.Phasor();
            phasor.LabelStyle.ForeColor = Colors.Red;
            var triangle = plot.Add.TriangularAxis(clockwise);
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            zoom.MouseDown = new(PlottableMemberCases.Few, PlottableMemberCases.Few);
            zoom.MouseUp = new(PlottableMemberCases.Largest + PlottableMemberCases.Largest, PlottableMemberCases.Largest + PlottableMemberCases.Largest);
            zoom.IsVisible = true;

            Box box = new();
            Population values = new([x, y, x + y]);
            _ = PopulationSymbol.BoxValueConfigurator_MeanStdErrStDev(box, values);
            var mean = box.BoxMiddle ?? 0;
            _ = PopulationSymbol.BoxValueConfigurator_MedianQuantileExtrema(box, values);
            var median = box.BoxMiddle ?? 0;
            symbol.BoxValueConfig = PopulationSymbol.BoxValueConfigurator_MeanStdErrStDev;
            return mesh.IsVisible && mesh.Axes is not null && PlottableMemberCases.Paints(plot, mesh.Render) && PlottableMemberCases.Paints(plot, zoom.Render)
                && PlottableMemberCases.Near(mean, (x + y) * (double)PlottableMemberCases.Two / (PlottableMemberCases.Two + 1)) && median >= Math.Min(x, y) && median <= x + y
                && symbol.BoxValueConfig == PopulationSymbol.BoxValueConfigurator_MeanStdErrStDev
                && phasor.LabelStyle.ForeColor == Colors.Red && triangle.Clockwise == clockwise && triangle.Right is not null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the space for one side of a symbol.</summary>
    /// <param name="x">The center of the symbol.</param>
    /// <param name="width">The width of the symbol.</param>
    /// <param name="alignment">The side.</param>
    /// <returns>The space.</returns>
    private static CoordinateRange GetSpace(double x, double width, HorizontalAlignment alignment) => new(
        alignment is HorizontalAlignment.Right ? x : x - (width * Half),
        alignment is HorizontalAlignment.Left ? x : x + (width * Half));
}
