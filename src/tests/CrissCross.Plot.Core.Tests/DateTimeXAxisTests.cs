// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="DateTimeXAxis"/>.</summary>
public sealed class DateTimeXAxisTests
{
    /// <summary>The year of the sample days.</summary>
    private const int Year = 2020;

    /// <summary>The month of the second sample day.</summary>
    private const int LaterMonth = 7;

    /// <summary>Checks each day is placed where the date at its start is placed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Days_ArePlacedAtTheirStart()
    {
        DateOnly[] days = [new(Year, 1, 1), new(Year, LaterMonth, 1)];
        DateTimeOffset[] starts = [new(Year, 1, 1, 0, 0, 0, TimeSpan.Zero), new(Year, LaterMonth, 1, 0, 0, 0, TimeSpan.Zero)];
        DateTimeXAxis axis = new();

        double[] ofDays = [.. axis.ConvertToCoordinateSpace(days)];
        double[] ofStarts = [.. axis.ConvertToCoordinateSpace(starts)];

        await Assert.That(ofDays).IsEquivalentTo(ofStarts);
    }

    /// <summary>Checks an axis whose tick generator knows nothing of dates refuses days.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DaysOnAnAxisWithoutADateGenerator_AreRefused()
    {
        DateOnly[] days = [new(Year, 1, 1)];
        SharedTailContractCases.NumericDateAxis axis = new();

        await Assert.That(() => { _ = axis.ConvertToCoordinateSpace(days); }).Throws<InvalidOperationException>();
    }
}
