// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <content>The financial time axis that is made from days.</content>
public sealed partial class FinancialTimeAxisPropertyTests
{
    /// <summary>The most days given to one axis.</summary>
    private const int MostDays = 20;

    /// <summary>The first year that an axis shows as a date.</summary>
    private const int FirstShownYearOfDays = 100;

    /// <summary>Makes days that an axis can show.</summary>
    private static readonly Gen<DateOnly> ShownDays =
        Gen.Int[new DateOnly(FirstShownYearOfDays, 1, 1).DayNumber, DateOnly.MaxValue.DayNumber].Select(DateOnly.FromDayNumber);

    /// <summary>Checks an axis made from days holds the start of each day, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_AnyDays_HoldsTheStartOfEachDay()
    {
        var checks = PropertyCheck.Holds(ShownDays.Array[0, MostDays], static days =>
        {
            FinancialTimeAxis axis = new(days);
            return axis.DateTimes.ToDateOnlys().AsSpan().SequenceEqual(days)
                && axis.DateTimes.ToTimeOnlys().AsSpan().SequenceEqual(new TimeOnly[days.Length]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
