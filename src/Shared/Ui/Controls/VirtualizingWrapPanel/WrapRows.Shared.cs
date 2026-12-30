// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The arithmetic of equally sized items wrapped into rows. Width runs along a row.</summary>
internal static class WrapRows
{
    /// <summary>The number of outer edges that share the space at the start and the end.</summary>
    private const int OuterEdgeCount = 2;

    /// <summary>Keeps a scroll offset between the start of the content and the last full viewport.</summary>
    /// <param name="offset">The requested offset.</param>
    /// <param name="viewport">The visible length.</param>
    /// <param name="extent">The content length.</param>
    /// <returns>The offset to use.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double ClampOffset(double offset, double viewport, double extent) =>
        Math.Clamp(offset, 0D, Math.Max(0D, extent - viewport));

    /// <summary>Gets how many items fit in one row.</summary>
    /// <param name="width">The row length, which may be infinite.</param>
    /// <param name="itemWidth">The length of one item.</param>
    /// <param name="count">The number of items.</param>
    /// <returns>Every item for an endless row, and otherwise at least one. Items without a length all fit in one row.</returns>
    internal static int ItemsPerRow(double width, double itemWidth, int count)
    {
        if (double.IsInfinity(width))
        {
            return count;
        }

        // Dividing by a missing length would overflow the index arithmetic.
        return itemWidth > 0D ? Math.Max(1, (int)Math.Floor(width / itemWidth)) : Math.Max(1, count);
    }

    /// <summary>Gets the gaps between items and at the ends of a row.</summary>
    /// <param name="mode">How the unused space is shared.</param>
    /// <param name="width">The row length.</param>
    /// <param name="itemWidth">The arranged length of one item.</param>
    /// <param name="itemsPerRow">The number of items in a row.</param>
    /// <returns>The gap between items and the gap before the first item. An empty or endless row has none.</returns>
    internal static RowSpacing Spacing(SpacingMode mode, double width, double itemWidth, int itemsPerRow)
    {
        if (itemsPerRow <= 0 || double.IsInfinity(width))
        {
            return default;
        }

        var unused = Math.Max(0D, width - (itemWidth * itemsPerRow));
        var uniform = unused / (itemsPerRow + 1);
        return mode switch
        {
            SpacingMode.Uniform => new(uniform, uniform),
            SpacingMode.BetweenItemsOnly => new(unused / Math.Max(itemsPerRow - 1, 1), 0D),
            SpacingMode.StartAndEndOnly => new(0D, unused / OuterEdgeCount),
            _ => default,
        };
    }
}
