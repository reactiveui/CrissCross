// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how many binding errors are kept, and that the limit can be set.</summary>
public sealed partial class ReactivePlotConnectionTests
{
    /// <summary>The errors kept unless an app says otherwise.</summary>
    private const int Kept = 100;

    /// <summary>The most errors sent in one run.</summary>
    private const int MostErrors = 300;

    /// <summary>Gets options that report every invalid update on the calling thread.</summary>
    /// <returns>The options.</returns>
    private static ReactivePlotBindingOptions Continuing() =>
        new() { ErrorMode = ReactivePlotErrorMode.SurfaceAndContinueWithRetry, UiScheduler = ImmediateScheduler.Instance };

    /// <summary>Binds one source, sends it invalid updates and reads the errors a late subscriber receives.</summary>
    /// <param name="options">The options, or <see langword="null"/> to use the default.</param>
    /// <param name="count">The number of invalid updates.</param>
    /// <returns>The errors received.</returns>
    private static List<Exception> Replayed(ReactivePlotBindingOptions? options, int count)
    {
        using var updates = new Signal<ReactivePlotUpdate>();
        var source = ReactivePlotSource.FromUpdates(new("source", 0), PlotType.Signal, updates);
        using var connection = new ReactivePlotBinder(new Factory()).Bind([source], options);
        for (var i = 0; i < count; i++)
        {
            updates.OnNext(new(
                new(i.ToString(CultureInfo.InvariantCulture), 0),
                PlotType.Signal,
                ReactivePlotUpdateKind.Append,
                [],
                [],
                PlotXAxisKind.Numeric,
                0));
        }

        List<Exception> errors = [];
        using var subscription = connection.Errors.Subscribe(errors.Add);
        return errors;
    }

    /// <summary>Checks the errors are the newest, in order.</summary>
    /// <param name="errors">The errors received.</param>
    /// <param name="count">The number of errors raised.</param>
    /// <param name="limit">The most that are kept.</param>
    /// <returns>Whether they are.</returns>
    private static bool KeepsTheNewest(List<Exception> errors, int count, int limit)
    {
        var first = Math.Max(0, count - limit);
        if (errors.Count != count - first)
        {
            return false;
        }

        for (var i = 0; i < errors.Count; i++)
        {
            if (!errors[i].Message.Contains($"'{(first + i).ToString(CultureInfo.InvariantCulture)}'", StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Creates no series, since every update in these tests is rejected.</summary>
    private sealed class Factory : IReactivePlotAdapterFactory
    {
        /// <inheritdoc/>
        public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) => throw new NotSupportedException();
    }
}
