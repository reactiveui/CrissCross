// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.DataViews;
using CrissCross.Plot.Grids;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Panels;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Rendering;
using CrissCross.Plot.Reporting;
using CrissCross.Plot.Statistics;
using CrissCross.Plot.Testing;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.Triangulation;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Makes an object of a public type whose settings are checked.</summary>
internal static class SettingOwners
{
    /// <summary>The number of points in a source.</summary>
    private const int Count = 64;

    /// <summary>The maker of each type that can be made with no arguments.</summary>
    private static readonly Lazy<Dictionary<Type, Func<object>>> _plain = new(static () =>
    {
        var makers = new Dictionary<Type, Func<object>>();
        foreach (var make in PublicTypes.Plain)
        {
            _ = makers.TryAdd(make().GetType(), make);
        }

        return makers;
    });

    /// <summary>The first way of adding each type that goes on a plot.</summary>
    private static readonly Lazy<Dictionary<Type, Func<Plot, IPlottable>>> _plottables = new(static () =>
    {
        var makers = new Dictionary<Type, Func<Plot, IPlottable>>();
        foreach (var ways in PlottableCatalogue.Items.Values)
        {
            using var plot = new Plot();
            _ = makers.TryAdd(ways[0](plot).GetType(), ways[0]);
        }

        return makers;
    });

