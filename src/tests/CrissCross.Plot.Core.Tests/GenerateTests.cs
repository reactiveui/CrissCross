// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the defaults the short forms of <see cref="Generate"/> fill in.</summary>
public sealed partial class GenerateTests
{
    /// <summary>The default number of samples of a line or wave.</summary>
    private const int Count = 51;

    /// <summary>The default first year of consecutive dates.</summary>
    private const int Year = 2023;

    /// <summary>A year that is not the default.</summary>
    private const int OtherYear = 2001;

    /// <summary>A month that is not the first.</summary>
    private const int Month = 5;

    /// <summary>A number of samples that is not the default.</summary>
    private const int Few = 7;

    /// <summary>A multiplier that is not the default.</summary>
    private const double Multiple = 3;

    /// <summary>An offset that is not the default.</summary>
    private const double Offset = 2;

    /// <summary>A number of oscillations that is not the default.</summary>
    private const double Oscillations = 4;

    /// <summary>The default multiplier of a decaying curve.</summary>
    private const double DecayMultiple = 1000;

    /// <summary>The default time constant of a decaying curve.</summary>
    private const double Tau = 5;

    /// <summary>The default number of cycles of a square wave.</summary>
    private const uint Cycles = 20;

    /// <summary>The default number of points in a cycle.</summary>
    private const uint PointsPerCycle = 1000;

    /// <summary>A number of cycles that is not the default.</summary>
    private const uint FewCycles = 2;

    /// <summary>A number of points in a cycle that is not the default.</summary>
    private const uint FewPoints = 10;

    /// <summary>The default share of a cycle a square wave is high.</summary>
    private const double Duty = 0.5;

    /// <summary>The default number of points of a wave summed from sines.</summary>
    private const int WavePoints = 1000;

    /// <summary>The default number of oscillations of a wave summed from sines.</summary>
    private const double WaveOscillations = 2;

    /// <summary>The default number of sines summed.</summary>
    private const int Sines = 5;

    /// <summary>The default period of a surface.</summary>
    private const double Period = 0.2;

    /// <summary>A period that is not the default.</summary>
    private const double OtherPeriod = 0.7;

    /// <summary>The default height of a surface.</summary>
    private const double SurfaceHeight = 100;

    /// <summary>The default side of a field of vectors.</summary>
    private const int Side = 10;

    /// <summary>The width of a grid.</summary>
    private const int Width = 4;

    /// <summary>The height of a grid.</summary>
    private const int Height = 3;

    /// <summary>Checks lines start at zero and step by one unless asked otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Consecutive_ShortFormsStepByOneFromZero()
    {
        await AssertSame(Generate.Consecutive(), Generate.Consecutive(Count, 1, 0));
        await AssertSame(Generate.Consecutive(Few), Generate.Consecutive(Few, 1, 0));
        await AssertSame(Generate.Consecutive(Few, Multiple), Generate.Consecutive(Few, Multiple, 0));
        await Assert.That(Generate.Consecutive(Few, Multiple)[Few - 1]).IsEqualTo(Multiple * (Few - 1));
    }

    /// <summary>Checks dates start on the first day of what is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dates_ShortFormsStartOnTheFirstDay()
    {
        await Assert.That(Generate.ConsecutiveDays(Few)[0].DateTime).IsEqualTo(Day(Year, 1));
        await Assert.That(Generate.ConsecutiveDays(Few, OtherYear)[0].DateTime).IsEqualTo(Day(OtherYear, 1));
        await Assert.That(Generate.ConsecutiveDays(Few, OtherYear, Month)[0].DateTime).IsEqualTo(Day(OtherYear, Month));
        await Assert.That(Generate.ConsecutiveWeekdays(Few).AsSpan().SequenceEqual(Generate.ConsecutiveWeekdays(Few, Year, 1, 1))).IsTrue();
        await Assert.That(Generate.ConsecutiveWeekdays(Few, OtherYear).AsSpan().SequenceEqual(Generate.ConsecutiveWeekdays(Few, OtherYear, 1, 1))).IsTrue();
        await Assert.That(Generate.ConsecutiveWeekdays(Few, OtherYear, Month).AsSpan().SequenceEqual(Generate.ConsecutiveWeekdays(Few, OtherYear, Month, 1))).IsTrue();
    }

    /// <summary>Checks sine and cosine waves are one oscillation of height one, unless asked otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Waves_ShortFormsFillInOneOscillation()
    {
        await AssertSame(Generate.Sin(), Generate.Sin(Count, 1, 0, 1, 0));
        await AssertSame(Generate.Sin(Few, Multiple), Generate.Sin(Few, Multiple, 0, 1, 0));
        await AssertSame(Generate.Sin(Few, Multiple, Offset), Generate.Sin(Few, Multiple, Offset, 1, 0));
        await AssertSame(Generate.Sin(Few, Multiple, Offset, Oscillations), Generate.Sin(Few, Multiple, Offset, Oscillations, 0));
        await AssertSame(Generate.Cos(), Generate.Cos(Count, 1, 0, 1, 0));
        await AssertSame(Generate.Cos(Few), Generate.Cos(Few, 1, 0, 1, 0));
        await AssertSame(Generate.Cos(Few, Multiple), Generate.Cos(Few, Multiple, 0, 1, 0));
        await AssertSame(Generate.Cos(Few, Multiple, Offset, Oscillations), Generate.Cos(Few, Multiple, Offset, Oscillations, 0));
        await AssertSame(Generate.Sigmoidal(Few), Generate.Sigmoidal(Few, 1, 1));
    }

