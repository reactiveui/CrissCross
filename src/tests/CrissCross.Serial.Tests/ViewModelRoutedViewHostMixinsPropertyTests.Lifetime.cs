// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks that navigation handlers live exactly as long as their views.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsPropertyTests
{
    /// <summary>The handler kind for navigating from a view.</summary>
    private const int FromKind = 1;

    /// <summary>The handler kind for navigating to a view.</summary>
    private const int ToKind = 2;

    /// <summary>The handler kind for a pending navigation.</summary>
    private const int PendingKind = 4;

    /// <summary>Every handler kind.</summary>
    private const int AllKinds = FromKind | ToKind | PendingKind;

    /// <summary>The most views in one run.</summary>
    private const int MostViews = 6;

    /// <summary>The runs of a property that collects garbage.</summary>
    private const int CollectingRuns = 50;

    /// <summary>The full collections waited for.</summary>
    private const int FullCollections = 2;

    /// <summary>The bytes of each allocation made while waiting, which are large enough to go on the large object heap.</summary>
    private const int AllocationSize = 1_000_000;

    /// <summary>The times each kept view is notified.</summary>
    private const int Notifications = 2;

    /// <summary>Verifies views still held keep their notifications across collections, and views let go are collected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_LiveAsLongAsTheirViews()
    {
        Gen.Select(Gen.Bool, Gen.Int[1, AllKinds], static (kept, kinds) => new HandlerSpecification(kept, kinds)).Array[1, MostViews].Sample(HandlersFollowViews, iter: CollectingRuns, threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies disposing a view's clean up releases its handlers while the view lives, and later handlers stay released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposedCleanUp_ReleasesTheHandlers()
    {
        var name = Guid.NewGuid().ToString();
        using var viewModel = new RecordingViewModel(name);
        var view = new RecordingView { ViewModel = viewModel };
        var calls = new int[1];
        var target = RegisterWithTarget(view, calls);

        view.CleanUp.Dispose();
        view.WhenNavigatedTo((_, _) => calls[0]++);
        Collect();
        Publish(view, viewModel);

        await Assert.That(calls[0]).IsEqualTo(0);
        await Assert.That(target.IsAlive).IsFalse();
    }

    /// <summary>Verifies a handler removed while a navigation is being sent out no longer runs for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CleanUpDisposedDuringNavigation_StopsTheHandlerAtOnce()
    {
        var name = Guid.NewGuid().ToString();
        using var viewModel = new RecordingViewModel(name);
        using var first = new RecordingView { ViewModel = viewModel };
        using var second = new RecordingView { ViewModel = viewModel };
        var calls = new int[1];
        first.WhenNavigatedTo((_, _) => second.CleanUp.Dispose());
        second.WhenNavigatedTo((_, _) => calls[0]++);

        Publish(first, viewModel);

        await Assert.That(calls[0]).IsEqualTo(0);
    }

    /// <summary>Verifies an engine releases a view with handlers once its history drops it, and keeps notifying the view shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DroppedHistory_ReleasesViewsWithHandlers()
    {
        using var host = EngineHost.Create();
        host.Engine.MaximumHistoryDepth = Notifications;
        var calls = new int[1];
        var dropped = ShowHandlingView(host, calls);
        var previous = ShowHandlingView(host, calls);
        var shown = ShowHandlingView(host, calls);

        // The double records what the engine released, which would itself keep the view.
        host.Released.Clear();
        Collect();

        await Assert.That(dropped.IsAlive).IsFalse();
        await Assert.That(shown.IsAlive).IsTrue();

        // Other tests publish to every view still alive, so these leave none listening.
        (previous.Target as IDisposable)?.Dispose();
        (shown.Target as IDisposable)?.Dispose();
    }

    /// <summary>Shows a view that handles its own arrival.</summary>
    /// <param name="host">The host.</param>
    /// <param name="calls">Counts the calls.</param>
    /// <returns>A weak reference to the view.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowHandlingView(EngineHost host, int[] calls)
    {
        var viewModel = new RecordingViewModel(Guid.NewGuid().ToString());
        var view = new RecordingView { ViewModel = viewModel };
        view.WhenNavigatedTo((_, _) =>
        {
            GC.KeepAlive(view);
            calls[0]++;
        });
        host.Engine.RecordForward(viewModel, view);
        return new(view);
    }

    /// <summary>Registers a handler that holds an object of its own.</summary>
    /// <param name="view">The view.</param>
    /// <param name="calls">Counts the calls.</param>
    /// <returns>A weak reference to the object.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference RegisterWithTarget(RecordingView view, int[] calls)
    {
        var target = new object();
        view.WhenNavigatedTo((_, _) =>
        {
            GC.KeepAlive(target);
            calls[0]++;
        });
        return new(target);
    }

    /// <summary>Creates views with handlers, keeps some, collects and notifies them all.</summary>
    /// <param name="specifications">Whether each view is kept, and the handlers it registers.</param>
    /// <returns>Whether only the kept views survived, and each of their handlers ran.</returns>
    private static bool HandlersFollowViews(HandlerSpecification[] specifications)
    {
        var calls = new int[specifications.Length];
        var names = new string[specifications.Length];
        var references = new WeakReference[specifications.Length];
        List<RecordingView> kept = [];
        for (var i = 0; i < specifications.Length; i++)
        {
            names[i] = Guid.NewGuid().ToString();
            references[i] = CreateView(names[i], specifications[i], kept, calls, i);
        }

        for (var round = 0; round < Notifications; round++)
        {
            Collect();
            foreach (var view in kept)
            {
                Publish(view, (RecordingViewModel)view.ViewModel!);
            }
        }

        // Other tests publish to every view still alive, so these leave none listening.
        foreach (var view in kept)
        {
            view.Dispose();
        }

        for (var i = 0; i < specifications.Length; i++)
        {
            var (isKept, kinds) = specifications[i];
            var expected = isKept ? Notifications * System.Numerics.BitOperations.PopCount((uint)kinds) : 0;
            if (references[i].IsAlive != isKept || calls[i] != expected)
            {
                return false;
            }
        }

        GC.KeepAlive(kept);
        return true;
    }

    /// <summary>Creates one view whose handlers hold the view.</summary>
    /// <param name="name">The view model name.</param>
    /// <param name="specification">Whether the view is kept, and the handlers it registers.</param>
    /// <param name="kept">Receives the view when it is kept.</param>
    /// <param name="calls">Counts the calls of each view.</param>
    /// <param name="index">The index of the view.</param>
    /// <returns>A weak reference to the view.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CreateView(string name, HandlerSpecification specification, List<RecordingView> kept, int[] calls, int index)
    {
        var view = new RecordingView { ViewModel = new RecordingViewModel(name) };
        if ((specification.Kinds & FromKind) != 0)
        {
            view.WhenNavigatedFrom(_ =>
            {
                GC.KeepAlive(view);
                calls[index]++;
            });
        }

        if ((specification.Kinds & ToKind) != 0)
        {
            view.WhenNavigatedTo((_, _) =>
            {
                GC.KeepAlive(view);
                calls[index]++;
            });
        }

        if ((specification.Kinds & PendingKind) != 0)
        {
            view.WhenNavigating(args =>
            {
                GC.KeepAlive(view);
                calls[index]++;
                return args;
            });
        }

        if (specification.Kept)
        {
            kept.Add(view);
        }

        return new(view);
    }

    /// <summary>Publishes a completed and a pending navigation from and to a view model.</summary>
    /// <param name="view">The view.</param>
    /// <param name="viewModel">The view model.</param>
    private static void Publish(RecordingView view, RecordingViewModel viewModel)
    {
        var hostName = Guid.NewGuid().ToString();
        ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(new ViewModelNavigationEventArgs(viewModel, viewModel, NavigationType.New, view, hostName));
        ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(new ViewModelNavigatingEventArgs(viewModel, viewModel, NavigationType.New, view, hostName));
    }

    /// <summary>Allocates until the runtime has made two full collections, so that unreachable objects are gone.</summary>
    private static void Collect()
    {
        var wanted = GC.CollectionCount(GC.MaxGeneration) + FullCollections;
        while (GC.CollectionCount(GC.MaxGeneration) < wanted)
        {
            GC.KeepAlive(new byte[AllocationSize]);
        }
    }
}
