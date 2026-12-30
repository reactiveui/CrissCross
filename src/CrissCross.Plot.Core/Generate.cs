// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataGenerators;

namespace CrissCross.Plot;

#nullable enable

/// <summary>Generates sample data for plotting and testing.</summary>
public static partial class Generate
{
    /// <summary>The shared random-walk generator.</summary>
    public static readonly RandomWalker RandomWalker;

    /// <summary>The count used when none is given.</summary>
    private const int DefaultCount = 51;

    /// <summary>The year used when none is given.</summary>
    private const int DefaultYear = 2023;

    /// <summary>The mult used when none is given.</summary>
    private const double DefaultMult = 1000;

    /// <summary>The noise used when none is given.</summary>
    private const double DefaultNoise = .5;

    /// <summary>The tau used when none is given.</summary>
    private const double DefaultTau = 5;

    /// <summary>The cycles used when none is given.</summary>
    private const uint DefaultCycles = 20;

    /// <summary>The points per cycle used when none is given.</summary>
    private const uint DefaultPointsPerCycle = 1_000;

    /// <summary>The duty used when none is given.</summary>
    private const double DefaultDuty = .5;

    /// <summary>The point count used when none is given.</summary>
    private const int DefaultPointCount = 1000;

    /// <summary>The oscillations used when none is given.</summary>
    private const double DefaultOscillations = 2;

    /// <summary>The sine count used when none is given.</summary>
    private const int DefaultSineCount = 5;

    /// <summary>The x period used when none is given.</summary>
    private const double DefaultXPeriod = .2;

    /// <summary>The y period used when none is given.</summary>
    private const double DefaultYPeriod = .2;

    /// <summary>The multiple used when none is given.</summary>
    private const double DefaultMultiple = 100;

    /// <summary>The columns used when none is given.</summary>
    private const int DefaultColumns = 10;

    /// <summary>The rows used when none is given.</summary>
    private const int DefaultRows = 10;

    /// <summary>The width used when none is given.</summary>
    private const double DefaultWidth = .1;

    /// <summary>The height used when none is given.</summary>
    private const double DefaultHeight = .1;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const double TwoPiFactor = 2;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const double SigmoidScale = 10;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const double SigmoidMidpoint = 5;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int HarmonicStep = 2;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int AlphabetLength = 26;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int RandomScaleUpperBound = 5;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int HalvingDivisor = 2;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int QuarterHourMinutes = 15;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int BoxDistributionMaximum = 3;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int QuartileDivisor = 4;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const int UpperQuartileMultiplier = 3;

    /// <summary>Constant used to preserve a generated sample value.</summary>
    private const double NonZeroOffsetRatio = .001;

    /// <summary>The distance from a whole number of steps that is put down to rounding.</summary>
    private const double WholeStepTolerance = 1e-9;

    /// <summary>What to do about a range with too many values.</summary>
    private const string StepAdvice = "Use a larger step";

    /// <summary>Initializes the shared sample data generators in their original order.</summary>
    static Generate()
    {
        RandomData = new(0);
        Financial = new(0);
        RandomWalker = new(0);
    }

    /// <summary>Gets the shared random data generator used by this class.</summary>
    public static RandomDataGenerator RandomData { get; }

    /// <summary>Gets the shared financial data generator used by this class.</summary>
    public static FinancialDataGenerator Financial { get; }

    /// <summary>Returns evenly spaced values beginning at the supplied start value.</summary>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] Consecutive() =>
        Consecutive(DefaultCount, 1, 0);

    /// <summary>Returns evenly spaced values beginning at the supplied start value.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] Consecutive(int count) =>
        Consecutive(count, 1, 0);

    /// <summary>Returns evenly spaced values beginning at the supplied start value.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="delta">Spacing added between consecutive values.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] Consecutive(int count, double delta) =>
        Consecutive(count, delta, 0);

    /// <summary>Returns evenly spaced values beginning at the supplied start value.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="delta">Spacing added between consecutive values.</param>
    /// <param name="first">First value in the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] Consecutive(int count, double delta, double first)
    {
        var ys = new double[count];
        for (int i = 0; i < ys.Length; i++)
        {
            ys[i] = (i * delta) + first;
        }

        return ys;
    }

