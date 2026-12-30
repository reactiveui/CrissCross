// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Tests;

/// <summary>Checks code written against clock times still works against the engine's dates.</summary>
public sealed class DateInteropExtensionsTests
{
    /// <summary>The year of the sample dates.</summary>
    private const int Year = 2024;

    /// <summary>The month of the sample dates.</summary>
    private const int Month = 6;

    /// <summary>The hour of the sample dates.</summary>
    private const int Hour = 13;

    /// <summary>The width of the sample axis.</summary>
    private const int Width = 400;

    /// <summary>The first sample day.</summary>
    private const int First = 1;

    /// <summary>The second sample day.</summary>
    private const int Second = 2;

    /// <summary>The third sample day.</summary>
    private const int Third = 3;

    /// <summary>Checks a single value of each kind converts on its own and keeps its clock time.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(DateTimeKind.Utc)]
    [Arguments(DateTimeKind.Local)]
    [Arguments(DateTimeKind.Unspecified)]
    public async Task SingleValue_ConvertsWithoutAHelper(DateTimeKind kind)
    {
        DateTime value = new(Year, Month, 1, Hour, 0, 0, kind);
        var offset = kind == DateTimeKind.Utc ? TimeSpan.Zero : TimeZoneInfo.Local.GetUtcOffset(value);

        OHLC ohlc = new(1, 1, 1, 1, value, TimeSpan.FromDays(1));
        var helped = new[] { value }.ToDateTimeOffsets();

        await Assert.That(ohlc.DateTime.DateTime).IsEqualTo(value);
        await Assert.That(ohlc.DateTime.Offset).IsEqualTo(offset);
        await Assert.That(helped[0].EqualsExact(ohlc.DateTime)).IsTrue();
        await Assert.That(helped.ToDateTimes()[0].Kind).IsEqualTo(DateTimeKind.Unspecified);
    }

    /// <summary>Checks the ends of the calendar convert through the helper in any time zone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Extremes_Convert()
    {
        DateTime[] values = [DateTime.MinValue, DateTime.MaxValue];

        await Assert.That(values.ToDateTimeOffsets().ToDateTimes()).IsEquivalentTo(values);
    }

    /// <summary>Checks a sequence of unknown length converts like an array.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sequences_Convert()
    {
        DateTime[] values = [Day(First), Day(Second)];

        var converted = Unsized(values).ToDateTimeOffsets();

        await Assert.That(Unsized(converted).ToDateTimes()).IsEquivalentTo(values);
        await Assert.That(static () => ((DateTime[])null!).ToDateTimeOffsets()).Throws<ArgumentNullException>();
        await Assert.That(static () => ((DateTimeOffset[])null!).ToDateTimes()).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the tick generators take clock times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Generators_TakeClockTimes()
    {
        DateTime[] values = [Day(First), Day(Second), Day(Third)];
        DateTimeAutomatic dates = new();
        TickGenerators.Financial.MonthsAndMondays financial = new();

        await Assert.That(dates.ConvertToCoordinateSpace(values)).IsEquivalentTo(Array.ConvertAll(values, static value => value.ToOADate()));
        await Assert.That(financial.GetTicks(values, 0, values.Length - 1).Count)
            .IsEqualTo(financial.GetTicks(values.ToDateTimeOffsets(), 0, values.Length - 1).Count);
        await Assert.That(new Plottables.FinancialTimeAxis(values).DateTimes.ToDateTimes()).IsEquivalentTo(values);
        await Assert.That(new FinancialTickGenerator(values).Ticks).IsEmpty();
    }

    /// <summary>Checks the date axis and the manual generator take clock times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisAndManualTicks_TakeClockTimes()
    {
        DateTime[] values = [Day(First), Day(Second)];
        AxisPanels.DateTimeXAxis axis = new();
        DateTimeManual manual = new(values, ["first", "second"]);
        using var paint = Paint.NewDisposablePaint();
        LabelStyle style = new();
        manual.Regenerate(new(values[0].ToOADate(), values[1].ToOADate()), Edge.Bottom, new(Width), paint, style);

        await Assert.That(axis.ConvertToCoordinateSpace(values)).IsEquivalentTo(Array.ConvertAll(values, static value => value.ToOADate()));
        await Assert.That(Array.ConvertAll(manual.Ticks, static tick => tick.Position))
            .IsEquivalentTo(Array.ConvertAll(values, static value => value.ToOADate()));
    }

    /// <summary>Checks an empty array, a null and dates written without a type still compile.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UntypedArguments_StillCompile()
    {
        await Assert.That(new FinancialTickGenerator([]).Ticks).IsEmpty();
        await Assert.That(new Plottables.FinancialTimeAxis([]).DateTimes).IsEmpty();
        await Assert.That(new DateTimeManual([], []).Ticks).IsEmpty();
        Plottables.FinancialTimeAxis untyped = new(
            [new(Year, Month, First, 0, 0, 0, DateTimeKind.Unspecified), new(Year, Month, Second, 0, 0, 0, DateTimeKind.Unspecified)]);
        await Assert.That(untyped.DateTimes.ToDateTimes()).IsEquivalentTo([Day(First), Day(Second)]);
        await Assert.That(static () => new FinancialTickGenerator(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Plottables.FinancialTimeAxis(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new DateTimeManual(null!, [])).Throws<ArgumentNullException>();
        await Assert.That(static () => new DateTimeManual((DateTimeOffset[])[], null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new DateTimeManual((DateTimeOffset[])null!, [])).Throws<ArgumentNullException>();
    }

    /// <summary>Gets a day of the sample month.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The clock time.</returns>
    private static DateTime Day(int day) => new(Year, Month, day, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Gets values as a sequence that cannot be indexed.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="values">The values.</param>
    /// <returns>The sequence.</returns>
    private static Queue<T> Unsized<T>(IEnumerable<T> values) => new(values);
}
