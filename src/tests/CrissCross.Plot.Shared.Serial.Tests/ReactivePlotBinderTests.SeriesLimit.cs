// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks that a binding draws no more series than its limit, whatever names a source sends.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>The most updates published in one run.</summary>
    private const int MostUpdatesForReactivePlotBinderSeriesLimit = 40;

    /// <summary>The number of different series names, more than the largest limit tried.</summary>
    private const int Names = 16;

    /// <summary>The largest series limit tried in the random runs.</summary>
    private const int LargestLimit = 6;

    /// <summary>How many times more often an update is valid than not.</summary>
    private const int SixValid = 6;

    /// <summary>Verifies the series drawn, the updates applied and the errors reported agree with a plain model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyNames_DrawNoMoreThanTheLimit()
    {
        var original = ReactivePlotBindingOptions.Default;
        try
        {
            Gen.Select(
                Gen.Select(
                    Gen.Int[0, Names - 1],
                    Weighted.Choose(Weighted.Of(SixValid, Gen.Const(true)), Weighted.Of(1, Gen.Const(false))),
                    static (name, isValid) => new NameAndIsValid(name, isValid)).Array[0, MostUpdatesForReactivePlotBinderSeriesLimit],
                Gen.Int[-1, LargestLimit],
                Gen.Enum<ReactivePlotErrorMode>(),
                Gen.Bool,
                static (sent, limit, mode, asDefault) => new BindingRun(sent, limit, mode, asDefault)).Sample(FollowsModel, threads: 1);
        }
        finally
        {
            ReactivePlotBindingOptions.Default = original;
        }

        await Task.CompletedTask;
    }

    /// <summary>Sends updates through a binding and through a plain model, and compares them.</summary>
    /// <param name="run">The updates and the options to send them with.</param>
    /// <returns>Whether the binding behaved as the model does.</returns>
    private static bool FollowsModel(BindingRun run)
    {
        var (sent, limit, mode, asDefault) = run;
        List<string> applied = [];
        var factory = new RecordingFactory(applied);
        var errors = 0;
        using var updates = new Signal<ReactivePlotUpdate>();
        ReactivePlotBindingOptions options = new() { MaxSeriesCount = limit, ErrorMode = mode, UiScheduler = ImmediateScheduler.Instance };
        ReactivePlotBindingOptions.Default = asDefault ? options : new();
        var source = ReactivePlotSource.FromUpdates(new("source", 0), PlotType.Signal, updates);
        using var connection = new ReactivePlotBinder(factory).Bind([source], asDefault ? null : options);
        using var subscription = connection.Errors.Subscribe(_ => errors++);
        var model = new Model(limit, mode);
        foreach (var (name, isValid) in sent)
        {
            updates.OnNext(Point(name, isValid));
            model.Receive(name.ToString(CultureInfo.InvariantCulture), isValid);
        }

        return factory.Created <= Math.Max(0, limit)
            && factory.Created == model.Drawn.Count
            && applied.SequenceEqual(model.Applied)
            && errors == model.Errors;
    }

    /// <summary>A plain account of what a limited binding does.</summary>
    /// <param name="limit">The series limit.</param>
    /// <param name="mode">The error mode.</param>
    private sealed class Model(int limit, ReactivePlotErrorMode mode)
    {
        /// <summary>The series that no longer accept updates.</summary>
        private readonly HashSet<string> _stopped = [with(StringComparer.Ordinal)];

        /// <summary>Gets the series drawn.</summary>
        public HashSet<string> Drawn { get; } = [with(StringComparer.Ordinal)];

        /// <summary>Gets the series name of each applied update.</summary>
        public List<string> Applied { get; } = [];

        /// <summary>Gets the number of errors reported.</summary>
        public int Errors { get; private set; }

        /// <summary>Receives one update.</summary>
        /// <param name="name">The series name.</param>
        /// <param name="isValid">Whether the update holds a point.</param>
        public void Receive(string name, bool isValid)
        {
            if (_stopped.Contains(name))
            {
                return;
            }

            var isDrawn = Drawn.Contains(name);
            if (isValid && (isDrawn || Drawn.Count < limit))
            {
                _ = Drawn.Add(name);
                Applied.Add(name);
                return;
            }

            if (mode == ReactivePlotErrorMode.IgnoreInvalidUpdates)
            {
                return;
            }

            Errors++;
            if (mode != ReactivePlotErrorMode.SurfaceAndStopSeries || (!isDrawn && _stopped.Count >= limit))
            {
                return;
            }

            _ = _stopped.Add(name);
        }
    }
}
