// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each axis rule gives the view it promises, on normal and reversed axes.</summary>
internal static class AxisRuleCases
{
    /// <summary>The default width of a drawing.</summary>
    internal const int Width = 400;

    /// <summary>The default height of a drawing.</summary>
    internal const int Height = 300;

    /// <summary>The largest value on an axis.</summary>
    internal const int MaximumValue = 100;

    /// <summary>Half of the distance between whole numbers.</summary>
    internal const double HalfUnit = 0.5;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The largest pan that is held, as a share of the ticks of the view that stays.</summary>
    internal const double WiderStepShare = 1.25;

    /// <summary>Makes ranges, half of them reversed.</summary>
    internal static readonly Gen<CoordinateRange> Ranges =
        from start in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        from reversed in Gen.Bool
        select reversed ? new CoordinateRange(start + length, start) : new CoordinateRange(start, start + length);

    /// <summary>Makes a view, and limits for a rule to apply.</summary>
    internal static readonly Gen<Drawn<CoordinateRange, CoordinateRange, CoordinateRange, CoordinateRange>> Views =
        Gen.Select(Ranges, Ranges, Ranges.Select(static range => range.Rectified()), Ranges.Select(static range => range.Rectified()), Drawn.Of);

    /// <summary>Makes a view, limits to move it to, and which ends are locked. A locked end never meets the other end, as that leaves no axis.</summary>
    internal static readonly Gen<Drawn<Drawn<CoordinateRange, CoordinateRange, CoordinateRange, CoordinateRange>, bool, bool>> SnapViews =
        Gen.Select(Gen.Select(Ranges, Ranges, Ranges, Ranges, Drawn.Of), Gen.Bool, Gen.Bool, Drawn.Of)
            .Where(static input => HasLength(input.First.First, input.First.Third, input.Second, input.Third) && HasLength(input.First.Second, input.First.Fourth, input.Second, input.Third));

    /// <summary>Draws a view with a rule, and checks the result keeps its direction.</summary>
    /// <param name="x">The horizontal range before.</param>
    /// <param name="y">The vertical range before.</param>
    /// <param name="create">Creates the rule.</param>
    /// <param name="check">Checks the ranges after.</param>
    /// <returns>Whether the check passes and both axes keep their direction.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Applies(in CoordinateRange x, in CoordinateRange y, Func<Plot, IAxisRule> create, Func<CoordinateRange, CoordinateRange, bool> check)
    {
        var reversedX = x.IsInverted;
        var reversedY = y.IsInverted;
        return Locks(x, y, create, (newX, newY) => newX.IsInverted == reversedX && newY.IsInverted == reversedY && check(newX, newY));
    }

    /// <summary>Draws a view with a rule, and checks the result.</summary>
    /// <param name="x">The horizontal range before.</param>
    /// <param name="y">The vertical range before.</param>
    /// <param name="create">Creates the rule.</param>
    /// <param name="check">Checks the ranges after.</param>
    /// <returns>Whether the check passes.</returns>
    internal static bool Locks(in CoordinateRange x, in CoordinateRange y, Func<Plot, IAxisRule> create, Func<CoordinateRange, CoordinateRange, bool> check)
    {
        using var plot = Open(x, y);
        plot.Axes.Rules.Add(create(plot));
        plot.DrawLayout();
        return check(plot.Axes.Bottom.Range, plot.Axes.Left.Range);
    }

