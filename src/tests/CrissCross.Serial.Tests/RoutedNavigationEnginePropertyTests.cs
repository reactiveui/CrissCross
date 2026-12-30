// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Drives the navigation engine with random sequences and compares it with a plain list.</summary>
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public sealed partial class RoutedNavigationEnginePropertyTests
{
    /// <summary>The longest sequence.</summary>
    private const int MaximumSteps = 30;

    /// <summary>The operations a host or its platform can perform.</summary>
    private enum Step
    {
        /// <summary>Navigate forward.</summary>
        Forward = 0,

        /// <summary>Navigate forward and clear the history.</summary>
        Reset = 1,

        /// <summary>Navigate forward, but have the current view model refuse.</summary>
        RefusedForward = 2,

        /// <summary>Navigate back.</summary>
        Back = 3,

        /// <summary>Navigate back, but have the current view model refuse.</summary>
        RefusedBack = 4,

        /// <summary>Clear the history.</summary>
        Clear = 5,

        /// <summary>Turn back navigation on or off.</summary>
        ToggleBack = 6,

        /// <summary>Refresh the host.</summary>
        Refresh = 7,

        /// <summary>Record a forward navigation the platform made.</summary>
        PlatformForward = 8,

        /// <summary>Record a back navigation the platform made.</summary>
        PlatformBack = 9,
    }

    /// <summary>Checks the streams publish each arrival and the back state that goes with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streams_PublishEveryArrival()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool.Array[1, MaximumSteps], static forwards =>
        {
            using var host = EngineHost.Create();
            var arrived = new List<INotifiyRoutableViewModel>();
            var expected = new List<INotifiyRoutableViewModel>();
            var backStates = 0;
            using var current = host.Engine.CurrentViewModel.Subscribe(arrived.Add);
            using var back = host.Engine.CanNavigateBackObservable.Subscribe(_ => backStates++);
            for (var index = 0; index < forwards.Length; index++)
            {
                if (forwards[index])
                {
                    host.Engine.Navigate(new RecordingViewModel($"step-{index}"), new RecordingView(), null, resetHistory: false);
                }
                else if (host.Engine.NavigateBack(null) is null)
                {
                    // A refused request publishes the back state but no arrival.
                    backStates--;
                    continue;
                }

                expected.Add((RecordingViewModel)host.Engine.ActiveViewModel!);
            }

            return arrived.SequenceEqual(expected) && backStates == expected.Count;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks an engine completes nothing until it is set up, and each request once however often it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_CompletesEachRequestOnce()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 3], Gen.Int[1, 5], Drawn.Of), static input =>
        {
            var (setups, requests) = input;
            using var host = EngineHost.Create();
            using var engine = new RoutedNavigationEngine(host, host);
            var arrivals = 0;
            using var subscription = engine.CurrentViewModel.Subscribe(_ => arrivals++);
            for (var index = 0; index < setups; index++)
            {
                engine.Setup(observeOnMainThread: false);
            }

            for (var index = 0; index < requests; index++)
            {
                engine.Navigate(new RecordingViewModel("next"), new RecordingView(), null, resetHistory: false);
            }

            var expected = setups > 0 ? requests : 0;
            return arrivals == expected && engine.NavigationStack.Count == expected;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a refused request is still the requested view model, and nothing happens after release.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_IgnoresLaterRequests()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool.Array[1, MaximumSteps], Gen.Bool, Drawn.Of), static input =>
        {
            var (refusals, dispose) = input;
            using var host = EngineHost.Create();
            RecordingViewModel? current = null;
            foreach (var refuse in refusals)
            {
                if (current is not null)
                {
                    current.Cancel = refuse;
                }

                var next = new RecordingViewModel("next");
                host.Engine.Navigate(next, new RecordingView(), null, resetHistory: false);
                if (!ReferenceEquals(host.Engine.RequestedViewModel, next))
                {
                    return false;
                }

                current = (RecordingViewModel)host.Engine.ActiveViewModel!;
                current.Cancel = false;
            }

            var depth = host.NavigationStack.Count;
            if (dispose)
            {
                host.Engine.Dispose();
                host.Engine.Dispose();
            }
            else
            {
                host.Engine.Unregister();
            }

            host.Engine.Navigate(new RecordingViewModel("late"), new RecordingView(), null, resetHistory: false);
            host.Engine.PublishBackState();

            // Released, the engine no longer hears its host's name, so nothing completes.
            return host.NavigationStack.Count == depth
                && !ViewModelRoutedViewHostMixins.TryGetNavigationHost(host.HostName, out _)
                && (!dispose || (host.Engine.ActiveViewModel is null && host.Engine.RequestedViewModel is null));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the history, current view and view model always match a simple list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_MatchesASimpleHistory()
    {
        var steps = Gen.OneOf(Gen.OneOf(Step.Forward, Step.Forward, Step.Back), Gen.Enum<Step>()).Array[1, MaximumSteps];

        var checkedInputs = PropertyCheck.Holds(steps, FollowsModel);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks going back refreshes every other registered host once for each step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GoingBack_RefreshesTheOtherHosts()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Int[1, 4], static entries =>
        {
            using var scope = new SerialNavigationDoubles.HostScope();
            var other = scope.Register(new());
            using var host = EngineHost.Create();
            var models = new List<RecordingViewModel>();
            for (var index = 0; index < entries; index++)
            {
                models.Add(new(host.HostName));
                host.Engine.RecordForward(models[index], new RecordingView());
            }

            var back = 0;
            while (host.NavigateBack(null) is not null)
            {
                back++;
            }

            models.ForEach(static model => model.Dispose());
            _ = ViewModelRoutedViewHostMixins.NavigationHost.Remove(host.HostName);
            return back == entries - 1 && other.Calls.Count == back;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the engine requires its host, its surface and both parts of a recorded entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.RequiredText, static name =>
        {
            using var host = EngineHost.Create();
            using var model = new RecordingViewModel(name);
            using var view = new RecordingView();
            return Nulls.Rejected(() => _ = new RoutedNavigationEngine(null!, host), Nulls.Host)
                && Nulls.Rejected(() => _ = new RoutedNavigationEngine(host, null!), Nulls.Surface)
                && Nulls.Rejected(() => host.Engine.RecordForward(null!, view), Nulls.ViewModel)
                && Nulls.Rejected(() => host.Engine.RecordForward(model, null!), Nulls.View)
                && host.NavigationStack.Count == 0;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Runs one sequence against the engine and the list.</summary>
    /// <param name="steps">The operations.</param>
    /// <returns>Whether both agreed after every step.</returns>
    private static bool FollowsModel(Step[] steps)
    {
        using var host = EngineHost.Create();
        var history = new List<RecordingViewModel>();
        RecordingViewModel? current = null;
        for (var index = 0; index < steps.Length; index++)
        {
            current = Apply(host, history, current, steps[index], new($"step-{index}"));
            if (!Matches(host, history, current))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Applies one operation to both sides.</summary>
    /// <param name="host">The host under test.</param>
    /// <param name="history">The expected history.</param>
    /// <param name="current">The expected view model on screen.</param>
    /// <param name="step">The operation.</param>
    /// <param name="next">The view model for a forward operation.</param>
    /// <returns>The view model that should now be on screen.</returns>
    private static RecordingViewModel? Apply(
        EngineHost host,
        List<RecordingViewModel> history,
        RecordingViewModel? current,
        Step step,
        RecordingViewModel next)
    {
        var refused = Refuse(step, current);
        switch (step)
        {
            case Step.Forward or Step.Reset or Step.RefusedForward:
            {
                host.Engine.Navigate(next, new RecordingView(), null, step == Step.Reset);
                return refused ? current : Push(history, next, step == Step.Reset);
            }

            case Step.Back or Step.RefusedBack:
            {
                _ = host.Engine.NavigateBack(null);
                return refused || host.NavigateBackIsEnabled != true ? current : Pop(history, current);
            }

            case Step.PlatformForward:
            {
                host.Engine.RecordForward(next, new RecordingView { ViewModel = next });
                return Push(history, next, reset: false);
            }

            case Step.PlatformBack:
            {
                host.Engine.RecordBack();
                return Pop(history, current);
            }

            case Step.Clear:
            {
                host.Engine.ClearHistory();
                history.Clear();
                return current;
            }

            case Step.ToggleBack:
            {
                host.NavigateBackIsEnabled = host.NavigateBackIsEnabled != true;
                return current;
            }

            default:
            {
                host.Engine.Refresh();
                Trim(history, host.NavigateBackIsEnabled == false);
                return current;
            }
        }
    }

    /// <summary>Tells the current view model whether to refuse the next request.</summary>
    /// <param name="step">The operation.</param>
    /// <param name="current">The view model on screen.</param>
    /// <returns>Whether the request will be refused.</returns>
    private static bool Refuse(Step step, RecordingViewModel? current)
    {
        if (current is null)
        {
            return false;
        }

        current.Cancel = step is Step.RefusedForward or Step.RefusedBack;
        return current.Cancel;
    }

    /// <summary>Adds an expected entry.</summary>
    /// <param name="history">The expected history.</param>
    /// <param name="next">The new entry.</param>
    /// <param name="reset">Whether to clear the history first.</param>
    /// <returns>The view model that should now be on screen, which is <paramref name="next"/>.</returns>
    private static RecordingViewModel Push(List<RecordingViewModel> history, RecordingViewModel next, bool reset)
    {
        if (reset)
        {
            history.Clear();
        }

        history.Add(next);
        return next;
    }

    /// <summary>Keeps only the newest expected entry when back navigation is off.</summary>
    /// <param name="history">The expected history.</param>
    /// <param name="backIsOff">Whether back navigation is off.</param>
    private static void Trim(List<RecordingViewModel> history, bool backIsOff)
    {
        if (!backIsOff || history.Count <= 1)
        {
            return;
        }

        history.RemoveRange(0, history.Count - 1);
    }

    /// <summary>Removes the newest expected entry unless it is the only one.</summary>
    /// <param name="history">The expected history.</param>
    /// <param name="current">The expected view model on screen.</param>
    /// <returns>The view model that should now be on screen.</returns>
    private static RecordingViewModel? Pop(List<RecordingViewModel> history, RecordingViewModel? current)
    {
        if (history.Count <= 1)
        {
            return current;
        }

        history.RemoveAt(history.Count - 1);
        return history[^1];
    }

    /// <summary>Compares the engine with the expected state.</summary>
    /// <param name="host">The host under test.</param>
    /// <param name="history">The expected history.</param>
    /// <param name="current">The expected view model on screen.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Matches(EngineHost host, List<RecordingViewModel> history, RecordingViewModel? current) =>
        host.NavigationStack.Count == history.Count
        && ReferenceEquals(host.Engine.ActiveViewModel, current)
        && ReferenceEquals(host.Engine.CurrentView?.ViewModel, current);
}
