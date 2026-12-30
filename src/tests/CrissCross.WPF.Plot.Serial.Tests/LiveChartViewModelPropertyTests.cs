// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CrissCross.Plot;
using CsCheck;
using Microsoft.Extensions.Logging;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the live chart view model over generated input.</summary>
public sealed partial class LiveChartViewModelPropertyTests
{
    /// <summary>The most generated series or axes.</summary>
    private const int Most = 3;

    /// <summary>The longest generated sequence of calls.</summary>
    private const int LongestSequence = 20;

    /// <summary>The most series that a chart shows.</summary>
    private const int MostSeries = 16;

    /// <summary>The width of a drawn plot.</summary>
    private const int Width = 800;

    /// <summary>The height of a drawn plot.</summary>
    private const int Height = 600;

    /// <summary>The half size of the area that a pointer hits.</summary>
    private const float HitRadius = 5;

    /// <summary>The span of the generated view.</summary>
    private const double View = 100;

    /// <summary>The largest relative rounding difference between two ways of computing a coordinate.</summary>
    private const double Rounding = 1e-9;

    /// <summary>The position of the single test point.</summary>
    private static readonly double[] OnePoint = [1];

    /// <summary>A way to scale axes automatically.</summary>
    private enum Scaling
    {
        /// <summary>The horizontal axis only.</summary>
        Across = 0,

        /// <summary>The vertical axis only.</summary>
        Up = 1,

        /// <summary>Both axes.</summary>
        Both = 2,
    }

    /// <summary>Checks a series added after the point window was set takes it, though the same window is set again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesAddedLater_TakesThePointWindow()
    {
        const int Window = 2;
        double[] point = [1];
        using var view = new LiveChartViewModel(new Grid());
        view.NumberPointsPlotted = Window;
        view.UseFixedNumberOfPoints = true;
        view.InitializeLinesForScatterPoints(new("series", point, point, 0));
        view.NumberPointsPlotted = Window;
        var line = view.PlotLinesCollectionUI[0];

        var taken = new SeriesAddedLaterTakesThePointWindowNumberPointsPlottedAndUseFixedNumberOfPointsSecond(line.NumberPointsPlotted, line.UseFixedNumberOfPoints);

        await Assert.That(taken).IsEqualTo(new(Window, true));
    }

    /// <summary>Checks any sequence of calls keeps the series, axes, annotations and settings of a simple model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_FollowASimpleModel()
    {
        var arguments = Gen.Select(Gen.Int[1, Most], Gen.Int[0, Most], Gen.Bool, static (count, axis, flag) => new CallArguments(count, axis, flag));
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<ChartCall>(), arguments, Drawn.Of).Array[1, LongestSequence],
            static calls =>
            {
                using var view = new LiveChartViewModel(new Grid());
                var model = new ChartModel(view);
                foreach (var (call, callArguments) in calls)
                {
                    model.Apply(call, callArguments);
                    if (!model.Matches())
                    {
                        return false;
                    }
                }

                return true;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a new view model puts only its named plot in the grid, with three right axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_SetsUpThePlot()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, Gen.Int[0, Most], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (name, children, hasGrid) = input;
                Grid grid = new() { Name = name };
                for (var i = 0; i < children; i++)
                {
                    _ = grid.Children.Add(new TextBlock());
                }

                using var view = new LiveChartViewModel(hasGrid ? grid : null!);
                var isPlaced = hasGrid
                    ? grid.Children.Count == 1 && ReferenceEquals(grid.Children[0], view.WpfPlot1vm) && view.WpfPlot1vm!.Name == $"{name}WpfPlot"
                    : grid.Children.Count == children && view.WpfPlot1vm!.Name == "WpfPlot";
                return isPlaced && HasEmptyContent(view)
                    && view.YAxisList.Count == Most && view.Title == " " && view.XAxis1 is not null
                    && view.LeftPanelVisibility == Visibility.Visible && view.RightPropertyVisibility == Visibility.Collapsed;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the generic setup draws at most sixteen series and refuses missing arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeGenericPlotLines_DrawsAtMostSixteen()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, MostSeries + Most], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (count, isDate) = input;
                using var view = new LiveChartViewModel(new Grid());
                var data = new int[count];
                view.InitializeGenericPlotLines(
                    data,
                    static item => item,
                    _ => new ScatterUI(view.WpfPlot1vm!, new PlotSeriesPoints(null, OnePoint, OnePoint, 0), "Red"),
                    isDate);
                var isRefused = false;
                try
                {
                    view.InitializeGenericPlotLines(data, null, static item => item, isDate);
                }
                catch (ArgumentNullException)
                {
                    isRefused = true;
                }