    /// <summary>Returns evenly spaced values beginning at the supplied start value.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <param name="timeSpan">Interval added between consecutive date/time values.</param>
    /// <returns>The generated array of values.</returns>
    public static DateTimeOffset[] Consecutive(int count, DateTimeOffset start, TimeSpan timeSpan)
    {
        var dates = new DateTimeOffset[count];

        for (int i = 0; i < count; i++)
        {
            dates[i] = start;
            start += timeSpan;
        }

        return dates;
    }

    /// <summary>Returns consecutive date/time values separated by the supplied interval.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <param name="timeSpan">Interval added between consecutive date/time values.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveDateTimes(int count, DateTimeOffset start, TimeSpan timeSpan) => Consecutive(count, start, timeSpan);

    /// <summary>Returns consecutive calendar days beginning at the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveDays(int count) =>
        ConsecutiveDays(count, DefaultYear, 1, 1);

    /// <summary>Returns consecutive calendar days beginning at the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="year">Year component of the starting date.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveDays(int count, int year) =>
        ConsecutiveDays(count, year, 1, 1);

    /// <summary>Returns consecutive calendar days beginning at the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="year">Year component of the starting date.</param>
    /// <param name="month">Month component of the starting date.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveDays(int count, int year, int month) =>
        ConsecutiveDays(count, year, month, 1);

    /// <summary>Returns consecutive calendar days beginning at the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="year">Year component of the starting date.</param>
    /// <param name="month">Month component of the starting date.</param>
    /// <param name="day">Day component of the starting date.</param>
    /// <returns>The generated array of values.</returns>
    public static DateTimeOffset[] ConsecutiveDays(int count, int year, int month, int day)
    {
        DateTimeOffset start = new(year, month, day, 0, 0, 0, TimeSpan.Zero);
        return Consecutive(count, start, TimeSpan.FromDays(1));
    }

    /// <summary>Returns consecutive calendar days beginning at the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveDays(int count, DateTimeOffset start) => Consecutive(count, start, TimeSpan.FromDays(1));

    /// <summary>Returns consecutive weekdays beginning at or after the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveWeekdays(int count) =>
        ConsecutiveWeekdays(count, DefaultYear, 1, 1);

    /// <summary>Returns consecutive weekdays beginning at or after the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="year">Year component of the starting date.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveWeekdays(int count, int year) =>
        ConsecutiveWeekdays(count, year, 1, 1);

    /// <summary>Returns consecutive weekdays beginning at or after the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="year">Year component of the starting date.</param>
    /// <param name="month">Month component of the starting date.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveWeekdays(int count, int year, int month) =>
        ConsecutiveWeekdays(count, year, month, 1);

    /// <summary>Returns consecutive weekdays beginning at or after the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="year">Year component of the starting date.</param>
    /// <param name="month">Month component of the starting date.</param>
    /// <param name="day">Day component of the starting date.</param>
    /// <returns>The generated array of values.</returns>
    public static DateTimeOffset[] ConsecutiveWeekdays(int count, int year, int month, int day)
    {
        DateTimeOffset start = new(year, month, day, 0, 0, 0, TimeSpan.Zero);
        return ConsecutiveWeekdays(count, start);
    }

    /// <summary>Returns consecutive weekdays beginning at or after the supplied date.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    public static DateTimeOffset[] ConsecutiveWeekdays(int count, DateTimeOffset start)
    {
        var dates = new DateTimeOffset[count];
        FillWeekdays(dates, start, static date => date.DayOfWeek, static date => date + TimeSpan.FromDays(1));
        return dates;
    }

    /// <summary>Returns consecutive hourly date/time values.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    public static DateTimeOffset[] ConsecutiveHours(int count)
    {
        var start = new DateTimeOffset(2023, 01, 01, 0, 0, 0, TimeSpan.Zero);
        return ConsecutiveHours(count, start);
    }

    /// <summary>Returns consecutive hourly date/time values.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveHours(int count, DateTimeOffset start) => Consecutive(count, start, TimeSpan.FromHours(1));

    /// <summary>Returns consecutive date/time values at fifteen-minute intervals.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveQuarterHours(int count, DateTimeOffset start) => Consecutive(count, start, TimeSpan.FromMinutes(QuarterHourMinutes));

