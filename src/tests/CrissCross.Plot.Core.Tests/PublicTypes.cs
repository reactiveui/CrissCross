// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Algae = CrissCross.Plot.Colormaps.Algae;
using Amber = CrissCross.Plot.Palettes.Amber;
using Amp = CrissCross.Plot.Colormaps.Amp;
using Annotation = CrissCross.Plot.Plottables.Annotation;
using ApplyAxisRulesAfterLayout = CrissCross.Plot.Rendering.RenderActions.ApplyAxisRulesAfterLayout;
using ApplyAxisRulesBeforeLayout = CrissCross.Plot.Rendering.RenderActions.ApplyAxisRulesBeforeLayout;
using Arrow = CrissCross.Plot.Plottables.Arrow;
using Arrowhead = CrissCross.Plot.ArrowShapes.Arrowhead;
using ArrowheadLine = CrissCross.Plot.ArrowShapes.ArrowheadLine;
using Aurora = CrissCross.Plot.Palettes.Aurora;
using AutoScaleUnsetAxes = CrissCross.Plot.Rendering.RenderActions.AutoScaleUnsetAxes;
using Automatic = CrissCross.Plot.LayoutEngines.Automatic;
using Balance = CrissCross.Plot.Colormaps.Balance;
using Benchmark = CrissCross.Plot.Plottables.Benchmark;
using Bitmap = CrissCross.Plot.Plottables.Heatmap.RenderStrategies.Bitmap;
using Blues = CrissCross.Plot.Colormaps.Blues;
using BottomAxis = CrissCross.Plot.AxisPanels.BottomAxis;
using Bracket = CrissCross.Plot.Plottables.Bracket;
using Building = CrissCross.Plot.Palettes.Building;
using CalculateLayout = CrissCross.Plot.Rendering.RenderActions.CalculateLayout;
using Callout = CrissCross.Plot.Plottables.Callout;
using Category10 = CrissCross.Plot.Palettes.Category10;
using Category20 = CrissCross.Plot.Palettes.Category20;
using Centisecond = CrissCross.Plot.TickGenerators.TimeUnits.Centisecond;
using Checker = CrissCross.Plot.Hatches.Checker;
using Chevron = CrissCross.Plot.ArrowShapes.Chevron;
using CircularStarAxis = CrissCross.Plot.StarAxes.CircularStarAxis;
using ClearCanvas = CrissCross.Plot.Rendering.RenderActions.ClearCanvas;
using ColorblindFriendly = CrissCross.Plot.Palettes.ColorblindFriendly;
using ColorblindFriendlyDark = CrissCross.Plot.Palettes.ColorblindFriendlyDark;
using Columns = CrissCross.Plot.MultiplotLayouts.Columns;
using ContinuouslyAutoscale = CrissCross.Plot.Rendering.RenderActions.ContinuouslyAutoscale;
using ContourLines = CrissCross.Plot.Plottables.ContourLines;
using Crosshair = CrissCross.Plot.Plottables.Crosshair;
using CubicSpline = CrissCross.Plot.PathStrategies.CubicSpline;
using Curl = CrissCross.Plot.Colormaps.Curl;
using CustomGrid = CrissCross.Plot.MultiplotLayouts.CustomGrid;
using DarkPastel = CrissCross.Plot.Palettes.DarkPastel;
using DateTimeAutomatic = CrissCross.Plot.TickGenerators.DateTimeAutomatic;
using DateTimeManual = CrissCross.Plot.TickGenerators.DateTimeManual;
using DateTimeXAxis = CrissCross.Plot.AxisPanels.DateTimeXAxis;
using Day = CrissCross.Plot.TickGenerators.TimeUnits.Day;
using DecimalTickSpacingCalculator = CrissCross.Plot.TickGenerators.DecimalTickSpacingCalculator;
using Decisecond = CrissCross.Plot.TickGenerators.TimeUnits.Decisecond;
using Deep = CrissCross.Plot.Colormaps.Deep;
using Delta = CrissCross.Plot.Colormaps.Delta;
using Dense = CrissCross.Plot.Colormaps.Dense;
using Diff = CrissCross.Plot.Colormaps.Diff;
using Dots = CrissCross.Plot.Hatches.Dots;
using Double = CrissCross.Plot.ArrowShapes.Double;
using DoubleLine = CrissCross.Plot.ArrowShapes.DoubleLine;
using DraggableRows = CrissCross.Plot.MultiplotLayouts.DraggableRows;
using Ellipse = CrissCross.Plot.Plottables.Ellipse;
using EmptyTickGenerator = CrissCross.Plot.TickGenerators.EmptyTickGenerator;
using ExecutePlottableAxisManagers = CrissCross.Plot.Rendering.RenderActions.ExecutePlottableAxisManagers;
using FillY = CrissCross.Plot.Plottables.FillY;
using FixedWidth = CrissCross.Plot.AxisLimitManagers.FixedWidth;
using Frost = CrissCross.Plot.Palettes.Frost;
using Full = CrissCross.Plot.AxisLimitManagers.Full;
using Grayscale = CrissCross.Plot.Colormaps.Grayscale;
using GrayscaleReversed = CrissCross.Plot.Colormaps.GrayscaleReversed;
using Greens = CrissCross.Plot.Colormaps.Greens;
using Haline = CrissCross.Plot.Colormaps.Haline;
using HatchesGrid = CrissCross.Plot.Hatches.Grid;
using HorizontalLine = CrissCross.Plot.Plottables.HorizontalLine;
using HorizontalSpan = CrissCross.Plot.Plottables.HorizontalSpan;
using Hour = CrissCross.Plot.TickGenerators.TimeUnits.Hour;
using HtmlReport = CrissCross.Plot.Reporting.HtmlReport;
using ITimeUnit = CrissCross.Plot.TickGenerators.ITimeUnit;
using Ice = CrissCross.Plot.Colormaps.Ice;
using ImageMarker = CrissCross.Plot.Plottables.ImageMarker;
using ImageRect = CrissCross.Plot.Plottables.ImageRect;
using Inferno = CrissCross.Plot.Colormaps.Inferno;
using InteractiveHorizontalLine = CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalLine;
using InteractiveHorizontalLineSegment = CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalLineSegment;
using InteractiveHorizontalSpan = CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalSpan;
using InteractiveLineSegment = CrissCross.Plot.Plottables.Interactive.InteractiveLineSegment;
using InteractiveMarker = CrissCross.Plot.Plottables.Interactive.InteractiveMarker;
using InteractiveRectangle = CrissCross.Plot.Plottables.Interactive.InteractiveRectangle;
using InteractiveTrendLine = CrissCross.Plot.Plottables.Interactive.InteractiveTrendLine;
using InteractiveVerticalLine = CrissCross.Plot.Plottables.Interactive.InteractiveVerticalLine;
using InteractiveVerticalLineSegment = CrissCross.Plot.Plottables.Interactive.InteractiveVerticalLineSegment;
using InteractiveVerticalSpan = CrissCross.Plot.Plottables.Interactive.InteractiveVerticalSpan;
using IsoLines = CrissCross.Plot.Plottables.IsoLines;
using Jet = CrissCross.Plot.Colormaps.Jet;
using KeyboardPanAndZoom = CrissCross.Plot.Interactivity.UserActionResponses.KeyboardPanAndZoom;
using KeyboardState = CrissCross.Plot.Interactivity.KeyboardState;
using LeftAxis = CrissCross.Plot.AxisPanels.LeftAxis;
using LeftAxisWithSubtitle = CrissCross.Plot.AxisPanels.Experimental.LeftAxisWithSubtitle;
using Light = CrissCross.Plot.PlotStyles.Light;
using LightOcean = CrissCross.Plot.Palettes.LightOcean;
using LightSpectrum = CrissCross.Plot.Palettes.LightSpectrum;
using LinePlot = CrissCross.Plot.Plottables.LinePlot;
using LogDecadeMinorTickGenerator = CrissCross.Plot.TickGenerators.LogDecadeMinorTickGenerator;
using LogMinorTickGenerator = CrissCross.Plot.TickGenerators.LogMinorTickGenerator;
using Magma = CrissCross.Plot.Colormaps.Magma;
using Marker = CrissCross.Plot.Plottables.Marker;
using Matter = CrissCross.Plot.Colormaps.Matter;
using MellowRainbow = CrissCross.Plot.Colormaps.MellowRainbow;
using Microcharts = CrissCross.Plot.Palettes.Microcharts;
using Millisecond = CrissCross.Plot.TickGenerators.TimeUnits.Millisecond;
using Minute = CrissCross.Plot.TickGenerators.TimeUnits.Minute;
using MockPlotControl = CrissCross.Plot.Testing.MockPlotControl;
using Month = CrissCross.Plot.TickGenerators.TimeUnits.Month;
using Months = CrissCross.Plot.TickGenerators.Financial.Months;
using MonthsAndMondays = CrissCross.Plot.TickGenerators.Financial.MonthsAndMondays;
using NamedColorsBase = CrissCross.Plot.NamedColors.NamedColorsBase;
using Nero = CrissCross.Plot.Palettes.Nero;
using None = CrissCross.Plot.TickGenerators.Financial.None;
using Nord = CrissCross.Plot.Palettes.Nord;
using Normal = CrissCross.Plot.Palettes.Normal;
using NumericAutomatic = CrissCross.Plot.TickGenerators.NumericAutomatic;
using NumericManual = CrissCross.Plot.TickGenerators.NumericManual;
using OneHalf = CrissCross.Plot.Palettes.OneHalf;
using OneHalfDark = CrissCross.Plot.Palettes.OneHalfDark;
using Oxy = CrissCross.Plot.Colormaps.Oxy;
using PalettesDark = CrissCross.Plot.Palettes.Dark;
using PastelWheel = CrissCross.Plot.Palettes.PastelWheel;
using Pentagon = CrissCross.Plot.ArrowShapes.Pentagon;
using Penumbra = CrissCross.Plot.Palettes.Penumbra;
using Phase = CrissCross.Plot.Colormaps.Phase;
using Phasor = CrissCross.Plot.Plottables.Phasor;
using Plasma = CrissCross.Plot.Colormaps.Plasma;
using PlotCollection = CrissCross.Plot.Reporting.PlotCollection;
using PlotPlot = CrissCross.Plot.Plot;
using PlotStylesDark = CrissCross.Plot.PlotStyles.Dark;
using PolarAxis = CrissCross.Plot.Plottables.PolarAxis;
using PolarNight = CrissCross.Plot.Palettes.PolarNight;
using PolygonalStarAxis = CrissCross.Plot.StarAxes.PolygonalStarAxis;
using PreRenderLock = CrissCross.Plot.Rendering.RenderActions.PreRenderLock;
using QuadHalfPoint = CrissCross.Plot.PathStrategies.QuadHalfPoint;
using Radar = CrissCross.Plot.Plottables.Radar;
using Rain = CrissCross.Plot.Colormaps.Rain;
using Rectangle = CrissCross.Plot.Plottables.Rectangle;
using Rectangles = CrissCross.Plot.Plottables.Heatmap.RenderStrategies.Rectangles;
using Redness = CrissCross.Plot.Palettes.Redness;
using RegenerateTicks = CrissCross.Plot.Rendering.RenderActions.RegenerateTicks;
using RenderBenchmark = CrissCross.Plot.Rendering.RenderActions.RenderBenchmark;
using RenderBorders = CrissCross.Plot.Rendering.RenderActions.RenderBorders;
using RenderDataBackground = CrissCross.Plot.Rendering.RenderActions.RenderDataBackground;
using RenderFigureBackground = CrissCross.Plot.Rendering.RenderActions.RenderFigureBackground;
using RenderGridsAbovePlottables = CrissCross.Plot.Rendering.RenderActions.RenderGridsAbovePlottables;
using RenderGridsBelowPlottables = CrissCross.Plot.Rendering.RenderActions.RenderGridsBelowPlottables;
using RenderLegends = CrissCross.Plot.Rendering.RenderActions.RenderLegends;
using RenderPanels = CrissCross.Plot.Rendering.RenderActions.RenderPanels;
using RenderPlottables = CrissCross.Plot.Rendering.RenderActions.RenderPlottables;
using RenderPlottablesLast = CrissCross.Plot.Rendering.RenderActions.RenderPlottablesLast;
using RenderStartingEvent = CrissCross.Plot.Rendering.RenderActions.RenderStartingEvent;
using RenderZoomRectangle = CrissCross.Plot.Rendering.RenderActions.RenderZoomRectangle;
using ReplaceNullAxesWithDefaults = CrissCross.Plot.Rendering.RenderActions.ReplaceNullAxesWithDefaults;
using RestoreGLState = CrissCross.Plot.Rendering.RenderActions.RestoreGLState;
using RightAxis = CrissCross.Plot.AxisPanels.RightAxis;
using Rows = CrissCross.Plot.MultiplotLayouts.Rows;
using ScaleBar = CrissCross.Plot.Plottables.ScaleBar;
using Second = CrissCross.Plot.TickGenerators.TimeUnits.Second;
using Single = CrissCross.Plot.ArrowShapes.Single;
using SingleLine = CrissCross.Plot.ArrowShapes.SingleLine;
using Slide = CrissCross.Plot.AxisLimitManagers.Slide;
using SmithChartAxis = CrissCross.Plot.Plottables.SmithChartAxis;
using SnowStorm = CrissCross.Plot.Palettes.SnowStorm;
using Solar = CrissCross.Plot.Colormaps.Solar;
using Speed = CrissCross.Plot.Colormaps.Speed;
using Square = CrissCross.Plot.Hatches.Square;
using StoreGLState = CrissCross.Plot.Rendering.RenderActions.StoreGLState;
using Straight = CrissCross.Plot.PathStrategies.Straight;
using Striped = CrissCross.Plot.Hatches.Striped;
using SummerSplash = CrissCross.Plot.Palettes.SummerSplash;
using SyncGLPlottables = CrissCross.Plot.Rendering.RenderActions.SyncGLPlottables;
using SystemFontResolver = CrissCross.Plot.FontResolvers.SystemFontResolver;
using Tarn = CrissCross.Plot.Colormaps.Tarn;
using Tempo = CrissCross.Plot.Colormaps.Tempo;
using Text = CrissCross.Plot.Plottables.Text;
using Thermal = CrissCross.Plot.Colormaps.Thermal;
using TitlePanel = CrissCross.Plot.Panels.TitlePanel;
using Tooltip = CrissCross.Plot.Plottables.Tooltip;
using TopAxis = CrissCross.Plot.AxisPanels.TopAxis;
using Topo = CrissCross.Plot.Colormaps.Topo;
using Tsitsulin = CrissCross.Plot.Palettes.Tsitsulin;
using Turbid = CrissCross.Plot.Colormaps.Turbid;
using Turbo = CrissCross.Plot.Colormaps.Turbo;
using VerticalLine = CrissCross.Plot.Plottables.VerticalLine;
using VerticalSpan = CrissCross.Plot.Plottables.VerticalSpan;
using Viridis = CrissCross.Plot.Colormaps.Viridis;
using WebColors = CrissCross.Plot.NamedColors.WebColors;
using Windows = CrissCross.Plot.Colors.Windows;
using WindowsClassicColors = CrissCross.Plot.NamedColors.WindowsClassicColors;
using WindowsStandardColors = CrissCross.Plot.NamedColors.WindowsStandardColors;
using WindowsVistaColors = CrissCross.Plot.NamedColors.WindowsVistaColors;
using Wrapping = CrissCross.Plot.LegendLayouts.Wrapping;
using Xkcd = CrissCross.Plot.Colors.Xkcd;
using XkcdColors = CrissCross.Plot.NamedColors.XkcdColors;
using Year = CrissCross.Plot.TickGenerators.TimeUnits.Year;
using Years = CrissCross.Plot.TickGenerators.Financial.Years;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Makes the public types of the library.</summary>
internal static class PublicTypes
{
    /// <summary>Gets a maker of every public class that can be made with no arguments, apart from a box plot with no boxes.</summary>
    internal static Func<object>[] Plain { get; } =
    [
        .. Plain1(),
        .. Plain2(),
        .. Plain3(),
        .. Plain4(),
        .. Plain5(),
    ];

