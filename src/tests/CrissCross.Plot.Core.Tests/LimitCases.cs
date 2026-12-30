// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks axis limits, rules, margins and layouts against arithmetic done here.</summary>
internal static class LimitCases
{
    /// <summary>The largest generated limit.</summary>
    internal const int Far = 100;

    /// <summary>The width of a picture.</summary>
    internal const int Width = 400;

    /// <summary>The height of a picture.</summary>
    internal const int Height = 250;

    /// <summary>The error allowed where rounding builds up.</summary>
    internal const double Close = 1e-6;

    /// <summary>The divisor that halves.</summary>
    internal const double Half = 2;

    /// <summary>The third of the four cases.</summary>
    internal const int Third = 2;

    /// <summary>A factor that lengthens labels.</summary>
    internal const double Billion = 1e9;

    /// <summary>A share just short of all, to allow for the data area changing between passes.</summary>
    internal const double Nearly = 0.8;

    /// <summary>The share of the span the autoscaler adds at each side.</summary>
    internal const double SideMargin = 0.05;

    /// <summary>The share of the span the autoscaler adds above and below.</summary>
    internal const double EndMargin = 0.075;

    /// <summary>The end of the range shown when there is no data.</summary>
    internal const int Unset = 10;

    /// <summary>Generates two different ends of an axis, in either order.</summary>
    internal static readonly Gen<Drawn<double, double>> SampleEnds = Gen.Select(Gen.Int[-Far, Far], Gen.Int[1, Far], Gen.Bool, Drawn.Of)
        .Select(static Drawn<double, double> (input) => input.Third
            ? new((double)input.First + input.Second, (double)input.First)
            : new((double)input.First, (double)input.First + input.Second));

    /// <summary>The locks an axis can be given.</summary>
    internal enum Lock
    {
        /// <summary>The left end of an axis.</summary>
        Left = 0,

        /// <summary>The right end of an axis.</summary>
        Right = 1,

        /// <summary>The bottom end of an axis.</summary>
        Bottom = 2,

        /// <summary>The top end of an axis.</summary>
        Top = 3,

        /// <summary>Both ends across.</summary>
        Horizontal = 4,

        /// <summary>Both ends up.</summary>
        Vertical = 5,

        /// <summary>The middle across.</summary>
        CenterX = 6,

        /// <summary>The middle up.</summary>
        CenterY = 7,
    }

    /// <summary>The ends chosen.</summary>
    [Flags]
    internal enum Ends
    {
        /// <summary>No end chosen.</summary>
        None = 0,

        /// <summary>The left end of an axis.</summary>
        Left = 1 << 0,

        /// <summary>The right end of an axis.</summary>
        Right = 1 << 1,

        /// <summary>The bottom end of an axis.</summary>
        Bottom = 1 << 2,

        /// <summary>The top end of an axis.</summary>
        Top = 1 << 3,

        /// <summary>All four ends.</summary>
        All = Left | Right | Bottom | Top,
    }

    /// <summary>Works out a view held inside limits, or around them.</summary>
    /// <param name="first">The first end.</param>
    /// <param name="second">The second end.</param>
    /// <param name="low">The lower limit.</param>
    /// <param name="high">The upper limit.</param>
    /// <param name="inside">Whether the view must stay inside.</param>
    /// <returns>The ends.</returns>
    internal static Drawn<double, double> Bounded(double first, double second, double low, double high, bool inside)
    {
        var inverted = first > second;
        var a = Math.Min(first, second);
        var b = Math.Max(first, second);
        var width = inside ? Math.Min(b - a, high - low) : Math.Max(b - a, high - low);
        if (inside ? b > high : b < high)
        {
            a = high - width;
            b = high;
        }

        if (inside ? a < low : a > low)
        {
            a = low;
            b = low + width;
        }

        return inverted ? new(b, a) : new(a, b);
    }

    /// <summary>Works out a view cut or stretched about its middle.</summary>
    /// <param name="first">The first end.</param>
    /// <param name="second">The second end.</param>
    /// <param name="span">The limit on the span.</param>
    /// <param name="least">Whether the limit is the least span.</param>
    /// <returns>The ends.</returns>
    internal static Drawn<double, double> Spanned(double first, double second, double span, bool least)
    {
        var length = Math.Abs(second - first);
        if (least ? length < span : length > span)
        {
            return Sized(first, second, span);
        }

        return new(first, second);
    }

    /// <summary>Gives a view a length about its middle.</summary>
    /// <param name="first">The first end.</param>
    /// <param name="second">The second end.</param>
    /// <param name="length">The length.</param>
    /// <returns>The ends, in the direction they ran.</returns>
    internal static Drawn<double, double> Sized(double first, double second, double length)
    {
        var center = (first + second) / Half;
        var half = first > second ? -length / Half : length / Half;
        return new(center - half, center + half);
    }

    /// <summary>Gets the view covering two, running the way the first runs.</summary>
    /// <param name="first">The first end of the view.</param>
    /// <param name="second">The second end of the view.</param>
    /// <param name="one">One end wanted.</param>
    /// <param name="other">The other end wanted.</param>
    /// <returns>The ends.</returns>
    internal static Drawn<double, double> Union(double first, double second, double one, double other)
    {
        var low = Math.Min(Math.Min(first, second), Math.Min(one, other));
        var high = Math.Max(Math.Max(first, second), Math.Max(one, other));
        return first > second ? new(high, low) : new(low, high);
    }

    /// <summary>Gets whether limits are the ones expected.</summary>
    /// <param name="actual">The limits.</param>
    /// <param name="left">The left end.</param>
    /// <param name="right">The right end.</param>
    /// <param name="bottom">The bottom end.</param>
    /// <param name="top">The top end.</param>
    /// <returns><see langword="true"/> when all four are close.</returns>
    internal static bool Are(in AxisLimits actual, double left, double right, double bottom, double top) =>
        Near(actual.Left, left) && Near(actual.Right, right) && Near(actual.Bottom, bottom) && Near(actual.Top, top);

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="actual">The number.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns><see langword="true"/> when close.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) <= Close * Math.Max(1, Math.Abs(expected));

    /// <summary>Gets whether an action refused its arguments.</summary>
    /// <param name="act">The action.</param>
    /// <returns><see langword="true"/> when it threw an argument error.</returns>
    internal static bool Refused(Action act)
    {
        try
        {
            act();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }
}
