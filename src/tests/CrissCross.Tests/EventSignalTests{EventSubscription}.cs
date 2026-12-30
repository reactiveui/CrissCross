// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="EventSignal"/> subscriptions.</summary>
public partial class EventSignalTests
{
    /// <summary>Checks an event subscription removes its handler once, however often it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventSubscription_RemovesItsHandlerOnce()
    {
        var removals = 0;
        var subscription = new EventSignal.EventSubscription<EventHandler>(_ => removals++, static (_, _) => { });

        subscription.Dispose();
        subscription.Dispose();

        await Assert.That(removals).IsEqualTo(1);
    }
}
