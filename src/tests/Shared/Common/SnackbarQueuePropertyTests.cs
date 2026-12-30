// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="SnackbarQueue"/>.</summary>
public sealed class SnackbarQueuePropertyTests
{
    /// <summary>The most snackbars waiting.</summary>
    private const int MostWaiting = 8;

    /// <summary>One snackbar is taken at a time: the next one first, the rest in the order they arrived.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TakeNext_KeepsTheOrder() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int[0, MostWaiting], Drawn.Of).Sample(static (hasNext, count) =>
        {
            var waiting = new Queue<string>();
            for (var i = 0; i < count; i++)
            {
                waiting.Enqueue(i.ToString(CultureInfo.InvariantCulture));
            }

            var taken = SnackbarQueue.TakeNext(hasNext ? "next" : null, waiting);
            if (hasNext)
            {
                return taken == "next" && waiting.Count == count;
            }

            return count == 0 ? taken is null : taken == "0" && waiting.Count == count - 1;
        })).ThrowsNothing();

    /// <summary>A display that has already ended is not held, however long its timeout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HoldAsync_ReturnsAtOnceForAnEndedDisplay() =>
        await Assert.That(static () => Gen.Int[0, int.MaxValue].SampleAsync(static async milliseconds =>
        {
            var hold = SnackbarQueue.HoldAsync(TimeSpan.FromMilliseconds(milliseconds), new(true));
            await hold;
            return hold.IsCompletedSuccessfully;
        })).ThrowsNothing();
}
