// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotBindingOptions"/>.</summary>
public sealed class ReactivePlotBindingOptionsPropertyTests
{
    /// <summary>Checks each setting keeps what it is set to, and the shared default can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepWhatTheyAreSetTo()
    {
        var limits = Gen.Select(Gen.Int, Gen.Int, Gen.Int, Gen.Int, Gen.Int, static (size, axes, series, errors, logged) => new GeneratedLimits(size, axes, series, errors, logged));
        var rest = Gen.Select(
            Gen.Int.Nullable(),
            Gen.Int[0, 1000].Nullable(),
            Gen.Enum<ReactivePlotOverflowStrategy>(),
            Gen.Enum<ReactivePlotErrorMode>(),
            static (visible, window, overflow, mode) => new GeneratedChoices(visible, window, overflow, mode));
        var usual = ReactivePlotBindingOptions.Default;
        try
        {
            Gen.Select(limits, rest, Drawn.Of).Sample(
                static (limit, other) =>
                {
                    var window = other.WindowMilliseconds is { } milliseconds ? TimeSpan.FromMilliseconds(milliseconds) : (TimeSpan?)null;
                    var options = new ReactivePlotBindingOptions
                    {
                        SourceScheduler = ImmediateScheduler.Instance,
                        UiScheduler = ImmediateScheduler.Instance,
                        BatchWindow = window,
                        MaxBatchSize = limit.BatchSize,
                        MaxAxisCount = limit.Axes,
                        MaxSeriesCount = limit.Series,
                        MaximumRetainedErrors = limit.Errors,
                        MaximumLoggedPoints = limit.LoggedPoints,
                        MaxVisiblePoints = other.VisiblePoints,
                        OverflowStrategy = other.Overflow,
                        ErrorMode = other.ErrorMode,
                    };
                    ReactivePlotBindingOptions.Default = options;
                    var isShared = ReferenceEquals(ReactivePlotBindingOptions.Default, options);
                    var areLimits = options.MaxBatchSize == limit.BatchSize && options.MaxAxisCount == limit.Axes && options.MaxSeriesCount == limit.Series
                        && options.MaximumRetainedErrors == limit.Errors && options.MaximumLoggedPoints == limit.LoggedPoints;
                    var areSchedulers = options.SourceScheduler == ImmediateScheduler.Instance && options.UiScheduler == ImmediateScheduler.Instance;
                    return isShared && areLimits && areSchedulers && options.BatchWindow == window && options.MaxVisiblePoints == other.VisiblePoints
                        && options.OverflowStrategy == other.Overflow && options.ErrorMode == other.ErrorMode;
                },
                threads: 1);
        }
        finally
        {
            ReactivePlotBindingOptions.Default = usual;
        }

        await Assert.That(static () => ReactivePlotBindingOptions.Default = null!).Throws<ArgumentNullException>();
    }
}