    /// <summary>Returns consecutive date/time values at one-minute intervals.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveMinutes(int count, DateTimeOffset start) => Consecutive(count, start, TimeSpan.FromMinutes(1));

    /// <summary>Returns consecutive date/time values at one-second intervals.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DateTimeOffset[] ConsecutiveSeconds(int count, DateTimeOffset start) => Consecutive(count, start, TimeSpan.FromSeconds(1));

    /// <summary>Returns sampled sine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Sin() =>
        Sin(DefaultCount, 1, 0, 1, 0);

    /// <summary>Returns sampled sine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Sin(int count) =>
        Sin(count, 1, 0, 1, 0);

    /// <summary>Returns sampled sine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Sin(int count, double mult) =>
        Sin(count, mult, 0, 1, 0);

    /// <summary>Returns sampled sine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Sin(int count, double mult, double offset) =>
        Sin(count, mult, offset, 1, 0);

    /// <summary>Returns sampled sine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Sin(int count, double mult, double offset, double oscillations) =>
        Sin(count, mult, offset, oscillations, 0);

    /// <summary>Returns sampled sine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <param name="phase">Horizontal phase shift expressed as a fraction of a cycle.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Sin(int count, double mult, double offset, double oscillations, double phase) =>
        SampleWave(count, mult, offset, oscillations, phase, Math.Sin);

    /// <summary>Returns samples of a logistic curve with the requested scale and steepness.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] Sigmoidal(int count) =>
        Sigmoidal(count, 1.0, 1.0);

    /// <summary>Returns samples of a logistic curve with the requested scale and steepness.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] Sigmoidal(int count, double mult) =>
        Sigmoidal(count, mult, 1.0);

    /// <summary>Returns samples of a logistic curve with the requested scale and steepness.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="steepness">Slope applied to the logistic curve.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] Sigmoidal(int count, double mult, double steepness)
    {
        var ys = new double[count];

        for (int i = 0; i < count; i++)
        {
            var x = ((double)i / count * SigmoidScale) - SigmoidMidpoint;
            ys[i] = mult / (1 + Math.Exp(-x * steepness));
        }

        return ys;
    }

    /// <summary>Returns sampled cosine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Cos() =>
        Cos(DefaultCount, 1, 0, 1, 0);

    /// <summary>Returns sampled cosine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Cos(int count) =>
        Cos(count, 1, 0, 1, 0);

    /// <summary>Returns sampled cosine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Cos(int count, double mult) =>
        Cos(count, mult, 0, 1, 0);

    /// <summary>Returns sampled cosine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Cos(int count, double mult, double offset) =>
        Cos(count, mult, offset, 1, 0);

    /// <summary>Returns sampled cosine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Cos(int count, double mult, double offset, double oscillations) =>
        Cos(count, mult, offset, oscillations, 0);

    /// <summary>Returns sampled cosine-wave values with the requested amplitude, offset, and phase.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <param name="phase">Horizontal phase shift expressed as a fraction of a cycle.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Cos(int count, double mult, double offset, double oscillations, double phase) =>
        SampleWave(count, mult, offset, oscillations, phase, Math.Cos);

    /// <summary>Returns exponentially increasing samples with signal-scaled random noise.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] NoisyExponential(int count) =>
        NoisyExponential(count, DefaultMult, DefaultNoise, DefaultTau);

    /// <summary>Returns exponentially increasing samples with signal-scaled random noise.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] NoisyExponential(int count, double mult) =>
        NoisyExponential(count, mult, DefaultNoise, DefaultTau);

    /// <summary>Returns exponentially increasing samples with signal-scaled random noise.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="noise">Magnitude of random noise relative to the signal.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] NoisyExponential(int count, double mult, double noise) =>
        NoisyExponential(count, mult, noise, DefaultTau);

    /// <summary>Returns exponentially increasing samples with signal-scaled random noise.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="noise">Magnitude of random noise relative to the signal.</param>
    /// <param name="tau">Rate constant controlling the exponential curve.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] NoisyExponential(int count, double mult, double noise, double tau)
    {
        var values = new double[count];

        // add this to ensure we never actually return 0, so Log10() never returns infinity
        var offset = mult * NonZeroOffsetRatio;

        for (int i = 0; i < values.Length; i++)
        {
            var y = (Math.Exp(tau * ((double)i / GetIntervals(count))) - 1) / Math.Exp(tau); // 0 to 1
            y *= mult;
            y += Math.Abs(RandomData.RandomNormalNumber()) * noise * y;
            y += offset;
            values[i] = y;
        }

        return values;
    }

