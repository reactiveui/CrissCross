// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="SnackbarQueue"/>.</summary>
public sealed class SnackbarQueueTests
{
    /// <summary>The snackbar asked for next goes ahead of those waiting, and then the oldest waiting one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TakeNext_PrefersTheNextThenTheOldest()
    {
        string[] messages = ["old", "new"];
        var waiting = new Queue<string>(messages);

        await Assert.That(SnackbarQueue.TakeNext("urgent", waiting)).IsEqualTo("urgent");
        await Assert.That(SnackbarQueue.TakeNext(null, waiting)).IsEqualTo("old");
        await Assert.That(SnackbarQueue.TakeNext(null, waiting)).IsEqualTo("new");
        await Assert.That(SnackbarQueue.TakeNext(null, waiting)).IsNull();
    }

    /// <summary>A snackbar is held until its time is up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HoldAsync_EndsAfterTheTimeout() =>
        await Assert.That(static () => SnackbarQueue.HoldAsync(TimeSpan.Zero, CancellationToken.None)).ThrowsNothing();

    /// <summary>Ending the display early ends the wait without an error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HoldAsync_EndsEarlyWithoutAnError()
    {
        using var end = new CancellationTokenSource();
        var held = SnackbarQueue.HoldAsync(Timeout.InfiniteTimeSpan, end.Token);
        var wasHeld = !held.IsCompleted;

        await end.CancelAsync();
        await held;

        await Assert.That(wasHeld).IsTrue();
    }
}
