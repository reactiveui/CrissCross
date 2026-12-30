// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Trigger = CrissCross.Reactive.WinUI.UI.Configuration.Trigger;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Trigger = CrissCross.WinUI.UI.Configuration.Trigger;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Trigger</c> against a model that holds one subscription for each target.</summary>
public sealed class TriggerPropertyTests
{
    /// <summary>The number of targets.</summary>
    private const int Targets = 3;

    /// <summary>The step that unsubscribes.</summary>
    private const int Release = 2;

    /// <summary>The number of kinds of step.</summary>
    private const int Kinds = 4;

    /// <summary>Each target has at most one live subscription: subscribing replaces it, and unsubscribing or disposing releases it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventNameAndSubscribeAndSubscribeDisposableAndUnsubscribe_KeepOneSubscriptionForEachTarget() =>
        await Assert.That(static () => Gen.Select(
                UiValues.Text,
                Gen.Select(Gen.Int[0, Kinds - 1], Gen.Int[0, Targets - 1], static (kind, target) => new KindAndTarget(kind, target)).Array[1, 20],
                static (name, steps) => new NamedSteps(name, steps))
            .Sample(static input => Follows(input.Name, input.Steps))).ThrowsNothing();

    /// <summary>Runs the steps and compares the live subscriptions with the model after each.</summary>
    /// <param name="name">The event name.</param>
    /// <param name="steps">The steps.</param>
    /// <returns>Whether every step agrees.</returns>
    private static bool Follows(string name, KindAndTarget[] steps)
    {
        object[] targets = [new(), new(), new()];
        var live = new int[Targets];
        var trigger = new Trigger(
            name,
            (target, _) =>
            {
                var index = Array.IndexOf(targets, target);
                live[index]++;
                return Scope.Create(new LiveCount(live, index), static held => held.Counts[held.Index]--);
            });
        var model = new int[Targets];
        var handles = new IDisposable?[Targets];
        foreach (var (kind, target) in steps)
        {
            switch (kind)
            {
                case 0:
                {
                    trigger.Subscribe(targets[target], static () => { });
                    model[target] = 1;
                    break;
                }

                case 1:
                {
                    handles[target] = trigger.SubscribeDisposable(targets[target], static () => { });
                    model[target] = 1;
                    break;
                }

                case Release:
                {
                    trigger.Unsubscribe(targets[target]);
                    model[target] = 0;
                    break;
                }

                default:
                {
                    if (handles[target] is { } handle)
                    {
                        handle.Dispose();
                        handles[target] = null;
                        model[target] = 0;
                    }

                    break;
                }
            }

            if (!live.AsSpan().SequenceEqual(model))
            {
                return false;
            }
        }

        return trigger.EventName == name;
    }

    /// <summary>A step on one target.</summary>
    /// <param name="Kind">What is done.</param>
    /// <param name="Target">The target.</param>
    private readonly record struct KindAndTarget(int Kind, int Target);

    /// <summary>The event name and the steps.</summary>
    /// <param name="Name">The event name.</param>
    /// <param name="Steps">The steps.</param>
    private readonly record struct NamedSteps(string Name, KindAndTarget[] Steps);

    /// <summary>The counter that a subscription takes away from.</summary>
    /// <param name="Counts">The counters.</param>
    /// <param name="Index">The counter.</param>
    private readonly record struct LiveCount(int[] Counts, int Index);
}
