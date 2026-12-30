// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Generates where draggable items are and where the pointer goes, and asks them for their handles.</summary>
internal static class HandleCases
{
    /// <summary>The number of the third handle.</summary>
    internal const int Third = 2;

    /// <summary>The number of the fourth handle.</summary>
    internal const int Fourth = 3;

    /// <summary>The number of the fifth handle.</summary>
    internal const int Fifth = 4;

    /// <summary>The furthest a position is from nought.</summary>
    private const int Reach = 40;

    /// <summary>Half the side of the area the pointer covers.</summary>
    private const double Touch = 0.25;

    /// <summary>A distance that no item reaches.</summary>
    private const double Away = 1000;

    /// <summary>The inputs drawn for each rule.</summary>
    private const int Iterations = 300;

    /// <summary>Gets two different corners, an even number apart so their middle is whole, and a place to drag to.</summary>
    private static Gen<Shape> Shapes => Gen.Select(
        Number,
        Number,
        Apart,
        Apart,
        Number,
        Number,
        static (x, y, width, height, toX, toY) => new Shape(x, y, x + width, y + height, toX, toY));

    /// <summary>Gets a whole position.</summary>
    private static Gen<double> Number => Gen.Int[-Reach, Reach].Select(static value => (double)value);

    /// <summary>Gets an even distance other than nought, either way.</summary>
    private static Gen<double> Apart => Gen.Select(Gen.Int[1, Reach], Gen.Bool, static (half, forward) => (double)(forward ? half + half : -(half + half)));

    /// <summary>Checks a rule over generated shapes.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The number of shapes checked.</returns>
    internal static long Holds(Func<Shape, bool> rule)
    {
        var count = 0L;
        Shapes.Sample(
            shape =>
            {
                _ = Interlocked.Increment(ref count);
                return rule(shape);
            },
            iter: Iterations,
            threads: 1);
        return count;
    }

    /// <summary>Gets the small area round a place the pointer is over.</summary>
    /// <param name="x">The place across.</param>
    /// <param name="y">The place up.</param>
    /// <returns>The area.</returns>
    internal static CoordinateRect At(double x, double y) => new(x - Touch, x + Touch, y - Touch, y + Touch);

    /// <summary>Gets a small area no item reaches.</summary>
    /// <returns>The area.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static CoordinateRect Elsewhere() => At(Away, Away);

    /// <summary>Checks two positions are exactly the same.</summary>
    /// <param name="actual">The position found.</param>
    /// <param name="expected">The position wanted.</param>
    /// <returns>Whether they are.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Same(double actual, double expected) => actual.CompareTo(expected) == 0;

    /// <summary>Finds the handle of an item at a place.</summary>
    /// <param name="item">The item.</param>
    /// <param name="x">The place across.</param>
    /// <param name="y">The place up.</param>
    /// <returns>The number of the handle there, or a negative number where there is none.</returns>
    internal static int IndexAt(IHasInteractiveHandles item, double x, double y) => item.GetHandle(At(x, y))?.Index ?? -1;

    /// <summary>Takes hold of the handle at a place, drags it and lets go.</summary>
    /// <param name="item">The item.</param>
    /// <param name="x">The place across.</param>
    /// <param name="y">The place up.</param>
    /// <param name="to">Where to drag to.</param>
    /// <returns>Whether there was a handle, which pressing and releasing leave the item where it is.</returns>
    internal static bool Drag(IHasInteractiveHandles item, double x, double y, Coordinates to)
    {
        if (item.GetHandle(At(x, y)) is not { } handle || handle.Parent != item)
        {
            return false;
        }

        var before = ((IPlottable)item).GetAxisLimits();
        item.PressHandle(handle);
        item.ReleaseHandle(handle);
        var unmoved = before.Equals(((IPlottable)item).GetAxisLimits());
        item.PressHandle(handle);
        item.MoveHandle(handle, to);
        item.ReleaseHandle(handle);
        return unmoved;
    }

    /// <summary>Two corners and a place to drag to.</summary>
    /// <param name="X1">The first place across.</param>
    /// <param name="Y1">The first place up.</param>
    /// <param name="X2">The second place across.</param>
    /// <param name="Y2">The second place up.</param>
    /// <param name="ToX">Where a drag ends, across.</param>
    /// <param name="ToY">Where a drag ends, up.</param>
    internal readonly record struct Shape(double X1, double Y1, double X2, double Y2, double ToX, double ToY)
    {
        /// <summary>Gets the middle across.</summary>
        internal double MiddleX => (X1 + X2) / (1 + 1);

        /// <summary>Gets the middle up.</summary>
        internal double MiddleY => (Y1 + Y2) / (1 + 1);

        /// <summary>Gets where a drag ends.</summary>
        internal Coordinates To => new(ToX, ToY);
    }
}
