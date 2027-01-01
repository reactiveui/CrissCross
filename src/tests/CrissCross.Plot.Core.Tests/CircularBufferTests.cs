// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Collections;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="CircularBuffer{T}"/>.</summary>
public sealed class CircularBufferTests
{
    /// <summary>Checks the debugger shows the items the buffer still holds, oldest first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DebugView_ShowsTheHeldItemsInOrder()
    {
        const int Room = 2;
        CircularBuffer<string> buffer = new(Room) { "first", "second", "third" };

        CircularBuffer<string>.CircularBufferDebugView view = new(buffer);

        await Assert.That(view.Items).IsEquivalentTo(["second", "third"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }
}
