// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="BoundedQueue"/>.</summary>
public sealed class BoundedQueueTests
{
    /// <summary>Checks the oldest item makes room for a new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Enqueue_DropsTheOldest()
    {
        var queue = new Queue<string>();
        queue.Enqueue("first");
        queue.Enqueue("second");

        BoundedQueue.Enqueue(queue, "third", queue.Count);

        await Assert.That(string.Join(' ', queue)).IsEqualTo("second third");
    }
}
