// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the value that holds a subscription made after its owner.</summary>
public sealed class SubscriptionStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 10;

    /// <summary>Checks the value holds the latest subscription and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool.Array[0, MaximumSteps], static changes =>
        {
            SubscriptionState state = default;
            IDisposable? held = null;
            foreach (var change in changes)
            {
                var earlier = state;
                var next = change ? new CompositeDisposable() : null;
                state = state with { Subscription = next };
                if (!ReferenceEquals(earlier.Subscription, held) || !ReferenceEquals(state.Subscription, next))
                {
                    return false;
                }

                held = next;
            }

            return state == new SubscriptionState(held);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
