// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Tests;

/// <summary>Tests for <see cref="DateOnlyExtensions"/>, and for the members of the engine's types that take a day.</summary>
public sealed class DateOnlyExtensionsTests
{
    /// <summary>The year of the sample dates.</summary>
    private const int Year = 2024;

    /// <summary>The month of the sample dates.</summary>
    private const int Month = 6;

    /// <summary>The hour of the sample time.</summary>
    private const int Hour = 13;

    /// <summary>The minute of the sample time.</summary>
    private const int Minute = 45;

    /// <summary>The width of the sample axis.</summary>
    private const int Width = 400;

    /// <summary>The sample dates.</summary>
    private static readonly DateOnly[] Days = [new(Year, Month, 1), new(Year, Month, 2), new(Year, Month, 3)];

    /// <summary>Checks a date becomes its first moment, or a time of day on it, with no offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToDateTimeOffset_IsTheDateAtATimeWithNoOffset()
    {
        var day = Days[0];
        TimeOnly time = new(Hour, Minute);
        DateTimeOffset midnight = new(Year, Month, 1, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset afternoon = new(Year, Month, 1, Hour, Minute, 0, TimeSpan.Zero);

        await Assert.That(day.ToDateTimeOffset()).IsEqualTo(midnight);
        await Assert.That(day.ToDateTimeOffset(time)).IsEqualTo(afternoon);
    }

    /// <summary>Checks dates go to the engine's dates and come back as days and times of day, from an array and from a sequence.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sequences_Convert()
    {
        var fromArray = Days.ToDateTimeOffsets();
        var fromSequence = Unsized(Days).ToDateTimeOffsets();
        DateTimeOffset[] moments = [Days[0].ToDateTimeOffset(new(Hour, Minute)), Days[1].ToDateTimeOffset()];
        TimeOnly[] times = [new(Hour, Minute), TimeOnly.MinValue];

        await Assert.That(fromArray).IsEquivalentTo(fromSequence);
        await Assert.That(fromArray.ToDateOnlys()).IsEquivalentTo(Days);
        await Assert.That(Unsized(fromArray).ToDateOnlys()).IsEquivalentTo(Days);
        await Assert.That(moments.ToTimeOnlys()).IsEquivalentTo(times);
        await Assert.That(Unsized(moments).ToTimeOnlys()).IsEquivalentTo(times);
    }

    /// <summary>Checks a missing sequence is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingSequences_AreRefused()
    {
        await Assert.That(static () => ((IEnumerable<DateOnly>)null!).ToDateTimeOffsets()).Throws<ArgumentNullException>();
        await Assert.That(static () => ((IEnumerable<DateTimeOffset>)null!).ToDateOnlys()).Throws<ArgumentNullException>();
        await Assert.That(static () => ((IEnumerable<DateTimeOffset>)null!).ToTimeOnlys()).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the date axis and the tick generators take dates, and place them where their first moments are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task AxisAndGenerators_TakeDates()
    {
        var expected = Array.ConvertAll(Days, static day => day.ToDateTime(TimeOnly.MinValue).ToOADate());
        AxisPanels.DateTimeXAxis axis = new();
        DateTimeAutomatic generator = new();
        TickGenerators.Financial.MonthsAndMondays financial = new();

        await Assert.That(axis.ConvertToCoordinateSpace(Days)).IsEquivalentTo(expected);
        await Assert.That(generator.ConvertToCoordinateSpace(Days)).IsEquivalentTo(expected);
        await Assert.That(financial.GetTicks(Days, 0, Days.Length - 1).Count)
            .IsEqualTo(financial.GetTicks(Days.ToDateTimeOffsets(), 0, Days.Length - 1).Count);
    }

    /// <summary>Checks the financial axis, its tick generator and the manual generator are made from dates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FinancialAxisAndManualTicks_AreMadeFromDates()
    {
        var expected = Array.ConvertAll(Days, static day => day.ToDateTime(TimeOnly.MinValue).ToOADate());
        DateTimeManual manual = new(Days[..^1], ["first", "second"]);
        manual.AddMajor(Days[^1], "third");
        manual.AddMinor(Days[^1]);
        using var paint = Paint.NewDisposablePaint();
        LabelStyle style = new();
        manual.Regenerate(new(expected[0], expected[^1]), Edge.Bottom, new(Width), paint, style);

        await Assert.That(new FinancialTickGenerator(Days).Ticks).IsEmpty();
        await Assert.That(static () => new DateTimeManual(Days, ["one label"])).Throws<ArgumentException>();
        await Assert.That(static () => new DateTimeManual((DateOnly[])null!, [])).Throws<ArgumentNullException>();
        await Assert.That(static () => new DateTimeManual(Days, null!)).Throws<ArgumentNullException>();
        await Assert.That(Array.ConvertAll(manual.Ticks, static tick => tick.Position)).IsEquivalentTo([.. expected, expected[^1]]);
        await Assert.That(manual.Ticks[^1].IsMajor).IsFalse();
    }

    /// <summary>Checks a price bar takes a date, and starts at its first moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceBar_TakesADate()
    {
        OHLC bar = new(1, 1, 1, 1, Days[0].ToDateTimeOffset(), TimeSpan.FromDays(1));

        await Assert.That(bar.WithDate(Days[1]).DateTime).IsEqualTo(Days[1].ToDateTimeOffset());
    }

    /// <summary>Makes a sequence that cannot be read by index, so its length is not known up front.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="values">The items.</param>
    /// <returns>The sequence.</returns>
    private static Queue<T> Unsized<T>(IEnumerable<T> values) => new(values);
}