    /// <summary>Returns samples of a square wave with the requested duty cycle and levels.</summary>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>duty &lt; 0 || duty &gt; 1</c>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWave() =>
        SquareWave(DefaultCycles, DefaultPointsPerCycle, DefaultDuty, 0, 1);

    /// <summary>Returns samples of a square wave with the requested duty cycle and levels.</summary>
    /// <param name="cycles">Number of cycles to generate.</param>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>duty &lt; 0 || duty &gt; 1</c>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWave(uint cycles) =>
        SquareWave(cycles, DefaultPointsPerCycle, DefaultDuty, 0, 1);

    /// <summary>Returns samples of a square wave with the requested duty cycle and levels.</summary>
    /// <param name="cycles">Number of cycles to generate.</param>
    /// <param name="pointsPerCycle">Number of samples in each cycle.</param>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>duty &lt; 0 || duty &gt; 1</c>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWave(uint cycles, uint pointsPerCycle) =>
        SquareWave(cycles, pointsPerCycle, DefaultDuty, 0, 1);

    /// <summary>Returns samples of a square wave with the requested duty cycle and levels.</summary>
    /// <param name="cycles">Number of cycles to generate.</param>
    /// <param name="pointsPerCycle">Number of samples in each cycle.</param>
    /// <param name="duty">Fraction of each cycle assigned to the high level.</param>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>duty &lt; 0 || duty &gt; 1</c>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWave(uint cycles, uint pointsPerCycle, double duty) =>
        SquareWave(cycles, pointsPerCycle, duty, 0, 1);

    /// <summary>Returns samples of a square wave with the requested duty cycle and levels.</summary>
    /// <param name="cycles">Number of cycles to generate.</param>
    /// <param name="pointsPerCycle">Number of samples in each cycle.</param>
    /// <param name="duty">Fraction of each cycle assigned to the high level.</param>
    /// <param name="low">Value used for the low portion of the wave.</param>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>duty &lt; 0 || duty &gt; 1</c>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWave(uint cycles, uint pointsPerCycle, double duty, double low) =>
        SquareWave(cycles, pointsPerCycle, duty, low, 1);

    /// <summary>Returns samples of a square wave with the requested duty cycle and levels.</summary>
    /// <param name="cycles">Number of cycles to generate.</param>
    /// <param name="pointsPerCycle">Number of samples in each cycle.</param>
    /// <param name="duty">Fraction of each cycle assigned to the high level.</param>
    /// <param name="low">Value used for the low portion of the wave.</param>
    /// <param name="high">Value used for the high portion of the wave.</param>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>duty &lt; 0 || duty &gt; 1</c>.</exception>
    public static double[] SquareWave(uint cycles, uint pointsPerCycle, double duty, double low, double high)
    {
        if (duty < 0 || duty > 1)
        {
            throw new ArgumentException($"{nameof(duty)} must be in the range [0, 1]");
        }

        var points = cycles * pointsPerCycle;
        var cyclePointsHigh = (uint)(pointsPerCycle * duty);
        var cyclePointsLow = pointsPerCycle - cyclePointsHigh;

        var values = new double[points];

        uint i = 0;

        for (int c = 0; c < cycles; c++)
        {
            for (int p = 0; p < cyclePointsLow; p++)
            {
                values[i] = low;
                i++;
            }

            for (int p = 0; p < cyclePointsHigh; p++)
            {
                values[i] = high;
                i++;
            }
        }

        return values;
    }

    /// <summary>Returns a square-wave approximation formed from odd sine harmonics.</summary>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWaveFromSines() =>
        SquareWaveFromSines(DefaultPointCount, DefaultOscillations, DefaultSineCount);

    /// <summary>Returns a square-wave approximation formed from odd sine harmonics.</summary>
    /// <param name="pointCount">Number of samples in the approximation.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWaveFromSines(int pointCount) =>
        SquareWaveFromSines(pointCount, DefaultOscillations, DefaultSineCount);

