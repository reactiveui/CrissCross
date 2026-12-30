// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that each item with handles moves the part that was grabbed to where it is dragged.</summary>
internal static class InteractiveCases
{
    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 30;

    /// <summary>Half the size of the area round the pointer.</summary>
    internal const double Reach = 0.25;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>Makes a low end, a length, a position across and a place to drag to.</summary>
    internal static readonly Gen<Drawn<int, int, int, int, int>> Drags =
        Gen.Select(Gen.Int[-Largest, Largest], Gen.Int[1 + 1, Largest], Gen.Int[-Largest, Largest], Gen.Int[-Largest, Largest], Gen.Int[-Largest, Largest], Drawn.Of);

    /// <summary>Gets the area round a pointer.</summary>
    /// <param name="x">The pointer's X.</param>
    /// <param name="y">The pointer's Y.</param>
    /// <returns>The area.</returns>
    internal static CoordinateRect Around(double x, double y) => new(x - Reach, x + Reach, y - Reach, y + Reach);

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Same(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Grabs an item and drags it.</summary>
    /// <param name="item">The item.</param>
    /// <param name="grab">The area round the pointer when it presses.</param>
    /// <param name="to">Where the pointer goes.</param>
    /// <returns>Whether there was something to grab.</returns>
    internal static bool Drag(IHasInteractiveHandles item, in CoordinateRect grab, Coordinates to)
    {
        if (item.GetHandle(grab) is not { } handle)
        {
            return false;
        }

        item.PressHandle(handle);
        item.MoveHandle(handle, to);
        item.ReleaseHandle(handle);
        return true;
    }
}