    /// <summary>The maker of each type that is made from other parts.</summary>
    private static readonly Dictionary<Type, Func<Plot, object>> _fromParts = new()
    {
        [typeof(AxisGradientColorPosition)] = static _ => new AxisGradientColorPosition(Colors.Red, 1),
        [typeof(AxisBase)] = static _ => new ForwardedCases.PlainPanelAxis(),
        [typeof(AxisLine)] = static _ => new ForwardedCases.PlainLine(),
        [typeof(AxisManager)] = static plot => plot.Axes,
        [typeof(AxisSpan)] = static _ => new ForwardedCases.PlainSpan(),
        [typeof(PanelBase)] = static _ => new ForwardedCases.PlainPanel(),
        [typeof(PieBase)] = static _ => new ForwardedCases.PlainPie(),
        [typeof(XAxisBase)] = static _ => new ForwardedCases.PlainHorizontal(),
        [typeof(YAxisBase)] = static _ => new ForwardedCases.PlainVertical(),
        [typeof(CacheScatterLimitsDecorator)] = static _ => new CacheScatterLimitsDecorator(new ScatterSourceCoordinatesList([])),
        [typeof(CanvasState)] = static _ => new CanvasState(new SKCanvas(new SKBitmap(1, 1))),
        [typeof(ColorBar)] = static plot => new ColorBar((IHasColorAxis)PlottableCatalogue.Items["Heatmap"][0](plot)),
        [typeof(CoordinateDataSource)] = static _ => new CoordinateDataSource([default]),
        [typeof(DataLoggerSource)] = static _ => new DataLoggerSource([]),
        [typeof(DataStreamerSource)] = static _ => new DataStreamerSource([0]),
        [typeof(DateTimeFixedInterval)] = static _ => new DateTimeFixedInterval(new TickGenerators.TimeUnits.Second()),
        [typeof(DefaultGrid)] = static plot => new DefaultGrid(plot.Axes.Bottom, plot.Axes.Left),
        [typeof(DraggablePlottableDecorator)] = static plot => new DraggablePlottableDecorator(plot.Add.Marker(0, 0)),
        [typeof(EdgeLine)] = static _ => new EdgeLine(new HorizontalEdge(new(0, 1)), new HorizontalEdge(new(0, 1)), 1),
        [typeof(EdgeLinePair)] = static _ => new EdgeLinePair(new HorizontalEdge(new(0, 1)), new HorizontalEdge(new(0, 1)), new HorizontalEdge(new(0, 1)), new HorizontalEdge(new(0, 1)), 1),
        [typeof(EvenlySpacedMinorTickGenerator)] = static _ => new EvenlySpacedMinorTickGenerator(1),
        [typeof(FastSignalSourceDouble)] = static _ => new FastSignalSourceDouble([1], 1),
        [typeof(FinancialTickGenerator)] = static _ => new FinancialTickGenerator((DateTimeOffset[])[]),
        [typeof(FractionalAutoScaler)] = static _ => new FractionalAutoScaler(),
        [typeof(Gradient)] = static _ => new Gradient(),
        [typeof(Histogram)] = static _ => Histogram.WithBinCount(Count, 0, 1),
        [typeof(Location)] = static _ => Location.Unspecified,
        [typeof(NumericFixedInterval)] = static _ => new NumericFixedInterval(),
        [typeof(Paint)] = static _ => Paint.NewDisposablePaint(),
        [typeof(Vertex)] = static _ => new Vertex(0, 1),
        [typeof(HittablePlottableDecorator)] = static plot => new HittablePlottableDecorator(plot.Add.HorizontalLine(0)),
        [typeof(LegendPanel)] = static plot => new LegendPanel(plot.Legend),
        [typeof(Legend)] = static plot => plot.Legend,
        [typeof(LockedHorizontal)] = static plot => new LockedHorizontal(plot.Axes.Bottom, 0, 1),
        [typeof(LockedVertical)] = static plot => new LockedVertical(plot.Axes.Left, 0, 1),
        [typeof(MaximumSpan)] = static plot => new MaximumSpan(plot.Axes.Bottom, plot.Axes.Left, 1, 1),
        [typeof(MinimumSpan)] = static plot => new MinimumSpan(plot.Axes.Bottom, plot.Axes.Left, 1, 1),
        [typeof(MirroredXAxis)] = static plot => new MirroredXAxis(plot.Axes.Bottom, null),
        [typeof(MirroredYAxis)] = static plot => new MirroredYAxis(plot.Axes.Left, null),
        [typeof(MouseDragPan)] = static _ => new MouseDragPan(StandardMouseButtons.Left),
        [typeof(MouseDragZoom)] = static _ => new MouseDragZoom(StandardMouseButtons.Right),
        [typeof(MouseWheelZoom)] = static _ => new MouseWheelZoom(StandardKeys.Shift, StandardKeys.Control),
        [typeof(PolarAxisCircle)] = static _ => new PolarAxisCircle(1),
        [typeof(PolarAxisSpoke)] = static _ => new PolarAxisSpoke(Angle.FromDegrees(1), 1),
        [typeof(PlotFigure)] = static plot => new PlotFigure(plot, "Title", "Description"),
        [typeof(RenderManager)] = static plot => plot.RenderManager,
        [typeof(ScatterSourceCoordinatesArray)] = static _ => new ScatterSourceCoordinatesArray([default]),
        [typeof(ScatterSourceCoordinatesList)] = static _ => new ScatterSourceCoordinatesList([default]),
        [typeof(ScatterSourceDoubleArray)] = static _ => new ScatterSourceDoubleArray([0], [0]),
        [typeof(SignalSourceDouble)] = static _ => new SignalSourceDouble([1], 1),
        [typeof(SignalXYSourceDoubleArray)] = static _ => new SignalXYSourceDoubleArray(Positions(), Positions()),
        [typeof(SmithChartAxis.RealTick)] = static _ => new SmithChartAxis.RealTick(1),
        [typeof(SmithChartAxis.ImaginaryTick)] = static _ => new SmithChartAxis.ImaginaryTick(1),
        [typeof(TriangularAxisCornerLabel)] = static _ => new TriangularAxisCornerLabel(Coordinates.Origin, "Corner"),
        [typeof(TriangularAxisEdge)] = static _ => new TriangularAxisEdge(new CoordinateLine(0, 0, 1, 1)),
        [typeof(UserInputProcessor)] = static _ => new UserInputProcessor(MockPlotControl.Create()),
        [typeof(VectorFieldDataSourceCoordinatesList)] = static _ => new VectorFieldDataSourceCoordinatesList([]),
        [typeof(Wipe)] = static plot => new Wipe(plot.Add.DataStreamer(1), true),
        [typeof(ZoomRectangle)] = static plot => new ZoomRectangle(plot),
    };

    /// <summary>Makes an object of a type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="plot">The plot that holds it, for a type that is added to one.</param>
    /// <returns>The new object.</returns>
    /// <exception cref="InvalidOperationException">There is no way to make the type.</exception>
    internal static object Make(Type type, Plot plot)
    {
        if (_plottables.Value.TryGetValue(type, out var add))
        {
            return add(plot);
        }

        if (_plain.Value.TryGetValue(type, out var make))
        {
            return make();
        }

        return _fromParts.TryGetValue(type, out var build) ? build(plot) : throw new InvalidOperationException($"No way to make {type.Name}.");
    }

    /// <summary>Makes enough positions for any index the settings choose.</summary>
    /// <returns>The positions, counting up.</returns>
    private static double[] Positions()
    {
        var positions = new double[Count];
        for (var index = 0; index < positions.Length; index++)
        {
            positions[index] = index;
        }

        return positions;
    }
}
