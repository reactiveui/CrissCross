// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Configuration;
#else
using CrissCross.WPF.UI.Configuration;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Member properties of <c>Trigger</c>.</summary>
public sealed class TriggerPropertyTests
{
    /// <summary>The event name is kept, and unsubscribing releases a subscription once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unsubscribe_ReleasesTheSubscriptionOnce() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Int[1, 4], Drawn.Of).Sample(static (name, calls) =>
        {
            var released = 0;
            Trigger trigger = new(name, (_, _) => new Subscription(() => released++));
            object target = new();
            trigger.Unsubscribe(target);
            trigger.Subscribe(target, static () => { });
            for (var i = 0; i < calls; i++)
            {
                trigger.Unsubscribe(target);
            }

            return trigger.EventName == name && released == 1;
        })).ThrowsNothing();

    /// <summary>A subscription that runs an action when it is released.</summary>
    /// <param name="release">The action.</param>
    private sealed class Subscription(Action release) : IDisposable
    {
        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => release();
    }
}