    /// <summary>Gets one of every <c>IPalette</c>.</summary>
    /// <returns>The items.</returns>
    internal static IPalette[] AllPalettes() =>
    [
        new Amber(),
        new Aurora(),
        new Building(),
        new Category10(),
        new Category20(),
        new ColorblindFriendly(),
        new ColorblindFriendlyDark(),
        new PalettesDark(),
        new DarkPastel(),
        new Frost(),
        new LightOcean(),
        new LightSpectrum(),
        new Microcharts(),
        new Nero(),
        new Nord(),
        new Normal(),
        new OneHalf(),
        new OneHalfDark(),
        new PastelWheel(),
        new Penumbra(),
        new PolarNight(),
        new Redness(),
        new SnowStorm(),
        new SummerSplash(),
        new Tsitsulin(),
    ];

    /// <summary>Gets one of every <c>IColormap</c>.</summary>
    /// <returns>The items.</returns>
    internal static IColormap[] AllColormaps() =>
    [
        new Algae(),
        new Amp(),
        new Balance(),
        new Blues(),
        new Curl(),
        new Deep(),
        new Delta(),
        new Dense(),
        new Diff(),
        new Grayscale(),
        new GrayscaleReversed(),
        new Greens(),
        new Haline(),
        new Ice(),
        new Inferno(),
        new Jet(),
        new Magma(),
        new Matter(),
        new MellowRainbow(),
        new Oxy(),
        new Phase(),
        new Plasma(),
        new Rain(),
        new Solar(),
        new Speed(),
        new Tarn(),
        new Tempo(),
        new Thermal(),
        new Topo(),
        new Turbid(),
        new Turbo(),
        new Viridis(),
    ];

