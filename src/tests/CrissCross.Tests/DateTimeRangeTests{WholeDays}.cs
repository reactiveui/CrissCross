// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <content>The ranges made of whole days, and the days and times of day that a range gives back.</content>
public sealed partial class DateTimeRangeTests
{
    /// <summary>The year of the sample days.</summary>
    private const int DaysYear = 2026;

    /// <summary>The month of the sample days.</summary>
    private const int DaysMonth = 9;

    /// <summary>The first day of the sample range.</summary>
    private const int FirstDay = 6;

    /// <summary>The last day of the sample range.</summary>
    private const int LastDay = 8;

    /// <summary>The hours of the offset of the sample clock.</summary>
    private const int OffsetHours = 10;

    /// <summary>The hour a range that starts during a day starts at.</summary>
    private const int Midday = 12;

    /// <summary>The longest range of days tried.</summary>
    private const int MostDays = 400;

    /// <summary>Verifies that a range of whole days covers from the start of the first day to the last moment of the last.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WholeDays_CoverFromTheFirstMomentToTheLast()
    {
        DateOnly first = new(DaysYear, DaysMonth, FirstDay);
        DateOnly last = new(DaysYear, DaysMonth, LastDay);
        var offset = TimeSpan.FromHours(OffsetHours);

        DateTimeRange plain = new(first, last);
        DateTimeRange offsetRange = new(first, last, offset);

        await Assert.That(plain.Start).IsEqualTo(new DateTimeOffset(first.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero));
        await Assert.That(plain.End).IsEqualTo(new DateTimeOffset(last.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero));
        await Assert.That(plain.IsEndInclusive).IsTrue();
        await Assert.That(plain.IsValid).IsTrue();
        await Assert.That(offsetRange.Start!.Value.Offset).IsEqualTo(offset);
        await Assert.That(offsetRange.StartDate).IsEqualTo(first);
        await Assert.That(offsetRange.EndDate).IsEqualTo(last);
    }

    /// <summary>Verifies that a range gives back its days and times of day by its clock time, and none when it has no ends.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DaysAndTimesOfDay_AreReadFromTheClockTime()
    {
        DateOnly first = new(DaysYear, DaysMonth, FirstDay);
        DateTimeRange whole = new(first, first);
        DateTimeRange open = new(null, null);

        await Assert.That(whole.StartDate).IsEqualTo(first);
        await Assert.That(whole.EndDate).IsEqualTo(first);
        await Assert.That(whole.StartTime).IsEqualTo(TimeOnly.MinValue);
        await Assert.That(whole.EndTime).IsEqualTo(TimeOnly.MaxValue);
        await Assert.That(open.StartDate).IsNull();
        await Assert.That(open.EndDate).IsNull();
        await Assert.That(open.StartTime).IsNull();
        await Assert.That(open.EndTime).IsNull();
    }

    /// <summary>Verifies that a day is inside a range when its first moment is, and that no day is inside a range that is not valid.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Contains_TakesADayByItsFirstMoment()
    {
        DateOnly first = new(DaysYear, DaysMonth, FirstDay);
        DateOnly last = new(DaysYear, DaysMonth, LastDay);
        DateTimeRange whole = new(first, last);
        DateTimeRange fromMidday = new(new DateTimeOffset(first.ToDateTime(new(Midday, 0)), TimeSpan.Zero), whole.End);
        DateTimeRange reversed = new(last, first);

        await Assert.That(whole.Contains(first)).IsTrue();
        await Assert.That(whole.Contains(last)).IsTrue();
        await Assert.That(whole.Contains(first.AddDays(-1))).IsFalse();
        await Assert.That(whole.Contains(last.AddDays(1))).IsFalse();
        await Assert.That(fromMidday.Contains(first)).IsFalse();
        await Assert.That(fromMidday.Contains(first.AddDays(1))).IsTrue();
        await Assert.That(reversed.Contains(first)).IsFalse();
    }

    /// <summary>Verifies that a preset counts from a day as it does from the first moment of that day.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PresetRange_CountsFromADay()
    {
        DateOnly day = new(DaysYear, DaysMonth, FirstDay);
        var moment = new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);

        var fromDay = DateTimeRangePresetDefinition.Today.CreateRange(day);
        var fromMoment = DateTimeRangePresetDefinition.Today.CreateRange(moment);

        await Assert.That(fromDay.Start).IsEqualTo(fromMoment.Start);
        await Assert.That(fromDay.End).IsEqualTo(fromMoment.End);
        await Assert.That(fromDay.Contains(day)).IsTrue();
    }

    /// <summary>Verifies that every day of a range of whole days is inside it, and the days on either side are not.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WholeDays_ContainExactlyTheirDays()
    {
        var first = new DateOnly(DaysYear, 1, 1).DayNumber;
        var inputs = Gen.Select(Gen.Int[first, first + MostDays], Gen.Int[0, MostDays], static (start, length) => new DaySpan(start, length));

        var checkedInputs = PropertyCheck.Holds(inputs, static span =>
        {
            var start = DateOnly.FromDayNumber(span.Start);
            var end = start.AddDays(span.Length);
            DateTimeRange range = new(start, end);
            return range.Contains(start) && range.Contains(end) && !range.Contains(start.AddDays(-1)) && !range.Contains(end.AddDays(1));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>A run of days.</summary>
    /// <param name="Start">The day number of the first day.</param>
    /// <param name="Length">The number of days after the first.</param>
    private readonly record struct DaySpan(int Start, int Length);
}
