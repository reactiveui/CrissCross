// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Tests;
using CsCheck;
using DraggableRows = CrissCross.Plot.MultiplotLayouts.DraggableRows;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="DraggableRows"/>.</summary>
public sealed partial class DraggableRowsPropertyTests
{
    /// <summary>The smallest side of a figure.</summary>
    private const int MinimumSide = 50;

    /// <summary>The largest position of a figure on its canvas.</summary>
    private const int MaximumOffset = 200;

    /// <summary>The largest side of a figure.</summary>
    private const int MaximumSide = 1_000;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Makes figures, some of which do not start at the corner of their canvas.</summary>
    private static readonly Gen<PixelRect> _figures =
        from left in Gen.Int[0, MaximumOffset]
        from top in Gen.Int[0, MaximumOffset]
        from width in Gen.Int[MinimumSide, MaximumSide]
        from height in Gen.Int[MinimumSide, MaximumSide]
        select new PixelRect(left, left + width, top + height, top);

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new DraggableRows(),
                SettingCheck.Of<DraggableRows, float>(
                    nameof(DraggableRows.SnapDistance),
                    ValidValues.Number.Select(static value => (float)value),
                    static (owner, value) => owner.SnapDistance = value,
                    static owner => owner.SnapDistance)) > 0).IsTrue();

    /// <summary>Checks rows still fit after the figure changes size or loses the plot that takes the spare space.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DraggableRows_FitAChangedFigure()
    {
        const int Last = 3;
        var checks = PropertyCheck.Holds(Gen.Select(_figures, _figures, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var plots = CreatePlots(Last + 1);
            var layout = new DraggableRows { ExpandingPlotIndex = Last };
            _ = layout.GetSubplotRectangles(plots, first);
            var resized = layout.GetSubplotRectangles(plots, second);
            plots.RemoveAt(Last);
            var fewer = layout.GetSubplotRectangles(plots, second);
            return IsStacked(resized, second) && IsStacked(fewer, second);
        });
        var rows = new DraggableRows();

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(rows.GetSubplotRectangles(new(), new(0, 1, 1, 0))).IsEmpty();
        await Assert.That(rows.GetDivider(0)).IsNull();
        rows.SetHeights([MinimumSide, MinimumSide]);
        await Assert.That(rows.GetDivider(0)).IsNull();
        await Assert.That(rows.GetDivider(MinimumSide)).IsEqualTo(0);
        await Assert.That(() => rows.SetDivider(1, 0)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Creates plots.</summary>
    /// <param name="count">The number of plots.</param>
    /// <returns>The plots.</returns>
    private static SubplotCollection CreatePlots(int count)
    {
        var plots = new SubplotCollection();
        for (var i = 0; i < count; i++)
        {
            plots.Add(new());
        }

        return plots;
    }

    /// <summary>Checks rows fill a figure from top to bottom.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="figure">The figure.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsStacked(PixelRect[] rows, PixelRect figure)
    {
        var next = figure.Top;
        var isStacked = true;
        foreach (var row in rows)
        {
            isStacked &= IsClose(row, new(figure.Left, figure.Right, row.Bottom, next)) && row.Bottom >= row.Top;
            next = row.Bottom;
        }

        return isStacked && Math.Abs(next - figure.Bottom) < Tolerance;
    }

    /// <summary>Compares two rectangles, allowing for rounding.</summary>
    /// <param name="actual">The rectangle found.</param>
    /// <param name="expected">The rectangle wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsClose(PixelRect actual, PixelRect expected) =>
        Math.Abs(actual.Left - expected.Left) < Tolerance
        && Math.Abs(actual.Right - expected.Right) < Tolerance
        && Math.Abs(actual.Bottom - expected.Bottom) < Tolerance
        && Math.Abs(actual.Top - expected.Top) < Tolerance;
}