    /// <summary>Gets one of every <c>ITimeUnit</c>.</summary>
    /// <returns>The items.</returns>
    internal static ITimeUnit[] AllTimeUnits() =>
    [
        new Centisecond(),
        new Day(),
        new Decisecond(),
        new Hour(),
        new Millisecond(),
        new Minute(),
        new Month(),
        new Second(),
        new Year(),
    ];

    /// <summary>Gets one of every <c>IHatch</c>.</summary>
    /// <returns>The items.</returns>
    internal static IHatch[] AllHatches() =>
    [
        new Checker(),
        new Dots(),
        new HatchesGrid(),
        new Square(),
        new Striped(),
    ];

    /// <summary>Gets one of every <c>IArrowShape</c>.</summary>
    /// <returns>The items.</returns>
    internal static IArrowShape[] AllArrowShapes() =>
    [
        new Arrowhead(),
        new ArrowheadLine(),
        new Chevron(),
        new Double(),
        new DoubleLine(),
        new Pentagon(),
        new Single(),
        new SingleLine(),
    ];

    /// <summary>Gets makers of some types.</summary>
    /// <returns>The items.</returns>
    private static Func<object>[] Plain1() =>
    [
        static () => new Algae(),
        static () => new Amber(),
        static () => new Amp(),
        static () => new Annotation(),
        static () => new ApplyAxisRulesAfterLayout(),
        static () => new ApplyAxisRulesBeforeLayout(),
        static () => new Arrow(),
        static () => new ArrowStyle(),
        static () => new Arrowhead(),
        static () => new ArrowheadLine(),
        static () => new Aurora(),
        static () => new AutoScaleUnsetAxes(),
        static () => new Automatic(),
        static () => new Axes(),
        static () => new AxisSpanUnderMouse { Span = new HorizontalSpan(), MouseStart = default, OriginalRange = default },
        static () => new BackgroundStyle(),
        static () => new Balance(),
        static () => new Bar(),
        static () => new Benchmark(),
        static () => new Bitmap(),
        static () => new Blues(),
        static () => new BottomAxis(),
        static () => new Box(),
        static () => new Bracket(),
        static () => new Building(),
        static () => new CalculateLayout(),
        static () => new Callout(),
        static () => new Category10(),
        static () => new Category20(),
        static () => new Centisecond(),
        static () => new Checker(),
        static () => new Chevron(),
        static () => new CircularStarAxis(),
        static () => new ClearCanvas(),
        static () => new ColorblindFriendly(),
        static () => new ColorblindFriendlyDark(),
        static () => new Columns(),
        static () => new ContinuouslyAutoscale(),
        static () => new ContourLines(),
        static () => new Crosshair(),
        static () => new CubicSpline(),
        static () => new Curl(),
        static () => new CustomGrid(),
        static () => new PlotStylesDark(),
        static () => new PalettesDark(),
    ];

