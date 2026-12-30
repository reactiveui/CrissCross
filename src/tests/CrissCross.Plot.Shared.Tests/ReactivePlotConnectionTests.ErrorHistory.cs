// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how many binding errors are kept, and that the limit can be set.</summary>
public sealed partial class ReactivePlotConnectionTests
{
    /// <summary>Verifies a source that keeps failing leaves only the newest hundred errors unless another limit is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManyFailures_KeepOnlyTheNewestHundred()
    {
        const int ManyErrors = 5000;

        var errors = Replayed(Continuing(), ManyErrors);

        await Assert.That(errors.Count).IsEqualTo(Kept);
        await Assert.That(KeepsTheNewest(errors, ManyErrors, Kept)).IsTrue();
    }

    /// <summary>Verifies the batch window a chart starts with is that of the options, and zero without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BatchWindowMilliseconds_FollowsTheWindow()
    {
        Gen.Int[0, MostErrors].Nullable().Sample(static milliseconds =>
        {
            var options = new ReactivePlotBindingOptions { BatchWindow = milliseconds is { } value ? TimeSpan.FromMilliseconds(value) : null };
            return Math.Abs(options.BatchWindowMilliseconds - (milliseconds ?? 0)) < 1;
        });

        await Task.CompletedTask;
    }
}
