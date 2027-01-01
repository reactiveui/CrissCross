// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>The rules every pie style plot shares.</summary>
public static class PieRules
{
    /// <summary>The angle the first slice starts at, in degrees.</summary>
    internal const double DefaultRotationDegrees = -90;

    /// <summary>Makes a legend item for each slice.</summary>
    /// <param name="slices">The slices.</param>
    /// <returns>A new list of the items.</returns>
    public static List<LegendItem> GetLegendItems(IList<PieSlice> slices)
    {
        ArgumentExceptionHelper.ThrowIfNull(slices);

        List<LegendItem> items = [with(capacity: slices.Count)];
        for (var index = 0; index < slices.Count; index++)
        {
            var slice = slices[index];
            items.Add(new LegendItem { LabelText = slice.LegendText, FillStyle = slice.Fill });
        }

        return items;
    }
}
