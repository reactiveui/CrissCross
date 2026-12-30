// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the scope that keeps a plot still.</summary>
public sealed class PlotSyncScopeTests
{
    /// <summary>How long a thread that should be kept out is watched, in milliseconds.</summary>
    private const int Watched = 200;

    /// <summary>How long a thread that should get in is given, in seconds.</summary>
    private const int Patience = 30;

    /// <summary>Checks another thread gets in only once the scope is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scope_KeepsOtherThreadsOutUntilDisposed()
    {
        using Plot plot = new();
        Thread other = new(() => EnterAndLeave(plot)) { IsBackground = true };
        bool gotInEarly;
        bool isHeld;
        using (plot.EnterSync())
        {
            other.Start();
            gotInEarly = other.Join(TimeSpan.FromMilliseconds(Watched));
            isHeld = plot.IsSyncEntered;
        }

        var gotInAfter = other.Join(TimeSpan.FromSeconds(Patience));

        await Assert.That(gotInEarly).IsFalse();
        await Assert.That(isHeld).IsTrue();
        await Assert.That(gotInAfter).IsTrue();
        await Assert.That(plot.IsSyncEntered).IsFalse();
    }

    /// <summary>Waits for a plot and lets it go.</summary>
    /// <param name="plot">The plot.</param>
    private static void EnterAndLeave(Plot plot)
    {
        using var scope = plot.EnterSync();
        _ = plot.IsSyncEntered;
    }
}
