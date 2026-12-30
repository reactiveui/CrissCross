// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the accessor of a tracked event.</summary>
public sealed class TrackedEventAccessorPropertyTests
{
    /// <summary>The largest number of subscriptions to make.</summary>
    private const int MaximumHandlers = 5;

    /// <summary>Checks the record keeps its name and hands each object and action to its delegate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accessor_SubscribesAndUnsubscribes()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.RequiredText, Gen.Int[0, MaximumHandlers], Drawn.Of), static input =>
        {
            var (name, count) = input;
            var actions = new List<Action>();
            var tracked = new TrackedEventAccessor(
                name,
                (_, action) =>
                {
                    actions.Add(action);
                    return Disposable.Create(Drawn.Of(actions, action), static state => state.First.Remove(state.Second));
                });
            var raised = 0;
            var subscriptions = new IDisposable[count];
            for (var index = 0; index < count; index++)
            {
                subscriptions[index] = tracked.Subscribe(actions, () => raised++);
            }

            foreach (var action in actions)
            {
                action();
            }

            foreach (var subscription in subscriptions)
            {
                subscription.Dispose();
            }

            return tracked.Name == name && raised == count && actions.Count == 0;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the record compares, copies, prints and deconstructs by its parts, which may be missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_BehavesByValue()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.RequiredText, Generators.RequiredText, Drawn.Of), static input =>
        {
            var (name, other) = input;
            var first = new TrackedEventAccessor(name, static (_, _) => Disposable.Empty);
            var same = first with { };
            var renamed = first with { Name = other };
            var (deconstructedName, subscribe) = first;
            var empty = new TrackedEventAccessor(null!, null!);
            return first == same
                && first.Equals((object)same)
                && first.Equals(same)
                && (first != renamed) == (name != other)
                && first.GetHashCode() == same.GetHashCode()
                && (first == renamed) == (name == other)
                && first.ToString().StartsWith(nameof(TrackedEventAccessor), StringComparison.Ordinal)
                && deconstructedName == name
                && subscribe == first.Subscribe
                && empty is { Name: null, Subscribe: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
