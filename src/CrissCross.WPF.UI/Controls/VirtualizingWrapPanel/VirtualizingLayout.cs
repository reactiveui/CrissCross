// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The layout arithmetic of the virtualizing panels, along the panel's own axes.</summary>
/// <remarks>Width runs along a row and height runs along the scroll direction.</remarks>
internal static class VirtualizingLayout
{
    /// <inheritdoc cref="WrapRows.ClampOffset"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double ClampOffset(double offset, double viewport, double extent) =>
        WrapRows.ClampOffset(offset, viewport, extent);

    /// <inheritdoc cref="WrapRows.ItemsPerRow"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int ItemsPerRow(double width, double itemWidth, int count) =>
        WrapRows.ItemsPerRow(width, itemWidth, count);

    /// <inheritdoc cref="WrapRows.Spacing"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static RowSpacing Spacing(SpacingMode mode, double width, double itemWidth, int itemsPerRow) =>
        WrapRows.Spacing(mode, width, itemWidth, itemsPerRow);

    /// <summary>Splits a group's rows into those before the view, in it and after it.</summary>
    /// <param name="offset">The number of rows scrolled past; negative while the group's heading is still in view.</param>
    /// <param name="viewport">The number of rows that fit in the view.</param>
    /// <param name="total">The number of rows in the group.</param>
    /// <returns>The three counts, which add up to the total.</returns>
    internal static RowSplit VisibleRows(double offset, double viewport, int total)
    {
        var before = Math.Min(Math.Max((int)Math.Floor(offset), 0), total);
        var inView = Math.Min(Math.Max((int)Math.Ceiling(viewport), 0), total - before);
        return new(before, inView, total - before - inView);
    }

    /// <summary>Gets the row that holds a distance from the start of the content.</summary>
    /// <param name="location">The distance along the scroll axis.</param>
    /// <param name="rowHeight">The length of one row.</param>
    /// <param name="count">The number of items.</param>
    /// <param name="itemsPerRow">The number of items in a row.</param>
    /// <returns>The row, between zero and the row count inclusive.</returns>
    internal static int RowIndex(double location, double rowHeight, int count, int itemsPerRow)
    {
        var row = (int)Math.Floor(location / rowHeight);
        var rows = (int)Math.Ceiling((double)count / itemsPerRow);

        return Math.Max(Math.Min(row, rows), 0);
    }

    /// <summary>Gets the items to create for a panel without groups.</summary>
    /// <param name="offset">The scroll offset.</param>
    /// <param name="viewport">The visible length.</param>
    /// <param name="extent">The content length.</param>
    /// <param name="grid">The rows of items.</param>
    /// <param name="cache">The extra content to keep around the viewport.</param>
    /// <returns>The first and last item index, inclusive.</returns>
    internal static ItemRange FlatRange(double offset, double viewport, double extent, in RowGrid grid, in ViewportCache cache)
    {
        var (rowHeight, itemsPerRow, count) = grid;
        var (length, unit) = cache;
        var start = offset;
        var end = offset + viewport;

        if (unit == VirtualizationCacheLengthUnit.Pixel)
        {
            start = Math.Max(start - length.CacheBeforeViewport, 0);
            end = Math.Min(end + length.CacheAfterViewport, extent);
        }

        var startIndex = RowIndex(start, rowHeight, count, itemsPerRow) * itemsPerRow;
        var endRow = RowIndex(end, rowHeight, count, itemsPerRow);
        var endIndex = Math.Min((endRow * itemsPerRow) + (itemsPerRow - 1), count - 1);

        if (unit == VirtualizationCacheLengthUnit.Item)
        {
            return WithItemCache(startIndex, endIndex, count, length);
        }

        if (unit != VirtualizationCacheLengthUnit.Page)
        {
            return new(startIndex, endIndex);
        }

        var perPage = endIndex - startIndex + 1;
        return new(
            Math.Max(startIndex - ((int)length.CacheBeforeViewport * perPage), 0),
            Math.Min(endIndex + ((int)length.CacheAfterViewport * perPage), count - 1));
    }

    /// <summary>Extends the items of a grouped panel by its cache.</summary>
    /// <param name="range">The visible items.</param>
    /// <param name="offset">The scroll offset inside the group.</param>
    /// <param name="viewport">The visible length of the group.</param>
    /// <param name="extent">The content length of the group.</param>
    /// <param name="grid">The rows of items.</param>
    /// <param name="cache">The extra content to keep around the viewport.</param>
    /// <returns>The first and last item index, inclusive.</returns>
    internal static ItemRange GroupedRange(ItemRange range, double offset, double viewport, double extent, in RowGrid grid, in ViewportCache cache)
    {
        var (rowHeight, itemsPerRow, count) = grid;
        var (length, unit) = cache;
        if (unit == VirtualizationCacheLengthUnit.Item)
        {
            return WithItemCache(range.StartIndex, range.EndIndex, count, length);
        }

        if (unit != VirtualizationCacheLengthUnit.Pixel)
        {
            return range;
        }

        var before = Math.Min(length.CacheBeforeViewport, offset);
        var after = Math.Min(length.CacheAfterViewport, extent - viewport - offset);
        var rowsBefore = (int)(before / rowHeight);
        var rowsAfter = (int)Math.Ceiling((offset + viewport + after) / rowHeight)
            - (int)Math.Ceiling((offset + viewport) / rowHeight);

        return new(
            Math.Max(range.StartIndex - (rowsBefore * itemsPerRow), 0),
            Math.Min(range.EndIndex + (rowsAfter * itemsPerRow), count - 1));
    }

    /// <summary>Extends a range by a number of items on each side.</summary>
    /// <param name="startIndex">The first visible item.</param>
    /// <param name="endIndex">The last visible item.</param>
    /// <param name="count">The number of items.</param>
    /// <param name="cache">The number of items to add on each side.</param>
    /// <returns>The extended range.</returns>
    private static ItemRange WithItemCache(int startIndex, int endIndex, int count, VirtualizationCacheLength cache) =>
        new(
            Math.Max(startIndex - (int)cache.CacheBeforeViewport, 0),
            Math.Min(endIndex + (int)cache.CacheAfterViewport, count - 1));
}
