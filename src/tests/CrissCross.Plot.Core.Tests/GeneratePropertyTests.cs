// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Colormaps;
using CrissCross.Plot.DataGenerators;
using CrissCross.Plot.Statistics;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemoryLimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks generated data has the length, spacing and limits asked for.</summary>
public sealed class GeneratePropertyTests
{
    /// <summary>The largest number of values to generate.</summary>
    private const int MaximumCount = 60;

    /// <summary>The largest value to ask for.</summary>
    private const int MaximumValue = 50;

    /// <summary>Doubles a value.</summary>
    private const int Twice = 2;

    /// <summary>The phase of a quarter of a turn.</summary>
    private const double QuarterTurnPhase = 0.25;

    /// <summary>The cycles of a square wave when none are asked for.</summary>
    private const uint DefaultCycles = 20;

    /// <summary>The points in a cycle of a square wave when none are asked for.</summary>
    private const uint DefaultPointsPerCycle = 1000;

    /// <summary>A duty above the most a square wave can have.</summary>
    private const double TooMuchDuty = 2;

    /// <summary>The minutes in a quarter of an hour.</summary>
    private const int QuarterHour = 15;

    /// <summary>The default distance between the pixels of a wave picture.</summary>
    private const double WavePeriod = 0.2;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The days in a week.</summary>
    private const int Week = 7;

    /// <summary>The radians in a turn.</summary>
    private const double Turn = Math.PI + Math.PI;