    /// <summary>Gets makers of some types.</summary>
    /// <returns>The items.</returns>
    private static Func<object>[] Plain2() =>
    [
        static () => new DarkPastel(),
        static () => new DateTimeAutomatic(),
        static () => new DateTimeManual(),
        static () => new DateTimeXAxis(),
        static () => new Day(),
        static () => new DecimalTickSpacingCalculator(),
        static () => new Decisecond(),
        static () => new Deep(),
        static () => new Delta(),
        static () => new Dense(),
        static () => new Diff(),
        static () => new Dots(),
        static () => new Double(),
        static () => new DoubleLine(),
        static () => new DraggableRows(),
        static () => new Ellipse(),
        static () => new EmptyTickGenerator(),
        static () => new ExecutePlottableAxisManagers(),
        static () => new FillStyle(),
        static () => new FillY(),
        static () => new FixedWidth(),
        static () => new FontStyle(),
        static () => new Frost(),
        static () => new Full(),
        static () => new Grayscale(),
        static () => new GrayscaleReversed(),
        static () => new Greens(),
        static () => new HatchesGrid(),
        static () => new GridStyle(),
        static () => new Haline(),
        static () => new HorizontalLine(),
        static () => new HorizontalSpan(),
        static () => new Hour(),
        static () => new HtmlReport(),
        static () => new Ice(),
        static () => new ImageMarker(),
        static () => new ImageRect(),
        static () => new Inferno(),
        static () => new InteractiveHorizontalLine(),
        static () => new InteractiveHorizontalLineSegment(),
        static () => new InteractiveHorizontalSpan(),
        static () => new InteractiveLineSegment(),
        static () => new InteractiveMarker(),
        static () => new InteractiveRectangle(),
    ];

