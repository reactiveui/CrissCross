// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisPanels;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the axis manager: the axes and panels it holds, the limits it sets and the styles it spreads.</summary>
internal static class AxisManagerCases
{
    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 100;

    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>The number of sides of a plot.</summary>
    internal const int Sides = 4;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Makes limits with a size.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>> Limits =
        Gen.Select(Gen.Int[-Largest, Largest], Gen.Int[1, Largest], Gen.Int[-Largest, Largest], Gen.Int[1, Largest], Drawn.Of);

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Counts items.</summary>
    /// <param name="items">The items.</param>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int Count(IEnumerable<IAxis> items) => new List<IAxis>(items).Count;

    /// <summary>Adds an axis to a side, either making it first or letting the manager make it.</summary>
    /// <param name="axes">The manager.</param>
    /// <param name="edge">The side.</param>
    /// <param name="given">Whether the axis is made first.</param>
    /// <returns>The axis added.</returns>
    internal static IAxis Add(AxisManager axes, Edge edge, bool given)
    {
        if (!given)
        {
            return edge switch
            {
                Edge.Left => axes.AddLeftAxis(),
                Edge.Right => axes.AddRightAxis(),
                Edge.Bottom => axes.AddBottomAxis(),
                _ => axes.AddTopAxis(),
            };
        }

        switch (edge)
        {
            case Edge.Left:
            {
                var left = new LeftAxis();
                axes.AddLeftAxis(left);
                return left;
            }

            case Edge.Right:
            {
                var right = new RightAxis();
                axes.AddYAxis(right);
                return right;
            }

            case Edge.Bottom:
            {
                var bottom = new BottomAxis();
                axes.AddBottomAxis(bottom);
                return bottom;
            }

            default:
            {
                var top = new TopAxis();
                axes.AddTopAxis(top);
                return top;
            }
        }
    }
}