    /// <summary>Opens a plot with a square drawing area.</summary>
    /// <param name="x">The horizontal range.</param>
    /// <param name="y">The vertical range.</param>
    /// <param name="hasTicks">Whether the axes have ticks. Measuring their labels takes most of the time.</param>
    /// <returns>The plot, drawn once.</returns>
    internal static Plot Open(in CoordinateRange x, in CoordinateRange y, bool hasTicks = false)
    {
        var plot = new Plot();
        if (!hasTicks)
        {
            plot.Axes.Bottom.TickGenerator = new EmptyTickGenerator();
            plot.Axes.Left.TickGenerator = new EmptyTickGenerator();
        }

        plot.Layout.Fixed(new PixelRect(Width - Height, Width, Height, 0));
        _ = plot.Add.Marker(x.Center, y.Center);
        plot.Axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2);
        plot.DrawLayout();
        return plot;
    }

    /// <summary>Checks the ends of an axis are where its ticks are, or where they are locked. A view that does not change, or pans less than a tick, may stay as it was.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="before">The range before.</param>
    /// <param name="wanted">The range asked for.</param>
    /// <param name="locksStart">Whether the start is locked.</param>
    /// <param name="locksEnd">Whether the end is locked.</param>
    /// <returns>Whether both ends are right.</returns>
    internal static bool Snaps(IAxis axis, in CoordinateRange before, in CoordinateRange wanted, bool locksStart, bool locksEnd)
    {
        var ticks = Array.FindAll(axis.TickGenerator.Ticks, static tick => tick.IsMajor);
        var spacing = Math.Abs(ticks[1].Position - ticks[0].Position);
        var asked = Lock(before, wanted, locksStart, locksEnd);
        if (MayStay(before, asked, spacing) && IsSame(axis.Range, before))
        {
            return true;
        }

        return (axis.Min > axis.Max) == asked.IsInverted
            && (locksStart ? IsClose(axis.Min, before.Value1) : IsClose(Math.IEEERemainder(axis.Min, spacing), 0))
            && (locksEnd ? IsClose(axis.Max, before.Value2) : IsClose(Math.IEEERemainder(axis.Max, spacing), 0));
    }

    /// <summary>Puts the locked ends of a range back.</summary>
    /// <param name="before">The range before.</param>
    /// <param name="wanted">The range asked for.</param>
    /// <param name="locksStart">Whether the start is locked.</param>
    /// <param name="locksEnd">Whether the end is locked.</param>
    /// <returns>The range.</returns>
    internal static CoordinateRange Lock(in CoordinateRange before, in CoordinateRange wanted, bool locksStart, bool locksEnd) =>
        new(locksStart ? before.Value1 : wanted.Value1, locksEnd ? before.Value2 : wanted.Value2);

    /// <summary>Checks an axis still has a length once its locked ends are put back.</summary>
    /// <param name="before">The range before.</param>
    /// <param name="limits">The limits to move to.</param>
    /// <param name="locksStart">Whether the start is locked.</param>
    /// <param name="locksEnd">Whether the end is locked.</param>
    /// <returns>Whether it does.</returns>
    internal static bool HasLength(in CoordinateRange before, in CoordinateRange limits, bool locksStart, bool locksEnd) =>
        Lock(before, limits, locksStart, locksEnd).Length > 0;

    /// <summary>Checks a view does not change, or pans less than a tick.</summary>
    /// <param name="before">The range before.</param>
    /// <param name="asked">The range asked for, once locked edges are put back.</param>
    /// <param name="spacing">The distance between ticks.</param>
    /// <returns>Whether the view may stay as it was.</returns>
    internal static bool MayStay(in CoordinateRange before, in CoordinateRange asked, double spacing)
    {
        var startShift = asked.Value1 - before.Value1;
        var endShift = asked.Value2 - before.Value2;

        // A pan is held by the ticks of the view asked for. Those can be one tick size wider than the ticks of the view
        // that stays, and half of five is a quarter more than two.
        var held = spacing * WiderStepShare;
        return IsSame(asked, before) || (startShift * endShift > 0 && Math.Abs(startShift) < held && Math.Abs(endShift) < held);
    }

    /// <summary>Checks one range holds another.</summary>
    /// <param name="outer">The outer range.</param>
    /// <param name="inner">The inner range.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Holds(in CoordinateRange outer, in CoordinateRange inner) => inner.Min >= outer.Min - Tolerance && inner.Max <= outer.Max + Tolerance;

    /// <summary>Checks a range has a length and the same middle as before.</summary>
    /// <param name="range">The range.</param>
    /// <param name="before">The range before.</param>
    /// <param name="length">The length.</param>
    /// <returns>Whether it does.</returns>
    internal static bool IsLength(in CoordinateRange range, in CoordinateRange before, double length) => IsClose(range.Length, length) && IsClose(range.Center, before.Center);

    /// <summary>Checks a unit has the same size on both axes. The drawing area is square.</summary>
    /// <param name="x">The horizontal range.</param>
    /// <param name="y">The vertical range.</param>
    /// <returns>Whether it does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsSquare(in CoordinateRange x, in CoordinateRange y) => IsClose(x.Length, y.Length);

    /// <summary>Checks two ranges have the same ends.</summary>
    /// <param name="actual">The range found.</param>
    /// <param name="expected">The range wanted.</param>
    /// <returns>Whether they match.</returns>
    internal static bool IsSame(in CoordinateRange actual, in CoordinateRange expected) => IsClose(actual.Value1, expected.Value1) && IsClose(actual.Value2, expected.Value2);

    /// <summary>Compares two values, allowing for rounding.</summary>
    /// <param name="actual">The value found.</param>
    /// <param name="expected">The value wanted.</param>
    /// <returns>Whether they are close.</returns>
    internal static bool IsClose(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