    /// <summary>Gets makers of some types.</summary>
    /// <returns>The items.</returns>
    private static Func<object>[] Plain3() =>
    [
        static () => new InteractiveTrendLine(),
        static () => new InteractiveVerticalLine(),
        static () => new InteractiveVerticalLineSegment(),
        static () => new InteractiveVerticalSpan(),
        static () => new IsoLines(),
        static () => new Jet(),
        static () => new KeyboardPanAndZoom(),
        static () => new KeyboardState(),
        static () => new LabelStyle(),
        static () => new LeftAxis(),
        static () => new LeftAxisWithSubtitle(),
        static () => new LegendItem(),
        static () => new Light(),
        static () => new LightOcean(),
        static () => new LightSpectrum(),
        static () => new LinePlot(),
        static () => new LineStyle(),
        static () => new LogDecadeMinorTickGenerator(),
        static () => new LogMinorTickGenerator(),
        static () => new Magma(),
        static () => new Marker(),
        static () => new MarkerStyle(),
        static () => new Matter(),
        static () => new MellowRainbow(),
        static () => new Microcharts(),
        static () => new Millisecond(),
        static () => new Minute(),
        static () => MockPlotControl.Create(),
        static () => new Month(),
        static () => new Months(),
        static () => new MonthsAndMondays(),
        static () => new Multiplot(),
        static () => new MultiplotLayoutSnapshot(),
        static () => new MultiplotSharedAxisManager(),
        static () => new MutableCoordinateLine(),
        static () => new NamedColorsBase(),
        static () => new Nero(),
        static () => new None(),
        static () => new Nord(),
        static () => new Normal(),
        static () => new NumericAutomatic(),
        static () => new NumericManual(),
        static () => new OneHalf(),
        static () => new OneHalfDark(),
    ];

