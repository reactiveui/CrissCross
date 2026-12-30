// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of the series that <see cref="PlotSeriesData"/> makes from days and from times of day.</summary>
public sealed class PlotSeriesDataTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "series";

    /// <summary>The year of the sample days.</summary>
    private const int Year = 2024;

    /// <summary>The month of the sample days.</summary>
    private const int Month = 6;

    /// <summary>The hour of the sample time of day.</summary>
    private const int SixInTheMorning = 6;

    /// <summary>The hour of the later sample time of day.</summary>
    private const int SixInTheEvening = 18;

    /// <summary>The part of a day that has passed at six in the morning.</summary>
    private const double Quarter = 0.25;

    /// <summary>The part of a day that has passed at six in the evening.</summary>
    private const double ThreeQuarters = 0.75;

    /// <summary>Verifies that a series made from days is drawn at the start of each day, on a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTime_WithDays_DrawsAtTheStartOfEachDay()
    {
        DateOnly first = new(Year, Month, 1);
        DateOnly[] days = [first, first.AddDays(1)];
        double[] values = [0, 1];

        var series = PlotSeriesData.DateTime(SeriesName, 1, days, values);

        await Assert.That(series.Key).IsEqualTo(new(SeriesName, 1));
        await Assert.That(series.XAxisKind).IsEqualTo(PlotXAxisKind.OADate);
        await Assert.That(series.X.Count).IsEqualTo(days.Length);
        await Assert.That(BitConverter.DoubleToInt64Bits(series.X[0])).IsEqualTo(BitConverter.DoubleToInt64Bits(days[0].ToDateTime(TimeOnly.MinValue).ToOADate()));
        await Assert.That(BitConverter.DoubleToInt64Bits(series.X[1])).IsEqualTo(BitConverter.DoubleToInt64Bits(days[1].ToDateTime(TimeOnly.MinValue).ToOADate()));
    }

    /// <summary>Verifies that a series made from times of day is drawn at the part of one day that has passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TimeOfDay_DrawsAtThePartOfTheDayThatHasPassed()
    {
        TimeOnly[] times = [new(SixInTheMorning, 0), new(SixInTheEvening, 0)];
        double[] values = [0, 1];

        var series = PlotSeriesData.TimeOfDay(SeriesName, 0, times, values);

        await Assert.That(series.XAxisKind).IsEqualTo(PlotXAxisKind.OADate);
        await Assert.That(series.X.Count).IsEqualTo(times.Length);
        await Assert.That(BitConverter.DoubleToInt64Bits(series.X[0])).IsEqualTo(BitConverter.DoubleToInt64Bits(Quarter));
        await Assert.That(BitConverter.DoubleToInt64Bits(series.X[1])).IsEqualTo(BitConverter.DoubleToInt64Bits(ThreeQuarters));
        await Assert.That(ReferenceEquals(series.Y, values)).IsTrue();
    }

    /// <summary>Verifies that a series cannot be made without its days or its times of day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingDaysAndTimes_AreRefused()
    {
        double[] values = [];

        await Assert.That(() => PlotSeriesData.DateTime(SeriesName, 0, (DateOnly[])null!, values)).Throws<ArgumentNullException>();
        await Assert.That(() => PlotSeriesData.TimeOfDay(SeriesName, 0, null!, values)).Throws<ArgumentNullException>();
    }
}