    /// <summary>The first date of the generated dates.</summary>
    private static readonly DateTime _firstDate = new(2_020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Makes a count, with no values and one value often, and two different limits in order.</summary>
    private static readonly Gen<Drawn<int, double, double>> _requests =
        from count in Weighted.Choose(Weighted.Of(1, Gen.Const(0)), Weighted.Of(1, Gen.Const(1)), Weighted.Of(4, Gen.Int[2, MaximumCount]))
        from low in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        select Drawn.Of(count, (double)low, (double)(low + length));

    /// <summary>The number of samples and the scaling of a wave.</summary>
    private static readonly Gen<Drawn<int, double, double, double, double>> _waves =
        Gen.Select(Gen.Int[2, 50], Gen.Double[-10D, 10D], Gen.Double[-10D, 10D], Gen.Double[0D, 3D], Gen.Double[-1D, 1D], Drawn.Of);

    /// <summary>Checks evenly spaced values start, step and end where asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EvenValues_AreEvenlySpaced()
    {
        var checks = PropertyCheck.Holds(_requests, static request =>
        {
            var (count, low, high) = request;
            var range = Generate.RangeWithCount(low, high, count);
            var step = count > 1 ? (high - low) / (count - 1) : 0;
            var whole = Generate.RangeWithStep(low, high);
            return IsLine(range, count, low, step)
                && IsLine(whole, (int)(high - low) + 1, low, 1)
                && IsLine(Generate.Consecutive(count, high, low), count, low, high)
                && IsLine(Generate.Repeating(count, low), count, low, 0)
                && IsLine(Generate.Zeros(count), count, 0, 0)
                && IsLine(Generate.Ones(count), count, 1, 0)
                && Array.TrueForAll(Generate.NaN(count), double.IsNaN);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks waves are real numbers inside their height, and that adding one matches making one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Waves_StayInsideTheirHeight()
    {
        var checks = PropertyCheck.Holds(_requests, static request =>
        {
            var (count, low, height) = request with { Third = request.Third - request.Second };
            var sin = Generate.Sin(count, height, low);
            var cos = Generate.Cos(count, height, low);
            var ones = Generate.Ones(count);
            var sum = Generate.AddSin(ones, height, low);
            var quarterTurn = Generate.Sin(count, height, low, 1, QuarterTurnPhase);
            return IsInside(sin, count, low - height, low + height)
                && IsInside(cos, count, low - height, low + height)
                && Matches(count, i => sum[i] - 1, i => sin[i])
                && Matches(count, i => quarterTurn[i], i => cos[i])
                && Matches(count, i => ones[i], static _ => 1)
                && IsInside(Generate.Sigmoidal(count, height), count, 0, height)
                && IsInside(Generate.SquareWaveFromSines(count), count, -height * Twice, height * Twice)
                && IsInside(Generate.NoisyExponential(count, height, 0), count, double.Epsilon, height * Twice);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a square wave has the asked part of each cycle high.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareWave_IsHighForItsDuty()
    {
        const int Points = 8;
        var checks = PropertyCheck.Holds(Gen.Select(_requests, Gen.Int[0, Points], Drawn.Of), static input =>
        {
            var ((cycles, low, high), highPoints) = input;
            var wave = Generate.SquareWave((uint)cycles, Points, (double)highPoints / Points, low, high);
            return Matches(cycles * Points, i => wave[i], i => i % Points < Points - highPoints ? low : high) && wave.Length == cycles * Points;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => Generate.SquareWave(DefaultCycles, DefaultPointsPerCycle, -1)).Throws<ArgumentException>();
        await Assert.That(static () => Generate.SquareWave(DefaultCycles, DefaultPointsPerCycle, TooMuchDuty)).Throws<ArgumentException>();
    }

    /// <summary>Checks dates go up by the same time, for dates with and without an offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dates_GoUpEvenly()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_requests, Gen.Int[0, MaximumValue], Drawn.Of), static input =>
        {
            var count = input.First.First;
            var days = input.Second;
            var start = _firstDate.AddDays(input.Second);
            var offsetStart = new DateTimeOffset(start, TimeSpan.FromHours(1));
            var step = TimeSpan.FromDays(days);
            return IsEven(Generate.ConsecutiveDays(count, start).ToDateTimes(), Generate.ConsecutiveDays(count, offsetStart), start, TimeSpan.FromDays(1))
                && IsEven(Generate.ConsecutiveHours(count, start).ToDateTimes(), Generate.ConsecutiveHours(count, offsetStart), start, TimeSpan.FromHours(1))
                && IsEven(Generate.ConsecutiveQuarterHours(count, start).ToDateTimes(), Generate.ConsecutiveQuarterHours(count, offsetStart), start, TimeSpan.FromMinutes(QuarterHour))
                && IsEven(Generate.ConsecutiveMinutes(count, start).ToDateTimes(), Generate.ConsecutiveMinutes(count, offsetStart), start, TimeSpan.FromMinutes(1))
                && IsEven(Generate.ConsecutiveSeconds(count, start).ToDateTimes(), Generate.ConsecutiveSeconds(count, offsetStart), start, TimeSpan.FromSeconds(1))
                && IsEven(Generate.ConsecutiveDateTimes(count, start, step).ToDateTimes(), Generate.ConsecutiveDateTimes(count, offsetStart, step), start, step);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Generate.ConsecutiveDays(1, _firstDate.Year).ToDateTimes()).IsEquivalentTo([_firstDate]);
        await Assert.That(Generate.ConsecutiveHours(1)[0].Hour).IsEqualTo(0);
    }

    /// <summary>Checks times of day go up by the same step and carry on from midnight when they pass the end of the day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConsecutiveTimes_GoUpEvenlyAroundTheClock()
    {
        var starts = Gen.Long[0, TimeSpan.TicksPerDay - 1];
        var steps = Gen.Long[-TimeSpan.TicksPerDay, TimeSpan.TicksPerDay];
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, MaximumCount], starts, steps, Drawn.Of), static input =>
        {
            var start = new TimeOnly(input.Second);
            var step = TimeSpan.FromTicks(input.Third);
            var times = Generate.ConsecutiveTimes(input.First, start, step);
            var isEven = times.Length == input.First;
            for (var i = 0; isEven && i < times.Length; i++)
            {
                var passed = ((input.Second + (input.Third * i)) % TimeSpan.TicksPerDay) + TimeSpan.TicksPerDay;
                isEven = times[i].Ticks == passed % TimeSpan.TicksPerDay;
            }

            return isEven
                && Generate.ConsecutiveHours(input.First, start).AsSpan().SequenceEqual(Generate.ConsecutiveTimes(input.First, start, TimeSpan.FromHours(1)))
                && Generate.ConsecutiveMinutes(input.First, start).AsSpan().SequenceEqual(Generate.ConsecutiveTimes(input.First, start, TimeSpan.FromMinutes(1)))
                && Generate.ConsecutiveSeconds(input.First, start).AsSpan().SequenceEqual(Generate.ConsecutiveTimes(input.First, start, TimeSpan.FromSeconds(1)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks weekdays are every date from the start that is not on a weekend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Weekdays_LeaveOutWeekendsOnly()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_requests, Gen.Int[0, MaximumValue], Drawn.Of), static input =>
        {
            var count = input.First.First;
            var start = _firstDate.AddDays(input.Second);
            var expected = new List<DateTime>();
            for (var date = start; expected.Count < count; date = date.AddDays(1))
            {
                if (date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
                {
                    expected.Add(date);
                }
            }

            var offsets = Generate.ConsecutiveWeekdays(count, new DateTimeOffset(start, TimeSpan.Zero));
            return Generate.ConsecutiveWeekdays(count, start).ToDateTimes().AsSpan().SequenceEqual(expected.ToArray())
                && Generate.ConsecutiveWeekdays(count, start.Year, start.Month, start.Day).ToDateTimes().AsSpan().SequenceEqual(expected.ToArray())
                && Array.ConvertAll(offsets, static date => date.DateTime).AsSpan().SequenceEqual(expected.ToArray());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks grids have the asked shape and values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grids_HaveTheirShape()
    {
        const int MaximumSide = 8;
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MaximumSide], Gen.Int[1, MaximumSide], Drawn.Of), static size =>
        {
            var (rows, columns) = size;
            var count = Generate.Consecutive2D(rows, columns, Twice, 1);
            var ramp = Generate.Ramp2D(columns, rows, -1);
            var sin = Generate.Sin2D(columns, rows, WavePeriod, WavePeriod, 1);
            var vectors = Generate.SampleVectors(columns, rows);
            return HasShape(count, rows, columns)
                && HasShape(ramp, rows, columns)
                && HasShape(sin, rows, columns)
                && Matches(rows * columns, i => count[i / columns, i % columns], static i => (i * Twice) + 1)
                && Matches(rows * columns, i => ramp[i / columns, i % columns], i => GetRamp(Drawn.Of(i / columns, i % columns), rows, columns))
                && Matches(rows * columns, i => sin[i / columns, i % columns], i => GetWave(Drawn.Of(i / columns, i % columns)))
                && Array.TrueForAll(vectors, vector => IsSampleVector(vector, rows, columns))
                && vectors.Length == rows * columns;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks random numbers stay inside their limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomNumbers_StayInsideTheirLimits()
    {
        var checks = PropertyCheck.Holds(
            _requests,
            static request =>
            {
                var (count, low, high) = request;
                var ascending = Generate.RandomAscending(count, 0, high - low);
                var walk = Generate.RandomWalk(count, high - low, low);
                var noise = Generate.AddNoise(Generate.Repeating(count, low), high - low);
                var integers = Generate.RandomIntegers(count, (int)low, (int)high);
                return IsInside(Generate.RandomSample(count, low, high), count, low, high)
                    && IsInside(Generate.RandomNumbers(count, low, high), count, low, high)
                    && IsInside(Generate.RandomNumbers(count, high - low), count, 0, high - low)
                    && IsInside([Generate.RandomNumber(), Generate.RandomNumber(1)], Twice, 0, 1)
                    && IsInside([Generate.RandomNumber(low, high), Generate.RandomInteger((int)low, (int)high)], Twice, low, high)
                    && IsInside(Array.ConvertAll(integers, static value => (double)value), count, low, high - 1)
                    && IsInside(Array.ConvertAll(Generate.RandomIntegers(count, MaximumValue), static value => (double)value), count, 0, MaximumValue - 1)
                    && IsInside(noise, count, low - (high - low), high)
                    && HasSteps(ascending, count, 0, high - low)
                    && HasSteps(walk, count, low - high, high - low)
                    && (count == 0 || Exactly.Same(walk[0], low));
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks random places stay inside their area, and that each multiplier only affects its own direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomPlaces_StayInsideTheirArea()
    {
        var checks = PropertyCheck.Holds(
            _requests,
            static request =>
            {
                var (count, low, high) = request;
                var limits = new AxisLimits(low, high, low + high, high + high);
                var line = Generate.RandomCoordinateLine(high - low, 1, low, 1);
                var flat = Generate.RandomCoordinateRect(1, 0);
                var thin = Generate.RandomCoordinateRect(0);
                return Generate.RandomLocations(count, limits).Length == count
                    && Array.TrueForAll(Generate.RandomLocations(count, limits), limits.Contains)
                    && Array.TrueForAll([.. Generate.RandomLocations(count), .. Generate.RandomCoordinates(count), Generate.RandomLocation()], new AxisLimits(0, 1, 0, 1).Contains)
                    && IsInside([line.X1, line.X2], Twice, low, high)
                    && IsInside([line.Y1, line.Y2], Twice, 1, Twice)
                    && flat is { Width: > 0, Height: 0 }
                    && thin is { Width: 0, Height: > 0 };
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks random prices hold together: the high and low surround the open and close.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomPrices_HoldTogether()
    {
        var checks = PropertyCheck.Holds(
            _requests,
            static request =>
            {
                var count = request.First;
                var financial = new FinancialDataGenerator(count);
                var byMinute = financial.OHLCsByMinute(count);
                var daily = Generate.RandomOHLCs(count, _firstDate);
                return byMinute.Length == count
                    && daily.Count == count
                    && Generate.RandomOHLCs(count).Count == count
                    && Array.TrueForAll([.. byMinute, .. daily, Generate.RandomOHLC(_firstDate)], HoldsTogether)
                    && Array.TrueForAll(byMinute, static price => price.TimeSpan == TimeSpan.FromMinutes(1))
                    && Generate.RandomOHLC(_firstDate).DateTime == _firstDate;
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks random boxes have their parts in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomBox_HasItsPartsInOrder()
    {
        var checks = PropertyCheck.Holds(
            _requests,
            static request =>
            {
                var box = Generate.RandomBox(request.Second);
                double?[] parts = [box.WhiskerMin, box.BoxMin, box.BoxMiddle, box.BoxMax, box.WhiskerMax];
                var isOrdered = true;
                for (var i = 1; i < parts.Length; i++)
                {
                    isOrdered &= parts[i] >= parts[i - 1];
                }

                return isOrdered && Exactly.Same(box.Position, request.Second);
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks random text, colors and shapes are ones that can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomStyles_AreDrawable()
    {
        var checks = PropertyCheck.Holds(
            _requests,
            static request =>
            {
                var text = Generate.RandomString(request.First);
                var dark = Generate.RandomColor((byte)(request.First + 1));
                return text.Length == request.First
                    && Array.TrueForAll(text.ToCharArray(), static letter => letter is >= 'A' and <= 'Z')
                    && Math.Max(dark.R, Math.Max(dark.G, dark.B)) <= request.First
                    && Generate.RandomColors(request.First, new Viridis()).Length == request.First
                    && Generate.RandomColor(new Viridis()).A == byte.MaxValue
                    && Generate.RandomColor().A == byte.MaxValue
                    && Generate.RandomHue().A == byte.MaxValue
                    && !Generate.RandomFilledMarkerShape().IsLineOnly()
                    && Enum.IsDefined(Generate.RandomMarkerShape())
                    && Array.IndexOf(LinePattern.GetAllPatterns(), Generate.RandomLinePattern()) >= 0;
            });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks many normal numbers have the asked mean and spread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NormalNumbers_HaveTheirMeanAndSpread()
    {
        const int Count = 100_000;
        const double Mean = 5;
        const double Spread = 2;
        const double Error = 0.05;
        var values = new RandomDataGenerator(Count).RandomNormalSample(Count, Mean, Spread);

        await Assert.That(Descriptive.Mean(values)).IsEqualTo(Mean).Within(Error);
        await Assert.That(Descriptive.StandardDeviation(values)).IsEqualTo(Spread).Within(Error);
    }

    /// <summary>Checks the sample data has its known shape, and that callers get their own copy of the picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleData_IsComplete()
    {
        const int Primes = 100;
        const int LongestGap = 180;
        const int Heights = 20;
        var picture = SampleData.MonaLisa();
        var original = picture[0, 0];
        picture[0, 0] = original + 1;

        await Assert.That(SampleData.FirstHundredPrimes.Count).IsEqualTo(Primes);
        await Assert.That(SampleData.Faithful).IsNotEmpty();
        await Assert.That(Array.TrueForAll(SampleData.Faithful, static gap => gap is > 0 and < LongestGap)).IsTrue();
        await Assert.That(SampleData.MonaLisa()[0, 0]).IsEqualTo(original);
        await Assert.That(SampleData.MaleHeights(Heights).Length).IsEqualTo(Heights);
        await Assert.That(SampleData.FemaleHeights(Heights).Length).IsEqualTo(Heights);
        await Assert.That(Array.TrueForAll(Generate.RangeWithCount(0, 1, Heights), static x => SampleData.DunningKrugerCurve(x) is >= 0 and <= 1)).IsTrue();
    }

    /// <summary>The weekdays are the first days from the start that are not on a weekend, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FillWeekdays_MatchesCountingDays() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.Int[0, 3000], Gen.Int[0, 20], Drawn.Of), static input =>
        {
            var (start, count) = input;
            var actual = new int[count];
            Generate.FillWeekdays(actual, start, static day => (DayOfWeek)(day % Week), static day => day + 1);
            var day = start;
            for (var i = 0; i < count; i++, day++)
            {
                while ((DayOfWeek)(day % Week) is DayOfWeek.Saturday or DayOfWeek.Sunday)
                {
                    day++;
                }

                if (actual[i] != day)
                {
                    return false;
                }
            }

            return true;
        })).IsGreaterThan(0);

    /// <summary>Each sample is the function of its angle, scaled and shifted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleWave_SamplesTheFunction() =>
        await Assert.That(PropertyCheck.Holds(_waves, static input =>
        {
            var (count, mult, offset, oscillations, phase) = input;
            var angles = Generate.SampleWave(count, 1, 0, oscillations, phase, static angle => angle);
            var actual = Generate.SampleWave(count, mult, offset, oscillations, phase, Math.Cos);
            for (var i = 0; i < count; i++)
            {
                if (actual[i].CompareTo((Math.Cos(angles[i]) * mult) + offset) != 0)
                {
                    return false;
                }
            }

            return actual.Length == count && angles[0].CompareTo(phase * Turn) == 0;
        })).IsGreaterThan(0);

    /// <summary>Checks generated data has the asked length and stays in range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomData_HasTheAskedShape()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[1, LimitsAndControlCases.Maximum],
            Gen.Int[-LimitsAndControlCases.Maximum, LimitsAndControlCases.Maximum],
            Gen.Int[1, LimitsAndControlCases.Maximum],
            Drawn.Of),
            static input =>
        {
            var (count, low, width) = input;

            var values = Generate.RandomSample(count, low, low + width);
            var still = Generate.Sin(count);
            Generate.AddNoiseInPlace(still, 0);
            _ = Generate.RandomLine();
            var spread = Generate.RandomNormalNumber(low, 0);
            return values.Length == count && Array.TrueForAll(values, value => value >= low && value <= low + width)
                && still.AsSpan().SequenceEqual(Generate.Sin(count)) && Exactly.Same(spread, low);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks contour levels, range values and minor ticks stay within their limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeneratedLists_StayWithinTheirLimits()
    {
        var network = new TriangulatedIrregularNetwork([new(0, 0, 0), new(1, 0, 1), new(0, 1, 1)]);
        var checks = PropertyCheck.Holds(Gen.Select(MemoryLimitCases.Size, Gen.Int[1, Exponents], Drawn.Of), input =>
        {
            var (spacing, power) = input;
            var far = Math.Pow(MemoryLimitCases.Ten, power);
            double[] majors = [0, 1 / far, 1];
            var decades = MemoryLimitCases.Count(new LogDecadeMinorTickGenerator().GetMinorTicks(majors, new(0, far)));
            var minors = MemoryLimitCases.Count(new LogMinorTickGenerator().GetMinorTicks(majors, new(0, 1)));
            return decades <= MemoryLimitCases.SampleDefaults.MaximumMinorTicks
                && minors <= MemoryLimitCases.SampleDefaults.MaximumMinorTicks
                && WithinLimit(() => network.GetZsByInterval(spacing).Length, MemoryLimitCases.SampleDefaults.MaximumContourLevels)
                && (power is >= SlowFrom and <= SlowTo || WithinLimit(() => Generate.Range(0, far).Length, MemoryLimitCases.SampleDefaults.MaximumRangeValues));
        });
        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(() => network.GetZsByInterval(FineSpacing)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Generate.Range(0, Outlier)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks values are drawn in turn from the state given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Draw_CallsOncePerValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, SharedReadRulesCases.Largest], Gen.Int, Drawn.Of), static input =>
        {
            var (count, state) = input;
            var values = Generate.Draw(count, state, static held => held);
            return values.Length == count && Array.TrueForAll(values, value => value == state);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => Generate.Draw(-1, 0, static held => held)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks the data makers give as many values as asked for, inside their bounds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataMakers_GiveWhatIsAskedFor()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SharedUtilityMemberCases.Most], Gen.Int[1, SharedUtilityMemberCases.Most], Drawn.Of), static input =>
        {
            var (count, bound) = input;
            var start = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var days = Generate.Consecutive(count, start, TimeSpan.FromDays(1));
            DateTimeOffset offsetStart = new(start);
            var offsets = Generate.Consecutive(count, offsetStart, TimeSpan.FromDays(1));
            var normal = Generate.RandomNormal(count, bound, 0);
            var whole = Generate.RandomInteger(bound);
            var sine = Generate.AddSinInPlace(new double[count], 0, bound);
            var letter = Generate.RandomChar();
            var limits = new AxisLimits(0, bound, 0, bound);
            var point = Generate.RandomCoordinates((double)bound, bound);
            var placed = Generate.RandomLocation(limits);
            var price = Generate.RandomOHLC();
            var ok = days.Length == count && offsets.Length == count && days[^1] == start.AddDays(count - 1) && offsets[^1].UtcDateTime == days[^1]
                && normal.Length == count && sine.Length == count
                && whole >= 0 && whole < bound && letter is >= 'A' and <= 'Z'
                && point.X >= 0 && point.X <= bound && placed.X >= 0 && placed.X <= bound
                && price.High >= price.Low && Generate.RandomData is not null && Generate.Financial is not null && Generate.RandomWalker is not null;
            for (var index = 0; index < count; index++)
            {
                ok &= Math.Abs(normal[index] - bound) < SharedUtilityMemberCases.Tolerance && Math.Abs(sine[index] - bound) < SharedUtilityMemberCases.Tolerance;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the value of a ramp from -1 to 1 that rises along both directions.</summary>
    /// <param name="place">The row and column.</param>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns>The value.</returns>
    private static double GetRamp(Drawn<int, int> place, int rows, int columns) => ((double)place.First / rows) + ((double)place.Second / columns) - 1;

    /// <summary>Gets the value of a wave picture with a height of 1.</summary>
    /// <param name="place">The row and column.</param>
    /// <returns>The value.</returns>
    private static double GetWave(Drawn<int, int> place) => Math.Sin(place.Second * WavePeriod) + Math.Cos(place.First * WavePeriod);

    /// <summary>Checks the high and low prices surround the open and close.</summary>
    /// <param name="price">The prices.</param>
    /// <returns>Whether they do.</returns>
    private static bool HoldsTogether(OHLC price) => price.High >= Math.Max(price.Open, price.Close) && price.Low <= Math.Min(price.Open, price.Close);

    /// <summary>Checks values lie on a line.</summary>
    /// <param name="values">The values.</param>
    /// <param name="count">The number wanted.</param>
    /// <param name="first">The first value.</param>
    /// <param name="step">The step.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsLine(double[] values, int count, double first, double step) => values.Length == count && Matches(count, i => values[i], i => first + (i * step));

    /// <summary>Compares values by position, allowing for rounding.</summary>
    /// <param name="count">The number of values.</param>
    /// <param name="actual">Gets a value found.</param>
    /// <param name="expected">Gets the value wanted.</param>
    /// <returns>Whether they all match.</returns>
    private static bool Matches(int count, Func<int, double> actual, Func<int, double> expected)
    {
        for (var i = 0; i < count; i++)
        {
            if (!(Math.Abs(actual(i) - expected(i)) <= Tolerance * Math.Max(1, Math.Abs(expected(i)))))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks the number of values and their limits.</summary>
    /// <param name="values">The values.</param>
    /// <param name="count">The number wanted.</param>
    /// <param name="low">The lowest allowed.</param>
    /// <param name="high">The highest allowed.</param>
    /// <returns>Whether every value is a number inside the limits.</returns>
    private static bool IsInside(double[] values, int count, double low, double high) =>
        values.Length == count && Array.TrueForAll(values, value => value >= low - Tolerance && value <= high + Tolerance);

    /// <summary>Checks the steps between values.</summary>
    /// <param name="values">The values.</param>
    /// <param name="count">The number wanted.</param>
    /// <param name="low">The smallest step allowed.</param>
    /// <param name="high">The largest step allowed.</param>
    /// <returns>Whether every step is inside the limits.</returns>
    private static bool HasSteps(double[] values, int count, double low, double high)
    {
        var steps = new double[Math.Max(0, count - 1)];
        for (var i = 0; i < steps.Length; i++)
        {
            steps[i] = values[i + 1] - values[i];
        }

        return values.Length == count && IsInside(steps, steps.Length, low, high);
    }

    /// <summary>Checks two lists of numbers are the same.</summary>
    /// <param name="first">The first list.</param>
    /// <param name="second">The second list.</param>
    /// <returns>Whether they are.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool AreSame(double[] first, double[] second) => first.AsSpan().SequenceEqual(second);

    /// <summary>Checks two lists of dates go up from a start by the same step.</summary>
    /// <param name="dates">The dates.</param>
    /// <param name="offsets">The dates with an offset.</param>
    /// <param name="start">The first date.</param>
    /// <param name="step">The step.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsEven(DateTime[] dates, DateTimeOffset[] offsets, DateTime start, TimeSpan step)
    {
        var isEven = dates.Length == offsets.Length;
        for (var i = 0; i < dates.Length; i++)
        {
            var expected = start + TimeSpan.FromTicks(step.Ticks * i);
            isEven &= dates[i] == expected && offsets[i].DateTime == expected;
        }

        return isEven;
    }

    /// <summary>Checks the size of a grid.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="rows">The rows wanted.</param>
    /// <param name="columns">The columns wanted.</param>
    /// <returns>Whether it matches.</returns>
    private static bool HasShape(RectangularGrid<double> grid, int rows, int columns) => grid.GetLength(0) == rows && grid.GetLength(1) == columns;

    /// <summary>Checks a sample vector matches the formula at its place.</summary>
    /// <param name="vector">The vector.</param>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns>Whether it does.</returns>
    private static bool IsSampleVector(RootedCoordinateVector vector, int rows, int columns)
    {
        const double SinglePrecision = 1e-6;
        var sinX = Math.Sin(vector.Point.X / columns * Math.PI);
        var sinY = Math.Sin(vector.Point.Y / rows * Math.PI);
        return Math.Abs(vector.Vector.X - (sinX + sinY)) < SinglePrecision && Math.Abs(vector.Vector.Y - (sinX - sinY)) < SinglePrecision;
    }
}