    /// <summary>Checks a decaying curve keeps its default size and time constant; its noise is random.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoisyExponential_ShortFormsStayWithinTheirNoise()
    {
        await AssertAbove(Generate.NoisyExponential(Few), Generate.NoisyExponential(Few, DecayMultiple, 0, Tau));
        await AssertAbove(Generate.NoisyExponential(Few, Multiple), Generate.NoisyExponential(Few, Multiple, 0, Tau));
        await AssertAbove(Generate.NoisyExponential(Few, Multiple, 0), Generate.NoisyExponential(Few, Multiple, 0, Tau));
    }

    /// <summary>Checks square waves fill in their cycles, length, duty and levels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareWaves_ShortFormsFillInTheirShape()
    {
        await AssertSame(Generate.SquareWave(), Generate.SquareWave(Cycles, PointsPerCycle, Duty, 0, 1));
        await AssertSame(Generate.SquareWave(FewCycles), Generate.SquareWave(FewCycles, PointsPerCycle, Duty, 0, 1));
        await AssertSame(Generate.SquareWave(FewCycles, FewPoints), Generate.SquareWave(FewCycles, FewPoints, Duty, 0, 1));
        await AssertSame(Generate.SquareWave(FewCycles, FewPoints, Duty, -Offset), Generate.SquareWave(FewCycles, FewPoints, Duty, -Offset, 1));
        await AssertSame(Generate.SquareWaveFromSines(), Generate.SquareWaveFromSines(WavePoints, WaveOscillations, Sines));
        await AssertSame(Generate.SquareWaveFromSines(Few), Generate.SquareWaveFromSines(Few, WaveOscillations, Sines));
    }

    /// <summary>Checks grids fill in their spacing, periods and limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grids_ShortFormsFillInTheirShape()
    {
        await AssertSame(Generate.Consecutive2D(Height, Width), Generate.Consecutive2D(Height, Width, 1, 0));
        await AssertSame(Generate.Consecutive2D(Height, Width, Multiple), Generate.Consecutive2D(Height, Width, Multiple, 0));
        await AssertSame(Generate.Sin2D(Width, Height), Generate.Sin2D(Width, Height, Period, Period, SurfaceHeight));
        await AssertSame(Generate.Sin2D(Width, Height, OtherPeriod), Generate.Sin2D(Width, Height, OtherPeriod, Period, SurfaceHeight));
        await AssertSame(Generate.Sin2D(Width, Height, Period, OtherPeriod), Generate.Sin2D(Width, Height, Period, OtherPeriod, SurfaceHeight));
        await AssertSame(Generate.Ramp2D(Width, Height), Generate.Ramp2D(Width, Height, 0, 1));
    }

    /// <summary>Checks a field of vectors is ten by ten with one oscillation, unless asked otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleVectors_ShortFormsFillInTheirSize()
    {
        await Assert.That(Generate.SampleVectors().AsSpan().SequenceEqual(Generate.SampleVectors(Side, Side, 1))).IsTrue();
        await Assert.That(Generate.SampleVectors(Width).AsSpan().SequenceEqual(Generate.SampleVectors(Width, Side, 1))).IsTrue();
        await Assert.That(Generate.SampleVectors(Width, Height).AsSpan().SequenceEqual(Generate.SampleVectors(Width, Height, 1))).IsTrue();
    }

    /// <summary>Checks noise and waves added to values keep within their default size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Added_ShortFormsFillInTheirSize()
    {
        var flat = Generate.Zeros(Few);
        var noisy = Generate.Zeros(Few);
        Generate.AddNoiseInPlace(noisy);
        var waved = Generate.Zeros(Few);
        _ = Generate.AddSinInPlace(waved);

        await AssertWithin(Generate.AddNoise(flat), flat, 1);
        await AssertWithin(noisy, flat, 1);
        await AssertSame(waved, Generate.AddSin(flat, 1, 0, 1, 0));
        await AssertSame(Generate.AddSin(flat), Generate.AddSin(flat, 1, 0, 1, 0));
        await AssertSame(Generate.AddSin(flat, Multiple), Generate.AddSin(flat, Multiple, 0, 1, 0));
        await AssertSame(Generate.AddSin(flat, Multiple, Offset), Generate.AddSin(flat, Multiple, Offset, 1, 0));
        await AssertSame(Generate.AddSin(flat, Multiple, Offset, Oscillations), Generate.AddSin(flat, Multiple, Offset, Oscillations, 0));
        await AssertSame(Generate.AddSinInPlace(Generate.Zeros(Few), Multiple), Generate.AddSin(flat, Multiple));
        await AssertSame(Generate.AddSinInPlace(Generate.Zeros(Few), Multiple, Offset), Generate.AddSin(flat, Multiple, Offset));
        await AssertSame(Generate.AddSinInPlace(Generate.Zeros(Few), Multiple, Offset, Oscillations), Generate.AddSin(flat, Multiple, Offset, Oscillations));
    }

