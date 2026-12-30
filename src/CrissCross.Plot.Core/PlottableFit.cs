// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Works out the limits that hold the data of chosen plottables.</summary>
internal static class PlottableFit
{
    /// <summary>Gets the limits of the chosen plottables that are on a plot.</summary>
    /// <param name="axes">The axes of the plot, which give new plottables their default axes.</param>
    /// <param name="onPlot">The plottables on the plot.</param>
    /// <param name="chosen">The plottables to fit. Those not on the plot are ignored.</param>
    /// <param name="limits">The limits, which have no values when none of the chosen plottables is on the plot.</param>
    /// <returns><see langword="false"/> when the sequence is empty, so that nothing should change.</returns>
    internal static bool TryGetLimits(AxisManager axes, List<IPlottable> onPlot, IEnumerable<IPlottable> chosen, out AxisLimits limits)
    {
        if (IsEmpty(chosen))
        {
            limits = default;
            return false;
        }

        axes.ReplaceNullAxesWithDefaults();

        List<IPlottable> found = [];
        foreach (var plottable in chosen)
        {
            if (onPlot.Contains(plottable))
            {
                found.Add(plottable);
            }
        }

        limits = new(found.ToArray());
        return true;
    }

    /// <summary>Determines whether a sequence holds no plottables.</summary>
    /// <param name="plottables">The plottables to inspect.</param>
    /// <returns><see langword="true"/> when the sequence is empty.</returns>
    private static bool IsEmpty(IEnumerable<IPlottable> plottables)
    {
        using var enumerator = plottables.GetEnumerator();
        return !enumerator.MoveNext();
    }
}