    /// <summary>Gets makers of some types.</summary>
    /// <returns>The items.</returns>
    private static Func<object>[] Plain4() =>
    [
        static () => new Oxy(),
        static () => new PastelWheel(),
        static () => new Pentagon(),
        static () => new Penumbra(),
        static () => new Phase(),
        static () => new Phasor(),
        static () => new PieSlice(),
        static () => new Plasma(),
        static () => new PlotPlot(),
        static () => new PlotCollection(),
        static () => new PlotResourceLimits(),
        static () => new PlotStyle(),
        static () => new PolarAxis(),
        static () => new PolarNight(),
        static () => new PolygonalStarAxis(),
        static () => new PreRenderLock(),
        static () => new QuadHalfPoint(),
        static () => new Radar(),
        static () => new RadarSeries(),
        static () => new Rain(),
        static () => new Rectangle(),
        static () => new Rectangles(),
        static () => new Redness(),
        static () => new RegenerateTicks(),
        static () => new RenderBenchmark(),
        static () => new RenderBorders(),
        static () => new RenderDataBackground(),
        static () => new RenderFigureBackground(),
        static () => new RenderGridsAbovePlottables(),
        static () => new RenderGridsBelowPlottables(),
        static () => new RenderLegends(),
        static () => new RenderPanels(),
        static () => new RenderPlottables(),
        static () => new RenderPlottablesLast(),
        static () => new RenderStartingEvent(),
        static () => new RenderZoomRectangle(),
        static () => new ReplaceNullAxesWithDefaults(),
        static () => new RestoreGLState(),
        static () => new RightAxis(),
        static () => new Rows(),
        static () => new ScaleBar(),
        static () => new Second(),
        static () => new Single(),
        static () => new SingleLine(),
        static () => new Slide(),
    ];

