// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Property checks for <see cref="RoutedNavigationEngine"/>.</summary>
public sealed partial class RoutedNavigationEnginePropertyTests
{
    /// <summary>The depth used when none is set.</summary>
    private const int StandardDepth = 100;

    /// <summary>The fewest entries a limited history keeps.</summary>
    private const int SmallestDepth = 2;

    /// <summary>The navigations made in the example, more than the standard depth.</summary>
    private const int ManyNavigations = 250;

    /// <summary>The most navigations made in one random run.</summary>
    private const int MostNavigations = 20;

    /// <summary>The largest depth tried in the random runs.</summary>
    private const int LargestDepth = 6;

    /// <summary>The number of views shared between navigations when views repeat.</summary>
    private const int SharedViews = 3;

    /// <summary>Verifies the history holds only the newest entries, and going back visits exactly those.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyDepth_KeepsOnlyTheNewestEntries()
    {
        var checkedInputs = PropertyCheck.Holds(
            Gen.Select(Gen.Int[-1, LargestDepth], Gen.Bool.Array[1, MostNavigations], Drawn.Of),
            static input => KeepsTheNewest(input.First, input.Second));

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies a surface is told of exactly the views that no entry holds after a trim.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Trimming_ReleasesViewsNoEntryHolds()
    {
        var checkedInputs = PropertyCheck.Holds(
            Gen.Select(Gen.Int[-1, LargestDepth], Gen.Int[0, SharedViews - 1].Array[1, MostNavigations], Drawn.Of),
            static input => ReleasesUnheldViews(input.First, input.Second));

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies an engine with no depth of its own keeps one hundred entries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StandardDepth_ReleasesOlderViewModels()
    {
        using var host = EngineHost.Create();
        for (var i = 0; i < ManyNavigations; i++)
        {
            host.Engine.RecordForward(new RecordingViewModel($"entry-{i}"), new RecordingView());
        }

        var back = 0;
        while (host.Engine.NavigateBack(null) is not null)
        {
            back++;
        }

        await Assert.That(host.Engine.MaximumHistoryDepth).IsNull();
        await Assert.That(back).IsEqualTo(StandardDepth - 1);
        await Assert.That(host.CanNavigateBack).IsNotEqualTo(true);
    }

    /// <summary>Verifies the shared default reaches engines that already exist and have no depth of their own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultDepth_AppliesUntilAnEngineSetsItsOwn()
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            using var follower = EngineHost.Create();
            using var own = EngineHost.Create();
            var standard = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
            own.Engine.MaximumHistoryDepth = 0;
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = LargestDepth;
            for (var i = 0; i < MostNavigations; i++)
            {
                follower.Engine.RecordForward(new RecordingViewModel($"follower-{i}"), new RecordingView());
                own.Engine.RecordForward(new RecordingViewModel($"own-{i}"), new RecordingView());
            }

            await Assert.That(standard).IsEqualTo(StandardDepth);
            await Assert.That(follower.NavigationStack.Count).IsEqualTo(LargestDepth);
            await Assert.That(own.NavigationStack.Count).IsEqualTo(MostNavigations);
        }
        finally
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
        }
    }

    /// <summary>Navigates forward and then all the way back, comparing with a plain list.</summary>
    /// <param name="depth">The history depth.</param>
    /// <param name="platform">Whether each navigation is one the platform made or a request.</param>
    /// <returns>Whether the engine agreed with the list.</returns>
    private static bool KeepsTheNewest(int depth, bool[] platform)
    {
        using var host = EngineHost.Create();
        host.Engine.MaximumHistoryDepth = depth;
        var limit = depth <= 0 ? int.MaxValue : Math.Max(SmallestDepth, depth);
        var model = new List<RecordingViewModel>();
        for (var i = 0; i < platform.Length; i++)
        {
            var next = new RecordingViewModel($"entry-{i}");
            if (platform[i])
            {
                host.Engine.RecordForward(next, new RecordingView { ViewModel = next });
            }
            else
            {
                host.Engine.Navigate(next, new RecordingView(), null, resetHistory: false);
            }

            model.Add(next);
            model.RemoveRange(0, Math.Max(0, model.Count - limit));
            if (host.NavigationStack.Count != model.Count || !ReferenceEquals(host.Engine.ActiveViewModel, next))
            {
                return false;
            }
        }

        while (model.Count > 1)
        {
            model.RemoveAt(model.Count - 1);
            if (!ReferenceEquals(host.Engine.NavigateBack(null), model[^1]))
            {
                return false;
            }
        }

        return host.Engine.NavigateBack(null) is null && host.NavigationStack.Count == 1;
    }

    /// <summary>Shows views from a small set, so that views repeat, and compares what the engine releases with a plain list.</summary>
    /// <param name="depth">The history depth.</param>
    /// <param name="views">Which view each navigation shows.</param>
    /// <returns>Whether the released views are those no remaining entry holds.</returns>
    private static bool ReleasesUnheldViews(int depth, int[] views)
    {
        using var host = EngineHost.Create();
        host.Engine.MaximumHistoryDepth = depth;
        var limit = depth <= 0 ? int.MaxValue : Math.Max(SmallestDepth, depth);
        List<RecordingView> pool = [];
        for (var i = 0; i < SharedViews; i++)
        {
            pool.Add(new());
        }

        List<IViewFor> history = [];
        List<IViewFor> released = [];
        for (var i = 0; i < views.Length; i++)
        {
            var view = pool[views[i]];
            history.Add(view);
            var excess = Math.Max(0, history.Count - limit);
            var dropped = history.GetRange(0, excess);
            history.RemoveRange(0, excess);
            released.AddRange(dropped.FindAll(old => !history.Contains(old)));
            host.Engine.RecordForward(new RecordingViewModel($"entry-{i}"), view);
        }

        return host.Released.SequenceEqual(released, ReferenceEqualityComparer.Instance);
    }
}
