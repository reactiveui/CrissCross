// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks event signals.</summary>
public sealed class EventSignalPropertyTests
{
    /// <summary>The largest number of operations in a sequence.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks subscribers receive exactly the events raised while they are subscribed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventSignal_DeliversWhileSubscribed()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Int[0, 2].Array[0, MaximumSteps], static steps =>
        {
            var source = new Source();
            var signal = EventSignal.From<EventArgs>(handler => source.Raised += handler, handler => source.Raised -= handler);
            var subscriptions = new List<IDisposable>();
            var received = 0;
            var expected = 0;
            var live = 0;
            foreach (var step in steps)
            {
                if (step == 0)
                {
                    subscriptions.Add(signal.Subscribe(_ => received++));
                    live++;
                }
                else if (step == 1 && subscriptions.Count > 0)
                {
                    subscriptions[0].Dispose();
                    subscriptions[0].Dispose();
                    subscriptions.RemoveAt(0);
                    live--;
                }
                else
                {
                    source.Raise();
                    expected += live;
                }
            }

            return received == expected && source.Count == live;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every delegate of both overloads is required.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullDelegates_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static unused =>
        {
            Func<EventHandler<EventArgs>, EventHandler<EventArgs>> factory = static handler => handler;
            Action<EventHandler<EventArgs>> ignore = static _ => { };
            return Nulls.Rejected(() => _ = EventSignal.From<EventHandler<EventArgs>, EventArgs>(null!, ignore, ignore), Nulls.HandlerFactory)
                && Nulls.Rejected(() => _ = EventSignal.From(factory, null!, ignore), Nulls.AddHandler)
                && Nulls.Rejected(() => _ = EventSignal.From(factory, ignore, null!), Nulls.RemoveHandler)
                && Nulls.Rejected(() => _ = EventSignal.From(null!, ignore), Nulls.AddHandler)
                && Nulls.Rejected(() => _ = EventSignal.From(ignore, null!), Nulls.RemoveHandler);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a custom handler type sees each raise until the subscription is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomHandler_ForwardsUntilDisposed()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 3], Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (before, after) = input;
            Action<object?, EventArgs>? raised = null;
            var received = 0;
            var events = EventSignal.From<Action<object?, EventArgs>, EventArgs>(
                static handler => (sender, args) => handler(sender, args),
                handler => raised += handler,
                handler => raised -= handler);
            var subscription = events.Subscribe(_ => received++);
            for (var index = 0; index < before; index++)
            {
                raised?.Invoke(null, EventArgs.Empty);
            }

            subscription.Dispose();
            for (var index = 0; index < after; index++)
            {
                raised?.Invoke(null, EventArgs.Empty);
            }

            return received == before && raised is null;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>An object with one event.</summary>
    private sealed class Source
    {
        /// <summary>The event.</summary>
        public event EventHandler<EventArgs>? Raised;

        /// <summary>Gets the number of handlers.</summary>
        public int Count => Raised?.GetInvocationList().Length ?? 0;

        /// <summary>Raises <see cref="Raised"/>.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Raise() => Raised?.Invoke(this, EventArgs.Empty);
    }
}
