// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.AxisRuleCases;
using static CrissCross.Plot.Core.Tests.LimitCases;
using static CrissCross.Plot.Core.Tests.SnapCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the range of a span around any center.</summary>
public sealed partial class CoordinateRangePropertyTests
{
    /// <summary>The largest center or span.</summary>
    private const int Maximum = 1000;

    /// <summary>Checks the range keeps the center and the span, including a negative span, which reverses it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Around_KeepsTheCenterAndTheSpan()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Int[-Maximum, Maximum], Drawn.Of), static input =>
        {
            var (center, span) = input;

            var range = CoordinateRange.Around(center, span);

            return Exactly.Same(range.Center, center) && Exactly.Same(range.Value2 - range.Value1, span);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the extremes skip values that are not numbers, and say so when there are no others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Extremes_SkipWhatIsNotANumber()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-AbsentInputCases.Most, AbsentInputCases.Most], Gen.Int[1, AbsentInputCases.Most], Drawn.Of), static input =>
        {
            var (low, span) = input;
            double[] mixed = [double.NaN, low + span, double.NaN, low];
            double[] unknown = [double.NaN, double.NaN];
            double[] none = [];
            var found = CoordinateRange.Extrema(mixed);
            return found == new CoordinateRange(low, low + span) && CoordinateRange.Extrema(unknown) == CoordinateRange.NoLimits
                && CoordinateRange.Extrema(none) == CoordinateRange.NoLimits;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks span rules change the length of the view around its middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpanRules_LimitTheLength()
    {
        var checks = PropertyCheck.Holds(AxisRuleCases.Views, static view =>
            Applies(
                view.First,
                view.Second,
                plot => new MaximumSpan(plot.Axes.Bottom, plot.Axes.Left, view.Third.Span, view.Fourth.Span),
                (x, y) => IsLength(x, view.First, Math.Min(view.First.Length, view.Third.Length)) && IsLength(y, view.Second, Math.Min(view.Second.Length, view.Fourth.Length)))
            && Applies(
                view.First,
                view.Second,
                plot => new MinimumSpan(plot.Axes.Bottom, plot.Axes.Left, view.Third.Span, view.Fourth.Span),
                (x, y) => IsLength(x, view.First, Math.Max(view.First.Length, view.Third.Length)) && IsLength(y, view.Second, Math.Max(view.Second.Length, view.Fourth.Length))));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks locking rules fix what they name and leave the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LockRules_FixWhatTheyName()
    {
        var checks = PropertyCheck.HoldsForSlowRule(AxisRuleCases.Views, static view =>
        {
            // The other limits are whole numbers, so a locked edge never meets the opposite one.
            var value = view.Third.Min + HalfUnit;
            return AxisRuleCases.Locks(view.First, view.Second, plot => new LockedLeft(plot.Axes.Bottom, value), (x, y) => AxisRuleCases.IsSame(x, new(value, view.First.Value2))
                && AxisRuleCases.IsSame(y, view.Second))
                && AxisRuleCases.Locks(view.First, view.Second, plot => new LockedRight(plot.Axes.Bottom, value), (x, y) => AxisRuleCases.IsSame(x, new(view.First.Value1, value))
                && AxisRuleCases.IsSame(y, view.Second))
                && AxisRuleCases.Locks(view.First, view.Second, plot => new LockedBottom(plot.Axes.Left, value), (x, y) => AxisRuleCases.IsSame(y, new(value, view.Second.Value2))
                && AxisRuleCases.IsSame(x, view.First))
                && AxisRuleCases.Locks(view.First, view.Second, plot => new LockedTop(plot.Axes.Left, value), (x, y) => AxisRuleCases.IsSame(y, new(view.Second.Value1, value))
                && AxisRuleCases.IsSame(x, view.First))
                && AxisRuleCases.Locks(view.First, view.Second, plot => new LockedHorizontal(plot.Axes.Bottom, view.Third.Min, view.Third.Max), (x, y) => AxisRuleCases.IsSame(x, view.Third)
                && AxisRuleCases.IsSame(y, view.Second))
                && AxisRuleCases.Locks(view.First, view.Second, plot => new LockedVertical(plot.Axes.Left, view.Fourth.Min, view.Fourth.Max), (x, y) => AxisRuleCases.IsSame(y, view.Fourth)
                && AxisRuleCases.IsSame(x, view.First))
                && Applies(view.First, view.Second, plot => new LockedCenterX(plot.Axes.Bottom, value), (x, _) => AxisRuleCases.IsClose(x.Center, value)
                && AxisRuleCases.IsClose(x.Length, view.First.Length))
                && Applies(view.First, view.Second, plot => new LockedCenterY(plot.Axes.Left, value), (_, y) => AxisRuleCases.IsClose(y.Center, value)
                && AxisRuleCases.IsClose(y.Length, view.Second.Length));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks expanding to fit the data never hides anything, and keeps a reversed axis reversed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleExpand_OnlyGrowsTheView()
    {
        var checks = PropertyCheck.Holds(AxisRuleCases.Views, static view =>
        {
            using var plot = AxisRuleCases.Open(view.First, view.Second);
            _ = plot.Add.Marker(view.Third.Min, view.Fourth.Max);
            plot.Axes.AutoScaleExpandX();
            var x = plot.Axes.Bottom.Range;
            var onlyX = AxisRuleCases.IsSame(plot.Axes.Left.Range, view.Second);
            plot.Axes.AutoScaleExpandY();
            plot.Axes.AutoScaleExpand();
            var y = plot.Axes.Left.Range;
            return onlyX
                && AxisRuleCases.Holds(x, view.First)
                && AxisRuleCases.Holds(y, view.Second)
                && x.Contains(view.Third.Min)
                && y.Contains(view.Fourth.Max)
                && x.IsInverted == view.First.IsInverted
                && y.IsInverted == view.Second.IsInverted;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a changeable range grows, moves and zooms.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChangeableRanges_GrowMoveAndZoom()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var range = new CoordinateRange(n.Third, n.Third + n.First);
            var center = n.Third + (n.First / (double)CoordinateMathCases.Half);
            var span = (double)n.First;
            var facts = CoordinateMathCases.Near(range.Center, center) && CoordinateMathCases.Near(range.Span, span) && range.HasBeenSet && range.Contains(n.Third) && !range.Contains(n.Third - 1)
                && new CoordinateRange(n.Third + n.First, n.Third).Rectified() == range;
            return facts && CoordinateMathCases.Grows(n.Third, n.First, n.Fourth) && CoordinateMathCases.Zooms(n.Third, n.First, n.Second);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(CoordinateRange.NotSet.HasBeenSet).IsFalse();
        await Assert.That(CoordinateRange.Infinity.HasBeenSet).IsFalse();
    }

    /// <summary>Checks limits are set on the axes named, keeping what was not given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_AreSetAsGiven()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            LimitCases.SampleEnds,
            LimitCases.SampleEnds,
            LimitCases.SampleEnds,
            LimitCases.SampleEnds,
            Gen.Int[0, (int)LimitCases.Ends.All].Select(static value => (Ends)value),
            Drawn.Of),
            static input =>
        {
            var (across, up, newAcross, newUp, given) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            axes.SetLimits(across.First, across.Second, up.First, up.Second);
            double? left = (given & LimitCases.Ends.Left) != 0 ? newAcross.First : null;
            double? right = (given & LimitCases.Ends.Right) != 0 ? newAcross.Second : null;
            double? bottom = (given & LimitCases.Ends.Bottom) != 0 ? newUp.First : null;
            double? top = (given & LimitCases.Ends.Top) != 0 ? newUp.Second : null;
            axes.SetLimits(left, right, bottom, top);
            var partial = Are(axes.GetLimits(), left ?? across.First, right ?? across.Second, bottom ?? up.First, top ?? up.Second);

            AxisLimits limits = new(newAcross.First, newAcross.Second, newUp.First, newUp.Second);
            CoordinateRect rect = new(newAcross.First, newAcross.Second, newUp.First, newUp.Second);
            axes.SetLimits(across.First, across.Second, up.First, up.Second);
            axes.SetLimitsX(limits);
            var x = Are(axes.GetLimits(), newAcross.First, newAcross.Second, up.First, up.Second);
            axes.SetLimitsY(limits);
            var both = Are(axes.GetLimits(), newAcross.First, newAcross.Second, newUp.First, newUp.Second);
            axes.SetLimits(across.First, across.Second, up.First, up.Second, axes.Top, axes.Right);
            var other = Are(axes.GetLimits(axes.Top, axes.Right), across.First, across.Second, up.First, up.Second)
                && Are(axes.GetLimits(), newAcross.First, newAcross.Second, newUp.First, newUp.Second);
            axes.SetLimits(limits, axes.Top, axes.Right);
            other &= Are(axes.GetLimits(axes.Top, axes.Right), newAcross.First, newAcross.Second, newUp.First, newUp.Second);
            axes.SetLimitsX(rect);
            axes.SetLimitsY(rect);
            var fromRect = Are(axes.GetLimits(), rect.Left, rect.Right, rect.Bottom, rect.Top);
            CoordinateRange acrossRange = new(across.First, across.Second);
            CoordinateRange upRange = new(up.First, up.Second);
            axes.SetLimits(acrossRange, upRange);
            var ranges = Are(
                axes.GetLimits(),
                Math.Min(across.First, across.Second),
                Math.Max(across.First, across.Second),
                Math.Min(up.First, up.Second),
                Math.Max(up.First, up.Second));
            return partial && x && both && other && fromRect && ranges;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks zooming holds the point under the cursor, follows a drag, and refuses fractions that are not positive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomingAtAPixel_HoldsThePoint()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[1, LimitCases.Width], Gen.Int[1, LimitCases.Height], Gen.Int[1, 8], Drawn.Of),
            static input =>
        {
            var (across, up, column, row, halves) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            var fraction = halves / LimitCases.Half;
            Pixel cursor = new(column, row);
            axes.SetLimits(across.First, across.Second, up.First, up.Second);
            axes.Zoom(cursor, fraction, fraction);
            Pixel corner = new(0, 0);
            axes.Zoom(corner, cursor);
            var untouched = Are(axes.GetLimits(), across.First, across.Second, up.First, up.Second);

            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            var data = plot.RenderManager.LastRender.DataRect;
            var heldX = axes.Bottom.GetCoordinate(cursor.X, data);
            var heldY = axes.Left.GetCoordinate(cursor.Y, data);
            axes.Zoom(cursor, fraction, fraction);
            var zoomed = Are(
                axes.GetLimits(),
                heldX + ((across.First - heldX) / fraction),
                heldX + ((across.Second - heldX) / fraction),
                heldY + ((up.First - heldY) / fraction),
                heldY + ((up.Second - heldY) / fraction));

            axes.SetLimits(across.First, across.Second, up.First, up.Second);
            var expectedX = new CoordinateRange(across.First, across.Second).ZoomedByMouse(column, data.Width);
            var expectedY = new CoordinateRange(up.First, up.Second).ZoomedByMouse(-row, data.Height);
            axes.Zoom(corner, cursor);
            var dragged = Are(axes.GetLimits(), expectedX.Value1, expectedX.Value2, expectedY.Value1, expectedY.Value2);

            var none = 1 - halves;
            var one = (double)halves / halves;
            return untouched && zoomed && dragged
                && LimitCases.Refused(() => axes.Zoom(none, one)) && LimitCases.Refused(() => axes.Zoom(one, none))
                && LimitCases.Refused(() => axes.ZoomIn(none, one)) && LimitCases.Refused(() => axes.ZoomIn(one, none))
                && LimitCases.Refused(() => axes.ZoomOut(none, one)) && LimitCases.Refused(() => axes.ZoomOut(one, none))
                && LimitCases.Refused(() => axes.ZoomOutX(none)) && LimitCases.Refused(() => axes.ZoomOutY(none));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of setting limits lands on the same view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_AreSetEveryWay()
    {
        var number = Gen.Int[-LimitsAndControlCases.Maximum, LimitsAndControlCases.Maximum];
        var span = Gen.Int[1, LimitsAndControlCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, span, number, span, Drawn.Of), static input =>
        {
            var (left, width, bottom, height) = input;
            AxisLimits expected = new(left, left + width, bottom, bottom + height);
            using var plot = new Plot();
            CoordinateRange across = new(left, left + width);
            CoordinateRange up = new(bottom, bottom + height);
            plot.Axes.SetLimits(across, up);
            var fromRanges = plot.Axes.GetLimits();
            plot.Axes.SetLimits(left: left - 1);
            var partly = plot.Axes.GetLimits();
            plot.Axes.SetLimits(null, left + width + 1, bottom - 1, bottom + height);
            var rest = plot.Axes.GetLimits();
            _ = plot.Add.Line(left, bottom, left + width, bottom + height);
            plot.Axes.AutoScale(invertX: true, invertY: true);
            var inverted = plot.Axes.GetLimits();
            plot.Axes.AutoScale(invertX: false, invertY: false);
            var upright = plot.Axes.GetLimits();
            return fromRanges.Equals(expected) && Exactly.Same(partly.Left, left - 1) && Exactly.Same(partly.Right, left + width)
                && Exactly.Same(rest.Right, left + width + 1) && Exactly.Same(rest.Bottom, bottom - 1)
                && inverted.Left > inverted.Right && inverted.Bottom > inverted.Top && upright.Left < upright.Right && upright.Bottom < upright.Top;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the arithmetic of limits, ranges and sizes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task LimitsAndSizes_AddUp()
    {
        var checks = PropertyCheck.Holds(PartCases.Numbers, static input =>
        {
            var (a, b) = input;
            AxisLimits limits = new(0, a, 0, b);
            var expanded = limits.Expanded(a + b, b + a);
            var zoomed = limits.WithZoom(PartCases.Half, PartCases.Half, 0, 0);
            CoordinateRange range = new(0, a);
            CoordinateRange across = new(a - 1, a + b);
            CoordinateOffset offset = new(a, b);
            CoordinateSize size = new(a, b);
            PixelRangeX columns = new(a, a + b);
            PixelRangeY rows = new(a + b, a);
            var narrowed = new CoordinateRange(0, a).ZoomedByFraction(PartCases.Half);
            PixelRect made = new(a, b);
            var placed = new PixelRect(0, a, b, 0).AlignedInside(new(0, PartCases.Side, PartCases.Side, 0), Alignment.UpperLeft, new(0, 0, 0, 0));
            return limits.IsReal && !AxisLimits.Unset.IsReal && expanded.Right >= a + b && expanded.Top >= b + a && PartCases.Near(zoomed.Right - zoomed.Left, a * 1.0 / PartCases.Half)
                && range.Overlaps(across) && range.Expanded(a + b).Max >= a + b && PartCases.Near(offset.X, a) && PartCases.Near(offset.Y, b) && PartCases.Near(size.Width, a)
                && PartCases.Near(size.Height, b)
                && PartCases.Near(columns.Left, a) && PartCases.Near(columns.Right, a + b) && PartCases.Near(rows.Top, a) && PartCases.Near(rows.Bottom, a + b)
                && PartCases.Near(narrowed.Span, a * 1.0 / PartCases.Half)
                && made.Width >= 0 && made.Height >= 0 && PartCases.Near(placed.Left, 0) && PartCases.Near(placed.Top, 0)
                && Angle.FromDegrees(a).Equals(Angle.FromDegrees(a)) && new Range(a, a + b).ToString().Length > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks coordinate ranges against their formulas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateRanges_FollowTheFormulas()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ShapeCases.Four, ShapeCases.Value, Drawn.Of), static input =>
        {
            var ((a, b, c, d), e) = input;
            var range = new CoordinateRange(a, b);
            var other = new CoordinateRange(c, d);
            var min = Math.Min(a, b);
            var max = Math.Max(a, b);
            CoordinateRange rectified = new(min, max);
            CoordinateRange grown = new(Math.Min(min, e), Math.Max(max, e));
            return ShapeCases.Near(range.Min, min) && ShapeCases.Near(range.Max, max) && range.IsInverted == a > b
                && ShapeCases.Near(range.Span, b - a) && ShapeCases.Near(range.Length, max - min) && ShapeCases.Near(range.Center, (a + b) * ShapeCases.Half)
                && range.Contains(e) == (e >= min && e <= max) && range.Overlaps(other) == (min <= other.Max && other.Min <= max)
                && range.Rectified() == rectified && range.Expanded(e) == grown;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each snap rule snaps its own axis, holding only the ends locked on that axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapRules_HoldOnlyTheLocksOfTheirAxis()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SnapCases.Moves, Gen.Bool, Gen.Int[0, 3], Gen.Bool, Drawn.Of), static input =>
        {
            var ((before, after), across, locks, elsewhere) = input;
            if (Math.Abs(after.First - after.Second) <= 0)
            {
                return true;
            }

            using var plot = new Plot();
            var axes = plot.Axes;
            IAxis axis = across ? axes.Bottom : axes.Left;
            axis.TickGenerator = new SteppedTicks(1);
            axes.Rules.Add(across ? new SnapToTicksX(axes.Bottom) : new SnapToTicksY(axes.Left));
            Set(plot, across, before);
            _ = plot.GetImage(SnapCases.Side, SnapCases.Side);

            // Locks on the other axis of the same direction, which must change nothing here.
            if (elsewhere)
            {
                axes.Rules.Add(across ? new LockedHorizontal(axes.Top, 0, 1) : new LockedVertical(axes.Right, 0, 1));
                axes.Rules.Add(across ? new LockedLeft(axes.Top, 0) : new LockedBottom(axes.Right, 0));
                axes.Rules.Add(across ? new LockedRight(axes.Top, 1) : new LockedTop(axes.Right, 1));
            }

            var whole = locks == Grow;
            if (locks == 1)
            {
                axes.Rules.Insert(0, across ? new LockedLeft(axes.Bottom, before.First) : new LockedBottom(axes.Left, before.First));
            }
            else if (locks == Keep)
            {
                axes.Rules.Insert(0, across ? new LockedRight(axes.Bottom, before.Second) : new LockedTop(axes.Left, before.Second));
            }
            else if (whole)
            {
                axes.Rules.Insert(0, across ? new LockedHorizontal(axes.Bottom, before.First, before.Second) : new LockedVertical(axes.Left, before.First, before.Second));
            }

            Set(plot, across, after);
            _ = plot.GetImage(SnapCases.Side, SnapCases.Side);
            var actual = axis.Range;
            var held = Drawn.Of(locks == 1 ? before.First : after.First, locks == Keep ? before.Second : after.Second);
            var expected = whole || Math.Abs(held.First - held.Second) <= 0 ? before : SnapCases.Model(before, held, locks == 1, locks == Keep, 1);
            return !(whole || Math.Abs(held.First - held.Second) > 0) || (SnapCases.Near(actual.Value1, expected.First) && SnapCases.Near(actual.Value2, expected.Second));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a move no larger than rounding, far from zero, is not taken for a new view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Snapping_IgnoresRounding()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SnapCases.Views, Gen.Bool, Drawn.Of), static input =>
        {
            var (view, across) = input;
            var first = view.First + SnapCases.Distant;
            var second = view.Second + SnapCases.Distant;
            using var plot = new Plot();
            IAxis axis = across ? plot.Axes.Bottom : plot.Axes.Left;
            axis.TickGenerator = new SteppedTicks(1);
            Set(plot, across, Drawn.Of(first, second));
            _ = plot.GetImage(SnapCases.Side, SnapCases.Side);
            var nudged = Drawn.Of(first + SnapCases.Rounding, second + SnapCases.Rounding);
            Set(plot, across, nudged);
            using var surface = Drawing.CreateSurface(SnapCases.Side, SnapCases.Side);
            using RenderPack pack = new(plot, new(0, SnapCases.Side, SnapCases.Side, 0), surface.Canvas);
            TickSnapping.Snap(pack, axis, SnapCases.Side, false, false);
            var actual = axis.Range;
            return actual.Value1.CompareTo(nudged.First) == 0 && actual.Value2.CompareTo(nudged.Second) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
