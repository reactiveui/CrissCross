// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the streamer series over generated input.</summary>
public sealed class StreamerUIPropertyTests
{
    /// <summary>The series color.</summary>
    private const string Color = "Red";

    /// <summary>The longest batch, which can be longer than the buffer.</summary>
    private const int LongestBatch = 20;

    /// <summary>The number of constructor flags generated.</summary>
    private const int FlagCount = 3;

    /// <summary>Batches with how many positions to leave out and whether the series is paused.</summary>
    private static readonly Gen<StreamerUIPropertyTestsObservation> Batch = Gen.Select(
        Gen.OneOf(Gen.Const((string?)string.Empty), ChartGen.Name.Select(static name => (string?)name)),
        Gen.Int[-100, 100].Select(static value => (double)value).Array[0, LongestBatch],
        Gen.OneOf(0, 0, 0, 1),
        Gen.OneOf(false, false, false, true),
        static (first, second, third, fourth) => new StreamerUIPropertyTestsObservation(first, second, third, fourth));

    /// <summary>The last argument that a constructor is given after the plot, stream and sizes.</summary>
    private enum Last
    {
        /// <summary>The color.</summary>
        Color = 0,

        /// <summary>Automatic scaling.</summary>
        AutoScale = 1,

        /// <summary>An options object.</summary>
        Options = 2,
    }

    /// <summary>Checks every constructor keeps the newest values in a buffer of the asked length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheNewestValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(
                Gen.Enum<Last>(),
                Gen.Bool.Array[FlagCount],
                Gen.Int[1, ChartGen.Longest],
                Gen.Int[1, ChartGen.Longest],
                Gen.Int[1, ChartGen.Longest],
                Batch.Array[1, ChartGen.Longest],
                Drawn.Of),
            static input =>
            {
                var (last, flags, rate, samples, capacity, batches) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                var count = (uint)samples;
                StreamerUIOptions options = new() { AutoScale = flags[0], ManualScale = flags[1], FixedPoints = flags[^1] };
                using var line = last switch
                {
                    Last.Color => new StreamerUI(control, data, rate, count, capacity, Color),
                    Last.AutoScale => new StreamerUI(control, data, rate, count, capacity, Color, flags[0]),
                    _ => new StreamerUI(control, data, rate, count, capacity, Color, options),
                };
                return ReferenceEquals(line.Plot, control)
                    && line.AutoScale == (last == Last.Color || flags[0])
                    && line.ManualScale == (last == Last.Options && flags[1])
                    && line.UseFixedNumberOfPoints == (last == Last.Options && flags[^1])
                    && line.PlotLine!.Period.CompareTo((double)rate / samples) == 0
                    && Follows(line, data, batches, capacity);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a new streamer filled by a second stream starts empty and holds that stream's values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateStreamer_UpdateStreamerFixedPoints_StartAgain()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[1, ChartGen.Longest], Batch.Array[1, 5], Drawn.Of),
            static input =>
            {
                var (capacity, batches) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var second = new Signal<PlotSeriesPoints>();
                using var line = new StreamerUI(control, data, 1, 1, capacity, Color);
                var old = line.PlotLine;
                line.CreateStreamer(Color);
                line.UpdateStreamerFixedPoints(second);
                var isNew = !ReferenceEquals(line.PlotLine, old) && Follows(line, second, batches, capacity);
                var other = new PlotControl();
                line.Plot = other;
                line.PlotLine = old;
                return isNew && ReferenceEquals(line.Plot, other) && ReferenceEquals(line.PlotLine, old);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a zero sample count is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_ZeroSampleCount_Throws()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, ChartGen.Longest],
            static capacity =>
            {
                try
                {
                    using var data = new Signal<PlotSeriesPoints>();
                    using var line = new StreamerUI(new PlotControl(), data, 1, 0, capacity, Color);
                    return false;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return true;
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a negative point count is refused before the plot changes, and zero or more sets the buffer length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_PointCount_MustNotBeNegative()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.OneOf(Gen.Int[int.MinValue, -1], Gen.Const(0), Gen.Int[1, ChartGen.Longest]), Batch.Array[1, 5], Drawn.Of),
            static input =>
            {
                var (capacity, batches) = input;
                var control = new PlotControl();
                var before = control.Plot.PlottableList.Count;
                using var data = new Signal<PlotSeriesPoints>();
                try
                {
                    using var line = new StreamerUI(control, data, 1, 1, capacity, Color);
                    return capacity >= 0 && Follows(line, data, batches, capacity);
                }
                catch (ArgumentOutOfRangeException error)
                {
                    return capacity < 0 && error.ParamName == "plottedPointCount" && control.Plot.PlottableList.Count == before;
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Sends batches and compares the circular buffer with a plain list after each one.</summary>
    /// <param name="line">The series.</param>
    /// <param name="data">The stream that feeds it.</param>
    /// <param name="batches">The batches.</param>
    /// <param name="capacity">The buffer length.</param>
    /// <returns>True if every batch leaves the expected values.</returns>
    private static bool Follows(StreamerUI line, Signal<PlotSeriesPoints> data, StreamerUIPropertyTestsObservation[] batches, int capacity)
    {
        var expected = new List<double>(new double[capacity]);
        foreach (var (name, values, missing, isPaused) in batches)
        {
            var positions = ChartGen.Positions(Math.Max(0, values.Length - missing));
            line.ChartSettings.IsPaused = isPaused;
            data.OnNext(new(name, positions, values, 0));
            if (!string.IsNullOrEmpty(name) && positions.Length > 0 && positions.Length == values.Length && !isPaused)
            {
                expected.AddRange(values);
                expected.RemoveRange(0, expected.Count - capacity);
            }

            var source = line.PlotLine!.Data;
            if (source.Length != capacity)
            {
                return false;
            }

            // The oldest value sits where the next one will be written.
            for (var i = 0; i < capacity; i++)
            {
                if (source.Data[(source.NextIndex + i) % capacity].CompareTo(expected[i]) != 0)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
