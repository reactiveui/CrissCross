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
        var subscription = new EventSignal.EventSubscription<EventHandler<EventArgs>, EventArgs>(new ListObserver(), _ => removals++);

        subscription.Dispose();
        subscription.Dispose();

        await Assert.That(removals).IsEqualTo(1);
    }

    /// <summary>Checks an event subscription passes the arguments on, and removes the handler it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventSubscription_ForwardsArgumentsAndRemovesTheAddedHandler()
    {
        var observer = new ListObserver();
        EventHandler<EventArgs>? removed = null;
        var subscription = new EventSignal.EventSubscription<EventHandler<EventArgs>, EventArgs>(observer, handler => removed = handler);
        EventHandler<EventArgs> added = subscription.OnEvent;
        subscription.Handler = added;

        added(null, EventArgs.Empty);
        subscription.Dispose();

        await Assert.That(observer.Seen).Count().IsEqualTo(1);
        await Assert.That(ReferenceEquals(observer.Seen[0], EventArgs.Empty)).IsTrue();
        await Assert.That(ReferenceEquals(removed, added)).IsTrue();
    }

    /// <summary>Keeps every value it is sent.</summary>
    private sealed class ListObserver : IObserver<EventArgs>
    {
        /// <summary>Gets the values sent, in order.</summary>
        internal List<EventArgs> Seen { get; } = [];

        /// <inheritdoc/>
        public void OnCompleted()
        {
        }

        /// <inheritdoc/>
        public void OnError(Exception error)
        {
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnNext(EventArgs value) => Seen.Add(value);
    }
}
