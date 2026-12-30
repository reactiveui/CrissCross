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
    /// <returns>The picked ticks.</returns>
    internal static PickedTicks PickInside(List<Tick> ticks, in CoordinateRange range)
    {
        List<Tick> visibleTicks = [];
        foreach (var tick in ticks)
        {
            if (range.Contains(tick.Position))
            {
                visibleTicks.Add(tick);
            }
        }

        return new([.. visibleTicks]);
    }

    /// <summary>Insists that there is one label for each position.</summary>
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
