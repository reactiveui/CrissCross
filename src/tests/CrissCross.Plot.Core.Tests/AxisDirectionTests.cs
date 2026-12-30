// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the direction that the values of the axes run in.</summary>
public sealed class AxisDirectionTests
{
    /// <summary>The left end of the axes.</summary>
    private const int Left = 1;

    /// <summary>The right end of the axes.</summary>
    private const int Right = 2;

    /// <summary>The bottom end of the axes.</summary>
    private const int Bottom = 3;

    /// <summary>The top end of the axes.</summary>
    private const int Top = 4;

    /// <summary>The place of a marker on both axes.</summary>
    private const int Place = 5;

    /// <summary>Verifies each axis is turned the way asked for and the other is left alone.</summary>
    /// <param name="vertical">Whether the vertical axis is turned.</param>
    /// <param name="descending">Whether values run backwards.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task Set_TurnsOnlyTheChosenAxis(bool vertical, bool descending)
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(Left, Right, Bottom, Top);

        AxisDirection.Set(plot.Axes, plot, vertical, descending);

        var across = !vertical && descending ? new CoordinateRange(Right, Left) : new CoordinateRange(Left, Right);
        var up = vertical && descending ? new CoordinateRange(Top, Bottom) : new CoordinateRange(Bottom, Top);
        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(across.Value1, across.Value2, up.Value1, up.Value2));
    }

    /// <summary>Verifies a plot without limits is scaled to its data first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Set_WithoutLimits_ScalesToTheData()
    {
        using var plot = new Plot();
        _ = plot.Add.Marker(Place, Place);

        AxisDirection.Set(plot.Axes, plot, false, true);

        var limits = plot.Axes.GetLimits();
        using (Assert.Multiple())
        {
            await Assert.That(limits.Left).IsGreaterThan(Place);
            await Assert.That(limits.Right).IsLessThan(Place);
        }
    }
}