    /// <summary>Checks random values fill in a range of zero to one and a spread of one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Random_ShortFormsFillInTheirRange()
    {
        var half = Generate.Zeros(Few);
        half.AsSpan().Fill(Duty);

        await AssertWithin(Generate.RandomSample(Few), half, Duty);
        await AssertWithin(Generate.RandomSample(Few, Duty), half, Duty);
        await Assert.That(Generate.RandomAscending(Few).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomAscending(Few, Duty)[Few - 1]).IsGreaterThanOrEqualTo(Duty * Few);
        await Assert.That(Generate.RandomNormal(Few).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomNormal(Few, Offset).Length).IsEqualTo(Few);
        await Assert.That(double.IsFinite(Generate.RandomNormalNumber())).IsTrue();
        await Assert.That(double.IsFinite(Generate.RandomNormalNumber(Offset))).IsTrue();
        await Assert.That(Generate.RandomWalk(Few).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomWalk(Few, Multiple).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomCoordinates(Few).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomCoordinates(Few, Multiple).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomCoordinates(Few, Multiple, Multiple).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomCoordinates(Few, Multiple, Multiple, Offset).Length).IsEqualTo(Few);
        await Assert.That(Generate.RandomCoordinates().X).IsBetween(0, 1);
        await Assert.That(Generate.RandomCoordinates(Multiple).X).IsBetween(0, Multiple);
        await Assert.That(Generate.RandomCoordinates(Multiple, Multiple).Y).IsBetween(0, Multiple);
        await Assert.That(Generate.RandomCoordinates(Multiple, Multiple, Offset).X).IsBetween(Offset, Offset + Multiple);
        await Assert.That(Generate.RandomCoordinateRect().Width).IsGreaterThan(0);
        await Assert.That(Generate.RandomCoordinateRect(Multiple).Width).IsGreaterThan(0);
        await Assert.That(Generate.RandomCoordinateRect(Multiple, Multiple).Height).IsGreaterThan(0);
        await Assert.That(Generate.RandomCoordinateRect(Multiple, Multiple, Period).Height).IsGreaterThan(0);
        await Assert.That(Generate.RandomCoordinateLine().X1).IsBetween(0, 1);
        await Assert.That(Generate.RandomCoordinateLine(Multiple).X2).IsBetween(0, Multiple);
        await Assert.That(Generate.RandomCoordinateLine(Multiple, Multiple).Y1).IsBetween(0, Multiple);
        await Assert.That(Generate.RandomCoordinateLine(Multiple, Multiple, Offset).X1).IsBetween(Offset, Offset + Multiple);
    }

    /// <summary>Makes the first day of a month.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The day.</returns>
    private static DateTime Day(int year, int month) => new(year, month, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Asserts two rows of values are the same.</summary>
    /// <param name="actual">The values made.</param>
    /// <param name="expected">The values expected.</param>
    /// <returns>A task representing the asynchronous assertion.</returns>
    private static async Task AssertSame(double[] actual, double[] expected) =>
        await Assert.That(actual.AsSpan().SequenceEqual(expected)).IsTrue();

    /// <summary>Asserts two grids have the same values.</summary>
    /// <param name="actual">The grid made.</param>
    /// <param name="expected">The grid expected.</param>
    /// <returns>A task representing the asynchronous assertion.</returns>
    private static async Task AssertSame(RectangularGrid<double> actual, RectangularGrid<double> expected)
    {
        var same = actual.RowCount == expected.RowCount && actual.ColumnCount == expected.ColumnCount;
        for (var row = 0; same && row < actual.RowCount; row++)
        {
            for (var column = 0; same && column < actual.ColumnCount; column++)
            {
                same = actual[row, column].CompareTo(expected[row, column]) == 0;
            }
        }

        await Assert.That(same).IsTrue();
    }

    /// <summary>Asserts noise only adds to a curve.</summary>
    /// <param name="noisy">The curve with noise.</param>
    /// <param name="quiet">The curve without.</param>
    /// <returns>A task representing the asynchronous assertion.</returns>
    private static async Task AssertAbove(double[] noisy, double[] quiet)
    {
        var above = noisy.Length == quiet.Length;
        for (var index = 0; above && index < noisy.Length; index++)
        {
            above = noisy[index] >= quiet[index];
        }

        await Assert.That(above).IsTrue();
    }

    /// <summary>Asserts each value is near the one expected.</summary>
    /// <param name="actual">The values made.</param>
    /// <param name="expected">The values expected.</param>
    /// <param name="distance">The furthest a value may be.</param>
    /// <returns>A task representing the asynchronous assertion.</returns>
    private static async Task AssertWithin(double[] actual, double[] expected, double distance)
    {
        var near = actual.Length == expected.Length;
        for (var index = 0; near && index < actual.Length; index++)
        {
            near = Math.Abs(actual[index] - expected[index]) <= distance;
        }

        await Assert.That(near).IsTrue();
    }
}