    /// <summary>Returns a square-wave approximation formed from odd sine harmonics.</summary>
    /// <param name="pointCount">Number of samples in the approximation.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] SquareWaveFromSines(int pointCount, double oscillations) =>
        SquareWaveFromSines(pointCount, oscillations, DefaultSineCount);

    /// <summary>Returns a square-wave approximation formed from odd sine harmonics.</summary>
    /// <param name="pointCount">Number of samples in the approximation.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <param name="sineCount">Number of odd harmonics to include.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] SquareWaveFromSines(int pointCount, double oscillations, int sineCount)
    {
        var values = new double[pointCount];
        var deltaX = Math.PI * TwoPiFactor * oscillations / GetIntervals(pointCount);

        for (int j = 0; j < sineCount; j++)
        {
            var harmonic = (j * HarmonicStep) + 1;
            for (int i = 0; i < pointCount; i++)
            {
                values[i] += Math.Sin(i * deltaX * harmonic) / harmonic;
            }
        }

        return values;
    }

    /// <summary>Returns an array filled with zero values.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Zeros(int count) => Repeating(count, 0);

    /// <summary>Returns an array filled with one values.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Ones(int count) => Repeating(count, 1);

    /// <summary>Returns an array filled with the supplied value.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="value">Value repeated in the returned array.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] Repeating(int count, double value)
    {
        var values = new double[count];

        for (int i = 0; i < values.Length; i++)
        {
            values[i] = value;
        }

        return values;
    }

    /// <summary>Returns an array filled with NaN values.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] NaN(int count) => Repeating(count, double.NaN);

    // TODO: obsolete this
    /// <summary>Returns values from start towards stop one apart. The stop is the last value when the steps reach it.</summary>
    /// <param name="start">The first value.</param>
    /// <param name="stop">The value to stop at.</param>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The stop is below the start, or there are too many values.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Range(double start, double stop) => Range(start, stop, 1D, null);

    /// <summary>Returns values from start towards stop at the requested step. The stop is the last value when the step reaches it.</summary>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <param name="stop">Ending value for the generated sequence.</param>
    /// <param name="step">Increment between generated values.</param>
    /// <returns>The generated array of values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The step does not lead to the stop, or gives too many values.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] Range(double start, double stop, double step) => Range(start, stop, step, null);

    /// <summary>Returns values from start towards stop at the requested step, within limits of its own.</summary>
    /// <param name="start">The first value.</param>
    /// <param name="stop">The value to stop at.</param>
    /// <param name="step">The distance between values.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The step does not lead to the stop, or gives too many values.</exception>
    public static double[] Range(double start, double stop, double step, PlotResourceLimits? limits)
    {
        var limit = (limits ?? PlotResourceLimits.Default).MaximumRangeValues;
        var intervals = (stop - start) / step;
        var nearest = Math.Round(intervals);
        if (Math.Abs(intervals - nearest) <= WholeStepTolerance)
        {
            PlotResourceLimits.ThrowIfOver(nearest + 1, limit, nameof(PlotResourceLimits.MaximumRangeValues), nameof(step), StepAdvice);
            return Range(start, stop, (int)nearest + 1);
        }

        // The step does not reach the stop, so the values keep the step and end short of it.
        PlotResourceLimits.ThrowIfOver(Math.Floor(intervals) + 1, limit, nameof(PlotResourceLimits.MaximumRangeValues), nameof(step), StepAdvice);
        var count = (int)Math.Floor(intervals) + 1;
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(count);
        var values = new double[count];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = start + (i * step);
        }

