// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelColumn</c>.</summary>
public sealed class PixelColumnPropertyTests
{
    /// <summary>Checks a column keeps its edges and compares by every one of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Edges_AreKeptAndCompared()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (enter, exit, bottom, top) = input;
            PixelColumn column = new(1, enter, exit, bottom, top);
            PixelColumn same = new(1, enter, exit, bottom, top);
            var empty = PixelColumn.WithoutData(1);
            return column.X.CompareTo(1) == 0 && column.Enter.CompareTo(enter) == 0 && column.Exit.CompareTo(exit) == 0
                && column.Bottom.CompareTo(bottom) == 0 && column.Top.CompareTo(top) == 0
                && column == same && (column != same).Equals(false) && column.Equals((object)same) && column.GetHashCode() == same.GetHashCode()
                && column != new PixelColumn(column.X + 1, enter, exit, bottom, top) && !column.Equals((object)enter)
                && column.HasData == !float.IsNaN(enter) && !empty.HasData;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks columns, lengths, data points and handles describe themselves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SmallRecords_DescribeThemselves()
    {
        var checks = PropertyCheck.Holds(CatalogueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            PixelColumn column = new(a, b, c, d, a);
            var empty = PixelColumn.WithoutData(a);
            PixelLength length = a;
            DataPoint point = new(a, b, c);
            DataPoint same = new(new(a, b), c);
            using var plot = new Plot();
            var owner = plot.Add.InteractiveMarker(new(a, b));
            InteractiveHandle handle = new(owner, Cursor.Hand, d);
            return column.HasData && !empty.HasData && CatalogueCases.Near(empty.X, a) && column.ToString().Contains($"x={column.X}")
                && CatalogueCases.Near(length.Length, a) && length.ToString() == $"{length.Length} pixels" && length.ToPixelLength() == length
                && point == same && CatalogueCases.Near(point.X, a) && CatalogueCases.Near(point.Y, b) && point.Index == c
                && ReferenceEquals(handle.Parent, owner) && handle.Index == d && handle.Cursor == Cursor.Hand && handle.ToString().EndsWith($"handle {d}", StringComparison.Ordinal);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
