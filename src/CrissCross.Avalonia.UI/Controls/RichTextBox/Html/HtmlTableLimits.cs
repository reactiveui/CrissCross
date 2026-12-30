// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Bounds the grid of a table, which spans make much larger than the markup that asks for it.</summary>
internal static class HtmlTableLimits
{
    /// <summary>Refuses a grid that is over the limits.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <param name="limits">The limits.</param>
    /// <exception cref="InvalidDataException">The table has too many columns or cells.</exception>
    internal static void Check(long rows, long columns, ControlResourceLimits limits)
    {
        // Dividing keeps the sum safe whatever the sizes are.
        if (columns <= limits.MaximumTableColumns && (columns <= 0 || rows <= limits.MaximumTableCells / columns))
        {
            return;
        }

        throw new InvalidDataException("A table has more columns or cells than the editor accepts.");
    }

    /// <summary>Counts the grid cells of all the tables of one document.</summary>
    /// <param name="limits">The limits.</param>
    internal sealed class Total(ControlResourceLimits limits)
    {
        /// <summary>The number of cells counted.</summary>
        private long _cells;

        /// <summary>Counts more cells.</summary>
        /// <param name="cells">The number of cells.</param>
        /// <exception cref="InvalidDataException">The tables together have too many cells.</exception>
        internal void Add(long cells)
        {
            // The count never passes the limit, so the subtraction cannot overflow.
            if (cells <= limits.MaximumDocumentTableCells - _cells)
            {
                _cells += cells;
                return;
            }

            throw new InvalidDataException("The tables of the document cover more cells than the editor accepts.");
        }
    }
}