        return values;
    }

    /// <summary>Returns values from start to stop at the requested step, including the endpoints.</summary>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <param name="stop">Ending value for the generated sequence.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RangeWithStep(double start, double stop) =>
        RangeWithStep(start, stop, 1);

    /// <summary>Returns values from start to stop at the requested step, including the endpoints.</summary>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <param name="stop">Ending value for the generated sequence.</param>
    /// <param name="step">Increment between generated values.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RangeWithStep(double start, double stop, double step) => Range(start, stop, step);

    /// <summary>Returns values from start to stop at the requested step, within limits of its own.</summary>
    /// <param name="start">The first value.</param>
    /// <param name="stop">The value to stop at.</param>
    /// <param name="step">The distance between values.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The step does not lead to the stop, or gives too many values.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RangeWithStep(double start, double stop, double step, PlotResourceLimits? limits) => Range(start, stop, step, limits);

    /// <summary>Returns the requested number of values spanning start through stop.</summary>
    /// <param name="start">Starting value or date/time for the generated sequence.</param>
    /// <param name="stop">Ending value for the generated sequence.</param>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RangeWithCount(double start, double stop, int count) => Range(start, stop, count);

    /// <summary>Returns a two-dimensional array with constant row-major spacing.</summary>
    /// <param name="rows">Number of rows to generate.</param>
    /// <param name="columns">Number of columns to generate.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Consecutive2D(int rows, int columns) =>
        Consecutive2D(rows, columns, 1, 0);

    /// <summary>Returns a two-dimensional array with constant row-major spacing.</summary>
    /// <param name="rows">Number of rows to generate.</param>
    /// <param name="columns">Number of columns to generate.</param>
    /// <param name="spacing">Spacing between adjacent values.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Consecutive2D(int rows, int columns, double spacing) =>
        Consecutive2D(rows, columns, spacing, 0);

    /// <summary>Returns a two-dimensional array with constant row-major spacing.</summary>
    /// <param name="rows">Number of rows to generate.</param>
    /// <param name="columns">Number of columns to generate.</param>
    /// <param name="spacing">Spacing between adjacent values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <returns>The generated rectangular grid value.</returns>
    public static RectangularGrid<double> Consecutive2D(int rows, int columns, double spacing, double offset)
    {
        var data = new RectangularGrid<double>(rows, columns);

        var count = offset;
        for (var y = 0; y < data.GetLength(0); y++)
        {
            for (int x = 0; x < data.GetLength(1); x++)
            {
                data[y, x] = count;
                count += spacing;
            }
        }

        return data;
    }

    /// <summary>Returns a two-dimensional sine pattern for the requested dimensions and periods.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Sin2D(int width, int height) =>
        Sin2D(width, height, DefaultXPeriod, DefaultYPeriod, DefaultMultiple);

    /// <summary>Returns a two-dimensional sine pattern for the requested dimensions and periods.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <param name="periodX">Horizontal period factor for the generated pattern.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Sin2D(int width, int height, double periodX) =>
        Sin2D(width, height, periodX, DefaultYPeriod, DefaultMultiple);

    /// <summary>Returns a two-dimensional sine pattern for the requested dimensions and periods.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <param name="periodX">Horizontal period factor for the generated pattern.</param>
    /// <param name="periodY">Vertical period factor for the generated pattern.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Sin2D(int width, int height, double periodX, double periodY) =>
        Sin2D(width, height, periodX, periodY, DefaultMultiple);

    /// <summary>Returns a two-dimensional sine pattern for the requested dimensions and periods.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <param name="periodX">Horizontal period factor for the generated pattern.</param>
    /// <param name="periodY">Vertical period factor for the generated pattern.</param>
    /// <param name="multiple">Intensity multiplier applied to the generated pattern.</param>
    /// <returns>The generated rectangular grid value.</returns>
    public static RectangularGrid<double> Sin2D(int width, int height, double periodX, double periodY, double multiple)
    {
        var intensities = new RectangularGrid<double>(height, width);

        for (int y = 0; y < height; y++)
        {
            var siny = Math.Cos(y * periodY) * multiple;
            for (int x = 0; x < width; x++)
            {
                var sinx = Math.Sin(x * periodX) * multiple;
                intensities[y, x] = sinx + siny;
            }
        }

        return intensities;
    }

    /// <summary>Returns a two-dimensional diagonal gradient spanning the supplied bounds.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Ramp2D(int width, int height) =>
        Ramp2D(width, height, 0, 1);

    /// <summary>Returns a two-dimensional diagonal gradient spanning the supplied bounds.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <returns>The generated rectangular grid value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RectangularGrid<double> Ramp2D(int width, int height, double min) =>
        Ramp2D(width, height, min, 1);

    /// <summary>Returns a two-dimensional diagonal gradient spanning the supplied bounds.</summary>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated rectangular grid value.</returns>
    public static RectangularGrid<double> Ramp2D(int width, int height, double min, double max)
    {
        var intensities = new RectangularGrid<double>(height, width);

        var span = max - min;

        for (int y = 0; y < height; y++)
        {
            var valY = (((double)y / height) * span) + min;

            for (int x = 0; x < width; x++)
            {
                intensities[y, x] = (((((double)x / width) * span) + min) + valY) / HalvingDivisor;
            }
        }

        return intensities;
    }

    /// <summary>Returns rooted vectors sampled across the requested grid.</summary>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RootedCoordinateVector[] SampleVectors() =>
        SampleVectors(DefaultColumns, DefaultRows, 1);

    /// <summary>Returns rooted vectors sampled across the requested grid.</summary>
    /// <param name="columns">Number of columns to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RootedCoordinateVector[] SampleVectors(int columns) =>
        SampleVectors(columns, DefaultRows, 1);

    /// <summary>Returns rooted vectors sampled across the requested grid.</summary>
    /// <param name="columns">Number of columns to generate.</param>
    /// <param name="rows">Number of rows to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static RootedCoordinateVector[] SampleVectors(int columns, int rows) =>
        SampleVectors(columns, rows, 1);

    /// <summary>Returns rooted vectors sampled across the requested grid.</summary>
    /// <param name="columns">Number of columns to generate.</param>
    /// <param name="rows">Number of rows to generate.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <returns>The generated array of values.</returns>
    public static RootedCoordinateVector[] SampleVectors(int columns, int rows, double oscillations)
    {
        var xs = Consecutive(columns);
        var ys = Consecutive(rows);

        List<RootedCoordinateVector> vectors = new();
        for (int i = 0; i < xs.Length; i++)
        {
            for (int j = 0; j < ys.Length; j++)
            {
                var x = (double)i / xs.Length * Math.PI * oscillations;
                var y = (double)j / ys.Length * Math.PI * oscillations;
                var deltaX = Math.Sin(x) + Math.Sin(y);
                var deltaY = Math.Sin(x) - Math.Sin(y);
                System.Numerics.Vector2 v = new((float)deltaX, (float)deltaY);
                Coordinates pt = new(xs[i], ys[j]);
                RootedCoordinateVector vector = new(pt, v);
                vectors.Add(vector);
            }
        }

        return vectors.ToArray();
    }

    /// <summary>Returns a copy of the input values with random noise added.</summary>
    /// <param name="input">Source values copied before noise is added.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] AddNoise(double[] input) =>
        AddNoise(input, 1);

    /// <summary>Returns a copy of the input values with random noise added.</summary>
    /// <param name="input">Source values copied before noise is added.</param>
    /// <param name="magnitude">Maximum scale of the random perturbation.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] AddNoise(double[] input, double magnitude) => RandomData.AddNoise(input, magnitude);

    /// <summary>Adds random noise to each value in the supplied array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddNoiseInPlace(double[] values) =>
        AddNoiseInPlace(values, 1);

    /// <summary>Adds random noise to each value in the supplied array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="magnitude">Maximum scale of the random perturbation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddNoiseInPlace(double[] values, double magnitude) => RandomData.AddNoiseInPlace(values, magnitude);

    /// <summary>Adds a sine wave to the supplied array and returns that same array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <returns>The same array after the sine wave has been added.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSinInPlace(double[] values) =>
        AddSinInPlace(values, 1, 0, 1, 0);

    /// <summary>Adds a sine wave to the supplied array and returns that same array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The same array after the sine wave has been added.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSinInPlace(double[] values, double mult) =>
        AddSinInPlace(values, mult, 0, 1, 0);

    /// <summary>Adds a sine wave to the supplied array and returns that same array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <returns>The same array after the sine wave has been added.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSinInPlace(double[] values, double mult, double offset) =>
        AddSinInPlace(values, mult, offset, 1, 0);

    /// <summary>Adds a sine wave to the supplied array and returns that same array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <returns>The same array after the sine wave has been added.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSinInPlace(double[] values, double mult, double offset, double oscillations) =>
        AddSinInPlace(values, mult, offset, oscillations, 0);

    /// <summary>Adds a sine wave to the supplied array and returns that same array.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <param name="phase">Horizontal phase shift expressed as a fraction of a cycle.</param>
    /// <returns>The same array after the sine wave has been added.</returns>
    public static double[] AddSinInPlace(double[] values, double mult, double offset, double oscillations, double phase)
    {
        var sinScale = TwoPiFactor * Math.PI * oscillations / GetIntervals(values.Length);
        for (int i = 0; i < values.Length; i++)
        {
            values[i] += (Math.Sin((i * sinScale) + (phase * Math.PI * TwoPiFactor)) * mult) + offset;
        }

        return values;
    }

    /// <summary>Returns a copy of the supplied array with a sine wave added.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSin(double[] values) =>
        AddSin(values, 1, 0, 1, 0);

    /// <summary>Returns a copy of the supplied array with a sine wave added.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSin(double[] values, double mult) =>
        AddSin(values, mult, 0, 1, 0);

    /// <summary>Returns a copy of the supplied array with a sine wave added.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSin(double[] values, double mult, double offset) =>
        AddSin(values, mult, offset, 1, 0);

    /// <summary>Returns a copy of the supplied array with a sine wave added.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] AddSin(double[] values, double mult, double offset, double oscillations) =>
        AddSin(values, mult, offset, oscillations, 0);

    /// <summary>Returns a copy of the supplied array with a sine wave added.</summary>
    /// <param name="values">Array modified by the operation.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <param name="phase">Horizontal phase shift expressed as a fraction of a cycle.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] AddSin(double[] values, double mult, double offset, double oscillations, double phase)
    {
        var values2 = new double[values.Length];
        Array.Copy(values, values2, values.Length);
        _ = AddSinInPlace(values2, mult, offset, oscillations, phase);
        return values2;
    }

    /// <summary>Fills an array with consecutive days, leaving out Saturdays and Sundays.</summary>
    /// <typeparam name="T">The type of the dates.</typeparam>
    /// <param name="dates">The array to fill.</param>
    /// <param name="start">The first date to consider.</param>
    /// <param name="getDay">Gets the day of the week of a date.</param>
    /// <param name="getNext">Gets the day after a date.</param>
    internal static void FillWeekdays<T>(T[] dates, T start, Func<T, DayOfWeek> getDay, Func<T, T> getNext)
    {
        var i = 0;
        while (i < dates.Length)
        {
            while (getDay(start) is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                start = getNext(start);
            }

            dates[i] = start;
            i++;
            start = getNext(start);
        }
    }

    /// <summary>Samples a periodic function over evenly spaced angles.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude applied to each value.</param>
    /// <param name="offset">Value added to each sample.</param>
    /// <param name="oscillations">Number of wave cycles across the samples.</param>
    /// <param name="phase">Shift expressed as a fraction of a cycle.</param>
    /// <param name="wave">The function of an angle in radians.</param>
    /// <returns>The samples.</returns>
    internal static double[] SampleWave(int count, double mult, double offset, double oscillations, double phase, Func<double, double> wave)
    {
        var angleStep = TwoPiFactor * Math.PI * oscillations / GetIntervals(count);
        var ys = new double[count];
        for (int i = 0; i < ys.Length; i++)
        {
            ys[i] = (wave((i * angleStep) + (phase * Math.PI * TwoPiFactor)) * mult) + offset;
        }

        return ys;
    }

    /// <summary>Returns evenly spaced values between the supplied endpoints.</summary>
    /// <param name="start">Starting value of the sequence.</param>
    /// <param name="stop">Ending value of the sequence.</param>
    /// <param name="n">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    private static double[] Range(double start, double stop, int n)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(n);
        var values = new double[n];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = ((stop - start) * i / GetIntervals(n)) + start;
        }

        return values;
    }

    /// <summary>Gets every marker shape.</summary>
    /// <returns>The values defined by <see cref="MarkerShape"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static MarkerShape[] GetMarkerShapes() => Enum.GetValues<MarkerShape>();

    /// <summary>Counts the spaces between evenly spaced values.</summary>
    /// <param name="count">The number of values.</param>
    /// <returns>The number of spaces, or 1 for a single value so that it can be divided by.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int GetIntervals(int count) => Math.Max(1, count - 1);
}
