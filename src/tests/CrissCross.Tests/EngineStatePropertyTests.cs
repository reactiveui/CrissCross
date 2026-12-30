// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the value that holds what changes in a navigation engine.</summary>
public sealed class EngineStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 40;

    /// <summary>The number of values a change can touch.</summary>
    private const int Members = 4;

    /// <summary>The number that picks a change of the subscription.</summary>
    private const int SubscriptionMember = 2;

    /// <summary>Checks each change sets one value and leaves the others, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        var steps = Gen.Select(Gen.Int[0, Members - 1], Gen.Bool, Drawn.Of).Array[0, MaximumSteps];
        var checkedInputs = PropertyCheck.Holds(steps, static changes =>
        {
            using var viewModel = new RecordingViewModel("state");
            using var view = new RecordingView();
            using var subscription = new CompositeDisposable();
            var entry = new RoutedNavigationEngine.Entry(viewModel, view);
            RoutedNavigationEngine.EngineState state = default;
            RoutedNavigationEngine.Entry? current = null;
            IRxObject? requested = null;
            IDisposable? held = null;
            var running = false;
            foreach (var (member, set) in changes)
            {
                switch (member)
                {
                    case 0:
                    {
                        current = set ? entry : null;
                        state = state with { Current = current };
                        break;
                    }

                    case 1:
                    {
                        requested = set ? viewModel : null;
                        state = state with { Requested = requested };
                        break;
                    }

                    case SubscriptionMember:
                    {
                        held = set ? subscription : null;
                        state = state with { Subscription = held };
                        break;
                    }

                    default:
                    {
                        running = set;
                        state = state with { IsRunning = running };
                        break;
                    }
                }

                if (!ReferenceEquals(state.Current, current) || !ReferenceEquals(state.Requested, requested)
                    || !ReferenceEquals(state.Subscription, held) || state.IsRunning != running)
                {
                    return false;
                }
            }

            return state == new RoutedNavigationEngine.EngineState(current, requested, held, running);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
