// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisManagerCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that setting, turning, moving and zooming the view does what it says on any view.</summary>
public sealed partial class AxisManagerPropertyTests
{
    /// <summary>The largest error allowed, as a part of the visible range.</summary>
    private const double Tolerance = 1e-4;

    /// <summary>The largest value on an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>The start of the part of the drawing where the cursor moves.</summary>
    private const int Near = 120;

    /// <summary>The end of the part of the drawing where the cursor moves.</summary>
    private const int Far = 220;

    /// <summary>The number of steps of a quarter that a zoom covers.</summary>
    private const int ZoomSteps = 16;

    /// <summary>The size of one zoom step.</summary>
    private const double ZoomStep = 0.25;

    /// <summary>Makes ranges, half of them reversed.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        from start in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        from reversed in Gen.Bool
        select reversed ? new CoordinateRange(start + length, start) : new CoordinateRange(start, start + length);

    /// <summary>Makes a view, two cursor positions and two zoom fractions.</summary>
    private static readonly Gen<View> _views =
        from x in _ranges
        from y in _ranges
        from start in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far], Drawn.Of)
        from end in Gen.Select(Gen.Int[Near, Far], Gen.Int[Near, Far], Drawn.Of)
        from zoom in Gen.Select(Gen.Int[1, ZoomSteps], Gen.Int[1, ZoomSteps], Drawn.Of)
        select new View(x, y, new(start.First, start.Second), new(end.First, end.Second), zoom.First * ZoomStep, zoom.Second * ZoomStep);

    /// <summary>Checks every way to set limits gives those limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetLimits_OverloadsAgree()
    {
        Action<AxisManager, CoordinateRange, CoordinateRange>[] setters =
        [
            static (axes, x, y) => axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2),
            static (axes, x, y) => axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2, axes.Bottom, axes.Left),
            static (axes, x, y) => axes.SetLimits(left: x.Value1, right: x.Value2, bottom: y.Value1, top: (double?)y.Value2),
            static (axes, x, y) => axes.SetLimits(new AxisLimits(x.Value1, x.Value2, y.Value1, y.Value2)),
            static (axes, x, y) => axes.SetLimits(new CoordinateRect(x.Value1, x.Value2, y.Value1, y.Value2)),
            static (axes, x, y) =>
            {
                axes.SetLimitsX(new AxisLimits(x.Value1, x.Value2, 0, 0));
                axes.SetLimitsY(new AxisLimits(0, 0, y.Value1, y.Value2));
            },
            static (axes, x, y) =>
            {
                axes.SetLimitsX(new(x.Value1, x.Value2, 0, 0), axes.Bottom);
                axes.SetLimitsY(new(0, 0, y.Value1, y.Value2), axes.Left);
            },
            static (axes, x, y) =>
            {
                axes.SetLimitsX(new CoordinateRect(x.Value1, x.Value2, 0, 0));
                axes.SetLimitsY(new CoordinateRect(0, 0, y.Value1, y.Value2));
            },
        ];
        var checks = PropertyCheck.Holds(_views, view => Array.TrueForAll(setters, set =>
        {
            using var plot = new Plot();
            set(plot.Axes, view.X, view.Y);
            return IsAt(plot, view.X, view.Y) && plot.Axes.AutoScaler.InvertedX == view.X.IsInverted && plot.Axes.AutoScaler.InvertedY == view.Y.IsInverted;
        }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks turning an axis changes its direction only, and that doing it twice changes nothing more.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvertAndRectify_SetTheDirection()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = Open(view);
            var x = view.X.Rectified();
            var y = view.Y.Rectified();
            var turnedX = new CoordinateRange(x.Max, x.Min);
            var turnedY = new CoordinateRange(y.Max, y.Min);
            plot.Axes.InvertX();
            plot.Axes.InvertX();
            var holds = IsAt(plot, turnedX, view.Y);
            plot.Axes.InvertY();
            plot.Axes.InvertY();
            holds &= IsAt(plot, turnedX, turnedY);
            plot.Axes.RectifyX();
            holds &= IsAt(plot, x, turnedY);
            plot.Axes.RectifyY();
            return holds && IsAt(plot, x, y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks panning between two pixels moves the point at the first to the second.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pan_MovesThePointWithTheCursor()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = Open(view);
            var point = plot.GetCoordinates(view.Start);
            plot.Axes.Pan(view.Start, view.End);
            var moved = plot.GetCoordinates(view.End);
            var holds = IsClose(moved.X, point.X, view.X) && IsClose(moved.Y, point.Y, view.Y);
            plot.Axes.Pan(view.End, view.Start);
            plot.Axes.Pan(new CoordinateOffset(view.ZoomX, -view.ZoomY));
            return holds && IsAt(plot, new(view.X.Value1 + view.ZoomX, view.X.Value2 + view.ZoomX), new(view.Y.Value1 - view.ZoomY, view.Y.Value2 - view.ZoomY));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks zooming at a pixel keeps the point there, and divides the range by the fraction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Zoom_KeepsThePointUnderTheCursor()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = Open(view);
            var point = plot.GetCoordinates(view.Start);
            plot.Axes.Zoom(view.Start, view.ZoomX, view.ZoomY);
            var after = plot.GetCoordinates(view.Start);
            var limits = plot.Axes.GetLimits();
            return IsClose(after.X, point.X, view.X)
                && IsClose(after.Y, point.Y, view.Y)
                && IsClose(limits.HorizontalSpan * view.ZoomX, view.X.Span, view.X)
                && IsClose(limits.VerticalSpan * view.ZoomY, view.Y.Span, view.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each way to zoom in is undone by the matching way to zoom out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Zoom_CanBeUndone()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = Open(view);
            plot.Axes.ZoomIn(view.ZoomX, view.ZoomY);
            plot.Axes.ZoomOut(view.ZoomX, view.ZoomY);
            var holds = IsAt(plot, view.X, view.Y);
            plot.Axes.ZoomIn(view.ZoomX, view.ZoomY);
            plot.Axes.ZoomOutX(view.ZoomX);
            plot.Axes.ZoomOutY(view.ZoomY);
            holds &= IsAt(plot, view.X, view.Y);
            plot.Axes.Zoom(view.Start, view.End);
            plot.Axes.Zoom(view.End, view.Start);
            return holds && IsAt(plot, view.X, view.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks margins leave the asked space around the data, whichever way the axes face.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Margins_SurroundTheData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = Open(view);
            var x = view.X.Rectified();
            var y = view.Y.Rectified();
            _ = plot.Add.Line(x.Min, y.Min, x.Max, y.Max);
            var left = view.ZoomX;
            var right = view.ZoomY;
            var bottom = view.ZoomY + ZoomStep;
            var top = view.ZoomX + ZoomStep;
            plot.Axes.Margins(left, right, bottom, top);
            var holds = IsAt(
                plot,
                Turn(view.X, x.Min - (left * x.Length), x.Max + (right * x.Length)),
                Turn(view.Y, y.Min - (bottom * y.Length), y.Max + (top * y.Length)));
            plot.Axes.MarginsX(0);
            plot.Axes.MarginsY(0);
            holds &= IsAt(plot, view.X, view.Y);
            plot.Axes.Margins();
            plot.Axes.TightMargins();
            return holds && IsAt(plot, view.X, view.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks linked plots show the same range after a render, until they are unlinked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Link_CopiesTheLimits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(_views, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (view, linksX, linksY) = input;
            using var source = Open(view);
            using var target = Open(view with { X = view.Y, Y = view.X });
            source.Axes.Link(target, linksX, linksY);
            target.Axes.Link(source, linksX, linksY);
            source.Axes.Pan(new CoordinateOffset(view.ZoomX, view.ZoomY));
            source.DrawLayout();
            var x = new CoordinateRange(view.X.Value1 + view.ZoomX, view.X.Value2 + view.ZoomX);
            var y = new CoordinateRange(view.Y.Value1 + view.ZoomY, view.Y.Value2 + view.ZoomY);
            var targetX = linksX ? x : view.Y;
            var targetY = linksY ? y : view.X;
            var holds = IsAt(target, targetX, targetY) && IsAt(source, x, y);
            source.Axes.Unlink(target);
            target.Axes.UnlinkAll();
            source.Axes.SetLimits(-1, 1, -1, 1);
            source.DrawLayout();
            return holds && IsAt(target, targetX, targetY);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks limits set on a pair of axes are read back from them, and scaling to chosen items takes in only those.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_AreSetOnTheChosenAxes()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Limits, Limits, Drawn.Of), static input =>
        {
            var ((left, width, bottom, height), (a, w, b, h)) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            var top = axes.Top;
            var right = axes.Right;
            var unset = !axes.LimitsHaveBeenSet;
            AxisLimits wanted = new(left, left + width, bottom, bottom + height);
            axes.SetLimits(wanted, top, right);
            var read = axes.GetLimits(top, right).Equals(wanted) && axes.GetLimits(new Axes { XAxis = top, YAxis = right }).Equals(wanted);

            axes.SetLimitsX(a, a + w, top);
            axes.SetLimitsY(b, b + h, right);
            AxisLimits other = new(a, a + w, b, b + h);
            var changed = axes.GetLimits(top, right).Equals(other);
            axes.SetLimitsY(bottom, bottom + height);
            var leftSet = AxisManagerCases.Near(axes.Left.Min, bottom) && AxisManagerCases.Near(axes.Left.Max, bottom + height);

            IPlottable first = plot.Add.Marker(left, bottom);
            IPlottable second = plot.Add.Marker(left + width, bottom + height);
            var ignored = plot.Add.Marker(AxisManagerCases.Largest * AxisManagerCases.Sides, AxisManagerCases.Largest * AxisManagerCases.Sides);
            axes.AutoScale([first, second]);
            var both = axes.GetLimits();
            axes.AutoScaleX([first]);
            var narrowX = axes.Bottom.Max < both.Right;
            axes.AutoScaleY([first]);
            return unset && read && changed && leftSet
                && both.Right < ignored.X && both.Top < ignored.Y
                && both.Left <= left && both.Right >= left + width
                && both.Bottom <= bottom && both.Top >= bottom + height
                && narrowX && axes.Left.Max < both.Top;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scaling one direction takes in all the data, and expanding never shrinks what is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scaling_TakesInTheData()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Limits, Limits, Drawn.Of), static input =>
        {
            var ((left, width, bottom, height), (a, w, b, h)) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            _ = plot.Add.Marker(left, bottom);
            _ = plot.Add.Marker(left + width, bottom + height);
            var data = axes.GetDataLimits();
            var same = data.Equals(axes.GetDataLimits(axes.Bottom, axes.Left))
                && AxisManagerCases.Near(data.Left, left) && AxisManagerCases.Near(data.Right, left + width) && AxisManagerCases.Near(data.Bottom, bottom)
                && AxisManagerCases.Near(data.Top, bottom + height);

            axes.SetLimits(a, a + w, b, b + h);
            axes.AutoScaleX();
            var acrossOnly = axes.Bottom.Min <= left && axes.Bottom.Max >= left + width && AxisManagerCases.Near(axes.Left.Min, b);
            axes.AutoScaleY();
            var upToo = axes.Left.Min <= bottom && axes.Left.Max >= bottom + height;
            axes.SetLimits(a, a + w, b, b + h);
            axes.AutoScaleX(axes.Bottom);
            axes.AutoScaleY(axes.Left);
            var named = axes.Bottom.Max >= left + width && axes.Left.Max >= bottom + height;

            axes.SetLimits(a, a + w, b, b + h);
            var shown = axes.GetLimits();
            axes.AutoScaleExpandX(axes.Bottom);
            var across = axes.GetLimits();
            axes.AutoScaleExpandY(axes.Left);
            var expandedY = axes.GetLimits();
            axes.SetLimits(a, a + w, b, b + h);
            axes.AutoScaleExpand(axes.Bottom, axes.Left);
            var expanded = axes.GetLimits();
            return same && acrossOnly && upToo && named
                && across.Left <= Math.Min(shown.Left, left) && across.Right >= Math.Max(shown.Right, left + width) && AxisManagerCases.Near(across.Top, shown.Top)
                && expandedY.Bottom <= Math.Min(shown.Bottom, bottom) && expandedY.Top >= Math.Max(shown.Top, bottom + height)
                && expanded.Left <= shown.Left && expanded.Right >= shown.Right && expanded.Bottom <= shown.Bottom && expanded.Top >= shown.Top;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the color and frame settings reach every axis, and the margins reach the scaler.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_ReachEveryAxis()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.UInt, Gen.UInt, Gen.Int[1, AxisManagerCases.Largest], Gen.Bool, Drawn.Of), static input =>
        {
            var (argb, frame, width, flag) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            var color = Color.FromARGB(argb);
            var frameColor = Color.FromARGB(frame);
            axes.Color(color);
            var titled = axes.Title.Label.ForeColor == color;
            axes.Color(axes.Left, frameColor);
            var one = axes.Title.Label.ForeColor == frameColor && ((IStandardAxis)axes.Left).FrameLineStyle.Color == frameColor
                && ((IStandardAxis)axes.Bottom).FrameLineStyle.Color == color;
            axes.Frame(flag);
            axes.FrameWidth(width);
            axes.FrameColor(frameColor);
            axes.AntiAlias(flag);
            axes.Hairline(flag);
            var ok = titled && one;
            foreach (var axis in axes.GetAxes())
            {
                if (axis is not IStandardAxis based)
                {
                    continue;
                }

                ok &= based.FrameLineStyle.IsVisible == flag
                    && AxisManagerCases.Near(based.FrameLineStyle.Width, width)
                    && based.FrameLineStyle.Color == frameColor
                    && based.FrameLineStyle.AntiAlias == flag && based.MajorTickStyle.AntiAlias == flag && based.MinorTickStyle.AntiAlias == flag
                    && based.FrameLineStyle.Hairline == flag && based.MajorTickStyle.Hairline == flag && based.MinorTickStyle.Hairline == flag;
            }

            ok &= plot.Grid.XAxisStyle.MajorLineStyle.AntiAlias == flag && plot.Grid.YAxisStyle.MajorLineStyle.Hairline == flag;
            axes.Frameless(flag);
            ok &= axes.Title.IsVisible != flag && axes.Left.IsVisible != flag && axes.Bottom.IsVisible != flag;

            _ = plot.Add.Marker(0, 0);
            _ = plot.Add.Marker(width, width);
            axes.Margins(0, 0);
            axes.AutoScale();
            var tight = axes.GetLimits();
            axes.Margins(1D / AxisManagerCases.Two, 1D / AxisManagerCases.Two);
            axes.AutoScale();
            return ok && AxisManagerCases.Near(tight.Right, width) && axes.GetLimits().Right > width;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the axis manager scales on every render while asked to, and multiplier notation is set up once per axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ContinuousScaling_AndMultiplierNotation()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, AxisManagerCases.Largest], static far =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(0, 1, 0, 1);
            plot.Axes.ContinuouslyAutoscale = true;
            _ = plot.Add.Marker(far * AxisManagerCases.Sides, far * AxisManagerCases.Sides);
            _ = plot.GetImage(AxisManagerCases.Size, AxisManagerCases.Size);
            var followed = plot.Axes.Bottom.Max >= far * AxisManagerCases.Sides;
            var first = plot.Axes.SetupMultiplierNotation(plot.Axes.Left);
            var second = plot.Axes.SetupMultiplierNotation(plot.Axes.Left);
            var custom = 0;
            plot.Axes.ContinuousAutoscaleAction = pack =>
            {
                custom++;
                AxisManager.DefaultContinuousAutoscaleAction(pack);
            };
            plot.Axes.SetLimits(0, 1, 0, 1);
            _ = plot.GetImage(AxisManagerCases.Size, AxisManagerCases.Size);
            return followed && first == second && custom > 0 && plot.Axes.Bottom.Max >= far * AxisManagerCases.Sides;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an axis manager adds, links and replaces axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisManagers_AddAndLinkAxes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(PartCases.Numbers, static input =>
        {
            var (a, b) = input;
            using var plot = new Plot();
            using var other = new Plot();
            AxisManager manager = new(plot);
            var across = manager.XAxes.Count;
            var up = manager.YAxes.Count;
            manager.AddXAxis(new AxisPanels.TopAxis());
            manager.AddRightAxis(new AxisPanels.RightAxis());
            var marker = plot.Add.Marker(a, b);
            plot.Axes.ReplaceNullAxesWithDefaults();
            var control = MockPlotControl.Create();
            plot.Axes.Link(control, true, false);
            plot.Axes.SetLimits(0, a, 0, b);
            plot.Axes.ApplyLinkedAxisRules();
            var linked = control.Plot.Axes.GetLimits();
            plot.Axes.Unlink(control);
            plot.Axes.SetLimits(0, a + PartCases.Most, 0, b);
            plot.Axes.ApplyLinkedAxisRules();

            var shared = 0;
            MultiplotSharedAxisManager sharing = new();
            sharing.ShareX([plot, other]);
            plot.Axes.SetLimits(0, a, 0, b);
            foreach (var update in new Action[] { sharing.UpdateSharedPlotAxisLimits, sharing.Invoke })
            {
                update();
                shared += PartCases.Near(other.Axes.GetLimits().Right, a) ? 1 : 0;
            }

            foreach (var action in new IMultiplotPreRenderAction[] { sharing })
            {
                action.Invoke();
            }

            return manager.XAxes.Count == across + 1 && manager.YAxes.Count == up + 1 && marker.Axes.XAxis is not null && marker.Axes.YAxis is not null
                && PartCases.Near(linked.Right, a) && PartCases.Near(control.Plot.Axes.GetLimits().Right, a) && shared == 1 + 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an axis added to a side is listed on that side until it, or its side, is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axes_AreListedUntilRemoved()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, AxisManagerCases.Sides - 1], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (side, given, bySide) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            var edge = (Edge)side;
            var before = AxisManagerCases.Count(axes.GetAxes(edge));
            var added = AxisManagerCases.Add(axes, edge, given);
            var listed = AxisManagerCases.Count(axes.GetAxes(edge)) == before + 1
                && AxisManagerCases.Count(axes.GetAxes()) == AxisManagerCases.Count(axes.ListXAxes()) + AxisManagerCases.Count(axes.ListYAxes())
                && Array.IndexOf(axes.GetPanels(), added) >= 0
                && Array.IndexOf(axes.GetPanels(), axes.Title) >= 0;

            if (bySide)
            {
                axes.Remove(edge);
                return listed && AxisManagerCases.Count(axes.GetAxes(edge)) == 0;
            }

            axes.Remove(added);
            return listed && AxisManagerCases.Count(axes.GetAxes(edge)) == before;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Opens a plot and draws it once.</summary>
    /// <param name="view">The view.</param>
    /// <returns>The plot.</returns>
    private static Plot Open(View view)
    {
        var plot = new Plot();
        plot.Axes.SetLimits(view.X.Value1, view.X.Value2, view.Y.Value1, view.Y.Value2);
        plot.DrawLayout();
        return plot;
    }

    /// <summary>Makes a range with the direction of another.</summary>
    /// <param name="direction">The range with the direction.</param>
    /// <param name="low">The low end.</param>
    /// <param name="high">The high end.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange Turn(in CoordinateRange direction, double low, double high) => direction.IsInverted ? new(high, low) : new(low, high);

    /// <summary>Checks the limits of the bottom and left axes.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="x">The horizontal range wanted.</param>
    /// <param name="y">The vertical range wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsAt(Plot plot, in CoordinateRange x, in CoordinateRange y)
    {
        var limits = plot.Axes.GetLimits();
        return IsClose(limits.Left, x.Value1, x) && IsClose(limits.Right, x.Value2, x) && IsClose(limits.Bottom, y.Value1, y) && IsClose(limits.Top, y.Value2, y);
    }

    /// <summary>Compares two positions, allowing for the rounding of pixels.</summary>
    /// <param name="actual">The position found.</param>
    /// <param name="expected">The position wanted.</param>
    /// <param name="range">The visible range.</param>
    /// <returns>Whether they are close.</returns>
    private static bool IsClose(double actual, double expected, in CoordinateRange range) => Math.Abs(actual - expected) <= Tolerance * range.Length;

    /// <summary>A view to move.</summary>
    /// <param name="X">The horizontal range.</param>
    /// <param name="Y">The vertical range.</param>
    /// <param name="Start">The first cursor position.</param>
    /// <param name="End">The second cursor position.</param>
    /// <param name="ZoomX">The horizontal zoom.</param>
    /// <param name="ZoomY">The vertical zoom.</param>
    private sealed record View(CoordinateRange X, CoordinateRange Y, Pixel Start, Pixel End, double ZoomX, double ZoomY);
}
