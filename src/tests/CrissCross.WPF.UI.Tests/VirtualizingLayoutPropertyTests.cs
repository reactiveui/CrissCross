// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the panel layout arithmetic against a model that looks at each row in turn.</summary>
public sealed class VirtualizingLayoutPropertyTests
{
    /// <summary>The most items generated.</summary>
    private const int MostItems = 200;

    /// <summary>The longest generated length.</summary>
    private const int Longest = 500;

    /// <summary>The shortest generated item.</summary>
    private const int ShortestItem = 5;

    /// <summary>The longest generated item.</summary>
    private const int LongestItem = 60;

    /// <summary>The largest generated cache.</summary>
    private const int LargestCache = 4;

    /// <summary>The number of ends of a row.</summary>
    private const int Ends = 2;

    /// <summary>The largest difference between lengths that are equal.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Verifies an offset stays between the start and the last full viewport.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClampOffset_StaysInsideTheContent()
    {
        Gen.Select(Gen.Int[-Longest, Longest], Gen.Int[0, Longest], Gen.Int[0, Longest], Drawn.Of).Sample(static (offset, viewport, extent) =>
        {
            var expected = Math.Max(0, Math.Min(offset, extent - viewport));
            return DoubleComparison.AreClose(VirtualizingLayout.ClampOffset(offset, viewport, extent), expected);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the row length in items is the most that fit, and at least one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemsPerRow_IsTheMostThatFit()
    {
        Gen.Select(Gen.Int[0, Longest], Gen.Int[0, LongestItem], Gen.Int[0, MostItems], Drawn.Of).Sample(static (width, item, count) =>
        {
            var fit = 0;
            while (item > 0 && (fit + 1) * item <= width)
            {
                fit++;
            }

            var expected = item > 0 ? Math.Max(1, fit) : Math.Max(1, count);
            return VirtualizingLayout.ItemsPerRow(width, item, count) == expected
                && VirtualizingLayout.ItemsPerRow(double.PositiveInfinity, item, count) == count;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the spacing shares all the unused space in the way the mode says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Spacing_SharesTheUnusedSpace()
    {
        Gen.Select(Gen.Enum<SpacingMode>(), Gen.Int[0, Longest], Gen.Int[1, LongestItem], Gen.Int[1, MostItems], Drawn.Of).Sample(
            static (mode, width, item, perRow) =>
            {
                var (inner, outer) = VirtualizingLayout.Spacing(mode, width, item, perRow);
                var used = Math.Min(item * perRow, width);
                var total = (outer * Ends) + (inner * (perRow - 1)) + used;
                var fills = Math.Abs(total - width) < Tolerance;
                return mode switch
                {
                    SpacingMode.None => DoubleComparison.AreClose(inner, 0) && DoubleComparison.AreClose(outer, 0),
                    SpacingMode.Uniform => DoubleComparison.AreClose(inner, outer) && fills,
                    SpacingMode.BetweenItemsOnly => DoubleComparison.AreClose(outer, 0) && (perRow == 1 || fills),
                    _ => DoubleComparison.AreClose(inner, 0) && fills,
                };
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the realized items are the rows the viewport touches, extended by the cache.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlatRange_CoversTheTouchedRowsAndTheCache()
    {
        Gen.Select(
            Gen.Select(Gen.Int[1, MostItems], Gen.Int[1, ShortestItem], Gen.Int[ShortestItem, LongestItem], Drawn.Of),
            Gen.Select(Gen.Int[0, Longest], Gen.Int[0, Longest], Drawn.Of),
            Gen.Int[0, LargestCache],
            Gen.Int[0, LargestCache],
            Gen.Enum<VirtualizationCacheLengthUnit>(),
            Drawn.Of).Sample(static (grid, view, before, after, unit) =>
            {
                var (count, perRow, rowHeight) = grid;
                var (offset, viewport) = view;
                var rows = (count + perRow - 1) / perRow;
                var extent = rows * rowHeight;
                var cache = new VirtualizationCacheLength(before, after);

                double start = offset;
                double end = offset + viewport;
                if (unit == VirtualizationCacheLengthUnit.Pixel)
                {
                    start = Math.Max(start - before, 0);
                    end = Math.Min(end + after, extent);
                }

                var startIndex = RowOf(start, rowHeight, rows) * perRow;
                var endIndex = Math.Min((RowOf(end, rowHeight, rows) * perRow) + perRow - 1, count - 1);
                var page = endIndex - startIndex + 1;
                var (addBefore, addAfter) = unit switch
                {
                    VirtualizationCacheLengthUnit.Item => Drawn.Of(before, after),
                    VirtualizationCacheLengthUnit.Page => Drawn.Of(before * page, after * page),
                    _ => Drawn.Of(0, 0),
                };
                var expected = new ItemRange(Math.Max(startIndex - addBefore, 0), Math.Min(endIndex + addAfter, count - 1));
                return VirtualizingLayout.FlatRange(offset, viewport, extent, new(rowHeight, perRow, count), new(cache, unit)) == expected;
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the cache of a grouped panel only ever widens the visible range inside the items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GroupedRange_WidensTheVisibleRange()
    {
        Gen.Select(
            Gen.Select(Gen.Int[1, MostItems], Gen.Int[1, ShortestItem], Gen.Int[ShortestItem, LongestItem], Drawn.Of),
            Gen.Int[0, Longest],
            Gen.Int[0, Longest],
            Gen.Int[0, LargestCache],
            Gen.Enum<VirtualizationCacheLengthUnit>(),
            Drawn.Of).Sample(static (grid, offset, viewport, cached, unit) =>
            {
                var (count, perRow, rowHeight) = grid;
                var rows = (count + perRow - 1) / perRow;
                var visible = new ItemRange(0, Math.Min(perRow, count) - 1);
                var cache = new VirtualizationCacheLength(cached);
                var range = VirtualizingLayout.GroupedRange(visible, offset, viewport, rows * rowHeight, new(rowHeight, perRow, count), new(cache, unit));
                var widened = range.StartIndex >= 0 && range.StartIndex <= visible.StartIndex
                    && (unit == VirtualizationCacheLengthUnit.Pixel || range.EndIndex >= visible.EndIndex)
                    && range.EndIndex < count;
                return unit switch
                {
                    VirtualizationCacheLengthUnit.Page => range == visible,
                    VirtualizationCacheLengthUnit.Item => widened && range.EndIndex == Math.Min(visible.EndIndex + cached, count - 1),
                    _ => range.StartIndex >= 0 && range.EndIndex < count,
                };
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a group's rows are split with none lost, the view starting after the whole rows passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VisibleRows_AddUpToAllTheRows()
    {
        Gen.Select(Gen.Int[-5, 60], Gen.Int[0, 40], Gen.Int[0, 50], Drawn.Of).Sample(static (offset, view, total) =>
        {
            var rows = VirtualizingLayout.VisibleRows(offset, view, total);
            return rows.Before + rows.InView + rows.After == total
                && rows.Before == Math.Clamp(offset, 0, total)
                && rows.InView == Math.Min(view, total - rows.Before);
        });
        await Task.CompletedTask;
    }

    /// <summary>Finds the row of a location by counting whole rows.</summary>
    /// <param name="location">The location.</param>
    /// <param name="rowHeight">The row length.</param>
    /// <param name="rows">The number of rows.</param>
    /// <returns>The row, at most the number of rows.</returns>
    private static int RowOf(double location, int rowHeight, int rows)
    {
        var row = 0;
        while (row < rows && (row + 1) * rowHeight <= location)
        {
            row++;
        }

        return row;
    }
}