                return isRefused && view.IsXAxisDateTime == isDate
                    && view.PlotLinesCollectionUI.Count == Math.Min(count, MostSeries)
                    && view.ChartObjectsCollection.Count == view.PlotLinesCollectionUI.Count;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each automatic scaling action brings every point into view on its axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleX_AutoScaleY_AutoScaleAll_ShowThePoints()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Values, Gen.Enum<Scaling>(), Drawn.Of),
            static input =>
            {
                var (values, scaling) = input;
                var control = new PlotControl();
                _ = control.Plot.Add.Scatter(ChartGen.Positions(values.Length), values);
                control.Plot.Axes.SetLimits(Width, Width + View, Width, Width + View);
                control.Plot.Axes.ContinuouslyAutoscale = true;
                control.Plot.Axes.ContinuousAutoscaleAction = scaling switch
                {
                    Scaling.Across => LiveChartViewModel.AutoScaleX(control.Plot.Axes.Bottom),
                    Scaling.Up => LiveChartViewModel.AutoScaleY(),
                    _ => LiveChartViewModel.AutoScaleAll(),
                };
                _ = control.Plot.GetImage(Width, Height);
                var limits = control.Plot.Axes.GetLimits();
                var isAcross = limits.Left <= 0 && limits.Right >= values.Length - 1 && limits.Right < Width;
                var isUp = limits.Top < Width;
                foreach (var value in values)
                {
                    isUp = isUp && limits.Bottom <= value && limits.Top >= value;
                }

                return (scaling == Scaling.Up || isAcross) && (scaling == Scaling.Across || isUp);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the bottom axis takes the theme color, and the axis style hides its ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetXAxisColour_AxisStyle_StyleTheBottomAxis()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.OneOf(ReactivePlotTheme.Dark, ReactivePlotTheme.Light), Gen.Bool, Drawn.Of),
            static input =>
            {
                var (theme, isDate) = input;
                using var view = new LiveChartViewModel(new Grid());
                view.ApplyTheme(theme);
                if (isDate)
                {
                    view.CreateAxisWithTimeStamp();
                }
                else
                {
                    view.CreateAxisWithPoints();
                }

                view.XAxis1.TickLabelStyle.IsVisible = true;
                view.SetXAxisColour();
                var color = CrissCross.Plot.Color.FromHex(theme.Axis);
                var isColored = view.XAxis1.FrameLineStyle.Color == color && view.XAxis1.TickLabelStyle.ForeColor == color
                    && view.XAxis1.MajorTickStyle.Color == color && view.XAxis1.MinorTickStyle.Color == color;
                view.AxisStyle();
                return isColored && !view.XAxis1.TickLabelStyle.IsVisible
                    && view.XAxis1.MajorTickStyle.Length.CompareTo(0F) == 0 && view.XAxis1.MinorTickStyle.Length.CompareTo(0F) == 0;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the replaceable members give back what they are set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceableMembers_KeepTheirValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Visibility>(), Gen.Bool, Drawn.Of),
            static input =>
            {
                var (visibility, isDate) = input;
                using var view = new LiveChartViewModel(new Grid());
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                var across = control.Plot.Axes.Bottom;
                RecordingLogger logger = new();
                view.WpfPlot1vm = control;
                view.MouseCoordinatesObservable = pointer;
                view.XAxis1 = across;
                view.Logger = logger;
                view.LeftPanelVisibility = visibility;
                view.IsXAxisDateTime = isDate;
                return ReferenceEquals(view.WpfPlot1vm, control)
                    && ReferenceEquals(view.MouseCoordinatesObservable, pointer)
                    && ReferenceEquals(view.XAxis1, across) && ReferenceEquals(view.Logger, logger)
                    && view.LeftPanelVisibility == visibility && view.IsXAxisDateTime == isDate;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a pointer position is published as the axis coordinates, and a failing listener is logged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseCoordinatesObservable_PublishesAxisCoordinates()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, Width], Gen.Int[0, Height], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (x, y, fails) = input;
                using var view = new LiveChartViewModel(new Grid());
                Draw(view);
                RecordingLogger logger = new();
                view.Logger = logger;
                List<Coordinates> heard = [];
                using var subscription = view.MouseCoordinatesObservable.Subscribe(position =>
                {
                    heard.Add(position);
                    if (fails)
                    {
                        throw new InvalidOperationException(nameof(position));
                    }
                });
                var failure = PointerPositions.Publish(view.WpfPlot1vm!.Plot, new(x, y), view.XAxis1, view.YAxisList[0], view.MouseCoordinatesObservable);
                var isPlaced = heard.Count == 1 && IsNear(heard[0].X, Across(view, x)) && IsNear(heard[0].Y, Up(view, y))
                    && (failure is not null) == fails;

                // The pointer of a test cannot be placed, so the moved pointer only shows that a failure is logged.
                _ = view.WpfPlot1vm.ApplyTemplate();
                view.WpfPlot1vm.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });
                return isPlaced && heard.Count == 2 && logger.Errors == (fails ? 1 : 0);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the line under the pointer is the crosshair line within the hit area, horizontal first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLineUnderMouse_FindsTheCrosshairLine()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, Width], Gen.Int[0, Height], Gen.Double[0, View], Gen.Double[0, View], Gen.Bool, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (x, y, lineX, lineY, isNearX, isNearY) = input;
                using var view = new LiveChartViewModel(new Grid());
                view.CreateAxisWithPoints();
                view.AddCrosshair();
                var crosshair = view.CrosshairCollection[0].PlotLine!;
                Draw(view);
                Coordinates target = new(isNearX ? Across(view, x) : lineX, isNearY ? Up(view, y) : lineY);
                crosshair.Position = target;
                var isAcrossHit = Between(target.X, Across(view, x - HitRadius), Across(view, x + HitRadius));
                var isUpHit = Between(target.Y, Up(view, y - HitRadius), Up(view, y + HitRadius));
                var found = view.GetLineUnderMouse(x, y);
                return isUpHit
                    ? ReferenceEquals(found, crosshair.HorizontalLine)
                    : ReferenceEquals(found, isAcrossHit ? crosshair.VerticalLine : null);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a new view model has nothing on it.</summary>
    /// <param name="view">The view model.</param>
    /// <returns>True if every collection is empty.</returns>
    private static bool HasEmptyContent(LiveChartViewModel view) =>
        view.PlotLinesCollectionUI.Count == 0 && view.ChartObjectsCollection.Count == 0 && view.ControlMenu.Count == 0
        && view.SeriesSettings.Count == 0 && view.CrosshairCollection.Count == 0 && view.AxisLinesUI.Count == 0
        && view.LabelCollection.Count == 0 && view.Axes.Count == 0;

    /// <summary>Checks a value lies between two others, given in either order.</summary>
    /// <param name="value">The value.</param>
    /// <param name="first">One end.</param>
    /// <param name="second">The other end.</param>
    /// <returns>True if it does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Between(double value, double first, double second) => Math.Min(first, second) <= value && Math.Max(first, second) >= value;

    /// <summary>Sets known limits and draws the plot so that pixels map to coordinates.</summary>
    /// <param name="view">The view model.</param>
    private static void Draw(LiveChartViewModel view)
    {
        view.CreateAxisWithPoints();
        var plot = view.WpfPlot1vm!.Plot;
        foreach (var crosshair in view.CrosshairCollection)
        {
            crosshair.PlotLine!.Axes.XAxis = view.XAxis1;
            crosshair.PlotLine.VerticalLine.Axes.XAxis = view.XAxis1;
            crosshair.PlotLine.HorizontalLine.Axes.XAxis = view.XAxis1;
        }

        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(0, View, view.XAxis1);
        plot.Axes.SetLimitsY(0, View, view.YAxisList[0]);
        _ = plot.GetImage(Width, Height);
    }

    /// <summary>Converts a horizontal pixel to the bottom axis by hand.</summary>
    /// <param name="view">The view model.</param>
    /// <param name="pixel">The pixel.</param>
    /// <returns>The coordinate.</returns>
    private static double Across(LiveChartViewModel view, float pixel)
    {
        var plot = view.WpfPlot1vm!.Plot;
        var area = plot.RenderManager.LastRender.DataRect;
        return view.XAxis1.Min + (((pixel / (float)plot.ScaleFactor) - area.Left) * (view.XAxis1.Max - view.XAxis1.Min) / area.Width);
    }

    /// <summary>Converts a vertical pixel to the first Y axis by hand.</summary>
    /// <param name="view">The view model.</param>
    /// <param name="pixel">The pixel.</param>
    /// <returns>The coordinate.</returns>
    private static double Up(LiveChartViewModel view, float pixel)
    {
        var plot = view.WpfPlot1vm!.Plot;
        var area = plot.RenderManager.LastRender.DataRect;
        var axis = view.YAxisList[0];
        return axis.Min - (((pixel / (float)plot.ScaleFactor) - area.Bottom) * (axis.Max - axis.Min) / area.Height);
    }

    /// <summary>Compares two coordinates that were computed in different ways.</summary>
    /// <param name="actual">The library value.</param>
    /// <param name="expected">The hand computed value.</param>
    /// <returns>True if they differ by rounding only.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNear(double actual, double expected) => Math.Abs(actual - expected) <= Rounding * Math.Max(1, Math.Abs(expected));

    /// <summary>Counts the errors that are logged.</summary>
    private sealed class RecordingLogger : ILogger
    {
        /// <summary>Gets the number of errors.</summary>
        internal int Errors { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsEnabled(LogLevel logLevel) => true;

        /// <inheritdoc/>
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel != LogLevel.Error)
            {
                return;
            }

            Errors++;
        }
    }
}
