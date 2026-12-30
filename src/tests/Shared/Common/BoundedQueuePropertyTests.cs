// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="BoundedQueue"/>.</summary>
public sealed class BoundedQueuePropertyTests
{
    /// <summary>The largest limit of a sample.</summary>
    private const int LargestLimit = 8;

    /// <summary>Checks the queue holds the newest items in order, up to the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Queue_HoldsTheNewestItems() =>
        await Assert.That(static () => Gen.Select(Gen.Int.Array, Gen.Int[1, LargestLimit], Drawn.Of).Sample(static (items, limit) =>
        {
            var queue = new Queue<int>();
            foreach (var item in items)
            {
                BoundedQueue.Enqueue(queue, item, limit);
            }

            return queue.ToArray().AsSpan().SequenceEqual(items.AsSpan(Math.Max(0, items.Length - limit)));
        })).ThrowsNothing();
}
