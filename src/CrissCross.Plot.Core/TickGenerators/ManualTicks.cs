// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.TickGenerators;

/// <summary>The rules of the tick generators whose ticks are given by the caller.</summary>
internal static class ManualTicks
{
    /// <summary>Picks the ticks whose positions are inside a range, in the order they were added.</summary>
    /// <param name="ticks">The ticks that were added.</param>
    /// <param name="range">The visible range.</param>
    /// <param name="held">The ticks picked the last time, which are given again when nothing changed.</param>
    /// <returns>The picked ticks.</returns>
    internal static PickedTicks PickInside(List<Tick> ticks, in CoordinateRange range, PickedTicks held)
    {
        var count = 0;
        foreach (var tick in ticks)
        {
            if (range.Contains(tick.Position))
            {
                count++;
            }
        }

        if (count == held.Ticks.Length && AreHeld(ticks, in range, held.Ticks))
        {
            return held;
        }

        if (count == 0)
        {
            return PickedTicks.None;
        }

        var visibleTicks = new Tick[count];
        var next = 0;
        foreach (var tick in ticks)
        {
            if (!range.Contains(tick.Position))
            {
                continue;
            }

            visibleTicks[next] = tick;
            next++;
        }

        return new(visibleTicks);
    }

    /// <summary>Checks whether the ticks inside a range are the ones picked before.</summary>
    /// <param name="ticks">The ticks that were added.</param>
    /// <param name="range">The visible range.</param>
    /// <param name="held">The ticks picked before, as many as there are inside the range.</param>
    /// <returns>Whether they are the same, in the same order.</returns>
    internal static bool AreHeld(List<Tick> ticks, in CoordinateRange range, Tick[] held)
    {
        var next = 0;
        foreach (var tick in ticks)
        {
            if (!range.Contains(tick.Position))
            {
                continue;
            }

            if (held[next] != tick)
            {
                return false;
            }

            next++;
        }

        return true;
    }

    /// <summary>Checks that there is a label for each position.</summary>
    /// <param name="positionCount">The number of positions.</param>
    /// <param name="labelCount">The number of labels.</param>
    /// <exception cref="ArgumentException">The numbers differ.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ThrowIfLengthsDiffer(int positionCount, int labelCount)
    {
        if (positionCount != labelCount)
        {
            throw new ArgumentException("positions must have same length as labels");
        }
    }
}