    /// <summary>Gets makers of some types.</summary>
    /// <returns>The items.</returns>
    private static Func<object>[] Plain5() =>
    [
        static () => new SmithChartAxis(),
        static () => new SnowStorm(),
        static () => new Solar(),
        static () => new Speed(),
        static () => new Square(),
        static () => new StoreGLState(),
        static () => new Straight(),
        static () => new Striped(),
        static () => new SubplotCollection(),
        static () => new SummerSplash(),
        static () => new SyncGLPlottables(),
        static () => new SystemFontResolver(),
        static () => new Tarn(),
        static () => new Tempo(),
        static () => new Text(),
        static () => new Thermal(),
        static () => new TickMarkStyle(),
        static () => new TitlePanel(),
        static () => new Tooltip(),
        static () => new TopAxis(),
        static () => new Topo(),
        static () => new Tsitsulin(),
        static () => new Turbid(),
        static () => new Turbo(),
        static () => new VerticalLine(),
        static () => new VerticalSpan(),
        static () => new Viridis(),
        static () => new WebColors(),
        static () => new Windows(),
        static () => new WindowsClassicColors(),
        static () => new WindowsStandardColors(),
        static () => new WindowsVistaColors(),
        static () => new Wrapping(),
        static () => new Xkcd(),
        static () => new XkcdColors(),
        static () => new Year(),
        static () => new Years(),
    ];
}
