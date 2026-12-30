// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using ReactiveUI;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Runs navigation for a host: requests, cancellation, history and notifications.</summary>
/// <remarks>
/// Call it from the UI thread. A request made while another is running waits until that one finishes.
/// A canceled request changes nothing.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("RoutedNavigationEngine: {NavigationStack.Count} entries")]
public sealed class RoutedNavigationEngine : IDisposable
{
    /// <summary>The offset from the end of the history to the previous entry.</summary>
    private const int PreviousEntryOffset = 2;

    /// <summary>The history depth used when an app sets none.</summary>
    private const int StandardHistoryDepth = 100;

    /// <summary>The host that owns this engine.</summary>
    private readonly IViewModelRoutedViewHost _host;

    /// <summary>The UI framework part of the host.</summary>
    private readonly IRoutedNavigationSurface _surface;

    /// <summary>The views and view models behind <see cref="NavigationStack"/>, newest last.</summary>
    private readonly List<Entry> _entries = [];

    /// <summary>The requests made while another was running.</summary>
    private readonly Queue<Request> _waiting = new();

    /// <summary>Publishes whether back navigation is possible.</summary>
    private readonly Signal<bool?> _canNavigateBack = new();

    /// <summary>Publishes each view model that becomes current.</summary>
    private readonly Signal<INotifiyRoutableViewModel> _currentViewModel = new();

    /// <summary>What changes as requests are made and run. It is only used on the UI thread.</summary>
    private EngineState _state;

    /// <summary>Set to 1 once the engine is disposed.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="RoutedNavigationEngine"/> class.</summary>
    /// <param name="host">The host that owns the engine.</param>
    /// <param name="surface">The UI framework part of the host.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public RoutedNavigationEngine(IViewModelRoutedViewHost host, IRoutedNavigationSurface surface)
    {
        ArgumentExceptionHelper.ThrowIfNull(host);
        ArgumentExceptionHelper.ThrowIfNull(surface);
        _host = host;
        _surface = surface;
    }

    /// <summary>Gets or sets the history depth of every engine that has none of its own, including the engines inside
    /// the navigation hosts. The default is 100. Zero or less keeps every entry.</summary>
    public static int DefaultMaximumHistoryDepth { get; set; } = StandardHistoryDepth;

    /// <summary>Gets or sets the most entries the history keeps, counting the one on screen. The oldest entries, with their
    /// views and view models, are released when an entry is added. Null, the default, follows
    /// <see cref="DefaultMaximumHistoryDepth"/>. Zero or less keeps every entry, and one counts as two so that the entry just
    /// left can be returned to.</summary>
    public int? MaximumHistoryDepth { get; set; }

    /// <summary>Gets the visited view model types, newest last.</summary>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <summary>Gets the view on screen.</summary>
    public IViewFor? CurrentView => _state.Current?.View;

    /// <summary>Gets the view model on screen.</summary>
    public IRxObject? ActiveViewModel => _state.Current?.ViewModel;

    /// <summary>Gets the target of the latest request, even if that request was canceled.</summary>
    public IRxObject? RequestedViewModel => _state.Requested;

    /// <summary>Gets a stream that reports whether back navigation is possible.</summary>
    public IObservable<bool?> CanNavigateBackObservable => _canNavigateBack;

    /// <summary>Gets a stream of the view models that become current.</summary>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => _currentViewModel;

    /// <summary>Gets a value indicating whether the engine is disposed.</summary>
    private bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    /// <summary>Gets the entry before the newest one, or <see langword="null"/> if other code added it to the public stack.</summary>
    private Entry? PreviousEntry =>
        _entries.Count < PreviousEntryOffset ? null : _entries[_entries.Count - PreviousEntryOffset];

    /// <summary>Starts completing requests for the host's name. A repeat call replaces the earlier subscription.</summary>
    /// <param name="observeOnMainThread">Whether to complete requests through <see cref="RxSchedulers.MainThreadScheduler"/> instead of at once.</param>
    /// <exception cref="ObjectDisposedException">The engine is disposed.</exception>
    public void Setup(bool observeOnMainThread)
    {
        ObjectDisposedExceptionHelper.ThrowIf(IsDisposed, this);
        if (!ViewModelRoutedViewHostMixins.TryGetResultNavigating(_host.HostName, out var results))
        {
            return;
        }

        _state.Subscription?.Dispose();

        // Subscribing can complete a request before it returns, so the state is read again afterwards.
        var subscription = observeOnMainThread
            ? results.ObserveOn(RxSchedulers.MainThreadScheduler).Subscribe(Complete)
            : results.Subscribe(Complete);
        _state = _state with { Subscription = subscription };
    }

    /// <summary>Requests a forward navigation. A request without a view or a view model is ignored.</summary>
    /// <param name="viewModel">The view model, or <see langword="null"/> to use the one the view already has.</param>
    /// <param name="view">The view to show.</param>
    /// <param name="parameter">Extra data passed with the navigation events.</param>
    /// <param name="resetHistory">Whether to clear the history once the request is accepted.</param>
    public void Navigate(IRxObject? viewModel, IViewFor? view, object? parameter, bool resetHistory)
    {
        if (IsDisposed || view is null || (viewModel ?? view.ViewModel as IRxObject) is not { } target)
        {
            return;
        }

        _state = _state with { Requested = target };
        Run(new(new(target, view), null, NavigationType.New, parameter, resetHistory));
    }

    /// <summary>Requests navigation to the previous entry.</summary>
    /// <param name="parameter">Extra data passed with the navigation events.</param>
    /// <returns>The target view model, or <see langword="null"/> when no request was made.</returns>
    public IRxObject? NavigateBack(object? parameter)
    {
        if (IsDisposed || _host.NavigateBackIsEnabled != true || NavigationStack.Count < PreviousEntryOffset)
        {
            PublishBackState();
            return null;
        }

        var previous = PreviousEntry;
        var viewModel = _surface.ResolveBackViewModel(NavigationStack[NavigationStack.Count - PreviousEntryOffset], previous?.ViewModel);
        if (viewModel is null || _surface.ResolveBackView(viewModel, previous?.View) is not { } view)
        {
            PublishBackState();
            return null;
        }

        _state = _state with { Requested = viewModel };
        Run(new(new(viewModel, view), previous, NavigationType.Back, parameter, ResetHistory: false));
        return viewModel;
    }

    /// <summary>Records a forward navigation that the platform has already completed.</summary>
    /// <param name="viewModel">The view model now on screen.</param>
    /// <param name="view">The view now on screen.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public void RecordForward(IRxObject viewModel, IViewFor view)
    {
        ArgumentExceptionHelper.ThrowIfNull(viewModel);
        ArgumentExceptionHelper.ThrowIfNull(view);
        _state = _state with { Current = new(viewModel, view) };
        Append(_state.Current);
    }

    /// <summary>Records a back navigation that the platform has already completed. The last entry always stays.</summary>
    public void RecordBack()
    {
        if (NavigationStack.Count < PreviousEntryOffset)
        {
            return;
        }

        _state = _state with { Current = PreviousEntry ?? _state.Current };
        RemoveNewest();
    }

    /// <summary>Clears the history. The view on screen stays and no notification is sent.</summary>
    public void ClearHistory()
    {
        NavigationStack.Clear();
        _entries.Clear();
    }

    /// <summary>Shows the current view again if the screen is empty. Keeps only the newest entry if back navigation is disabled.</summary>
    public void Refresh()
    {
        if (IsDisposed)
        {
            return;
        }

        if (_state.Current is { } current && !_surface.HasContent)
        {
            _surface.Show(current.View, NavigationType.New);
        }

        if (_host.NavigateBackIsEnabled != false)
        {
            return;
        }

        TrimHistory(1);
    }

    /// <summary>Publishes whether the history holds an earlier entry.</summary>
    public void PublishBackState()
    {
        if (IsDisposed)
        {
            return;
        }

        _surface.UpdateBackState(NavigationStack.Count > 1);
        _canNavigateBack.OnNext(_host.CanNavigateBack);
    }

    /// <summary>Stops completing requests and removes the host from the registry. The history stays.</summary>
    public void Unregister()
    {
        _state.Subscription?.Dispose();
        _state = _state with { Subscription = null };
        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(_host);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        Unregister();
        _canNavigateBack.Dispose();
        _currentViewModel.Dispose();
        _waiting.Clear();

        // The views are released, but the list of types can still be read after a window closes.
        _entries.Clear();
        _state = _state with { Requested = null, Current = null };
    }

    /// <summary>Tells both sides about a completed navigation, through the view when it has a handler.</summary>
    /// <param name="args">The completed navigation.</param>
    /// <param name="arrived">The view model now on screen.</param>
    /// <param name="previousView">The view that was left.</param>
    private static void Notify(ViewModelNavigationEventArgs args, IRxObject arrived, IViewFor? previousView)
    {
        var viewHandlesFrom = previousView is INotifiyNavigation { ISetupNavigatedFrom: true };
        var viewHandlesTo = args.View is INotifiyNavigation { ISetupNavigatedTo: true };
        if (viewHandlesFrom || viewHandlesTo)
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(args);
        }

        if (!viewHandlesFrom)
        {
            args.From?.WhenNavigatedFrom(args);
        }

        if (viewHandlesTo)
        {
            return;
        }

        arrived.WhenNavigatedTo(args, ViewModelRoutedViewHostMixins.GetCurrentViewDisposable(args));
    }

    /// <summary>Runs a request now, or after the one in progress.</summary>
    /// <param name="request">The request.</param>
    private void Run(in Request request)
    {
        _waiting.Enqueue(request);
        if (_state.IsRunning)
        {
            return;
        }

        RunWaiting();
    }

    /// <summary>Publishes every waiting request in order.</summary>
    private void RunWaiting()
    {
        _state = _state with { IsRunning = true };
        try
        {
            while (_waiting.Count > 0)
            {
                Publish(_waiting.Dequeue());
            }
        }
        finally
        {
            // A callback that throws must not leave later requests waiting for a navigation that never ends.
            _waiting.Clear();
            _state = _state with { IsRunning = false };
        }
    }

    /// <summary>Offers a request to the view being left, or passes it straight on when that view has no handler.</summary>
    /// <param name="request">The request.</param>
    /// <remarks>The first navigation has no view to leave, so the target view is asked instead.</remarks>
    private void Publish(in Request request)
    {
        var target = request.Target;
        if (request.Type != NavigationType.Back)
        {
            // Listeners read the view model from the pending view.
            target.View.ViewModel = target.ViewModel;
        }

        // The arguments carry the request through the shared signals back to this engine.
        var args = new ViewModelNavigatingEventArgs(
            _state.Current?.ViewModel,
            target.ViewModel,
            request.Type,
            target.View,
            _host.HostName,
            request.Parameter)
        { Publisher = this, Claim = new(request) };
        if ((_state.Current ?? target).View is INotifiyNavigation { ISetupNavigating: true })
        {
            ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(args);
        }
        else if (ViewModelRoutedViewHostMixins.TryGetResultNavigating(args.HostName!, out var results))
        {
            results.OnNext(args);
        }
    }

    /// <summary>Completes a published request, then runs any that its callbacks made.</summary>
    /// <param name="args">The published request.</param>
    private void Complete(IViewModelNavigatingEventArgs args)
    {
        if (IsDisposed
            || args is not ViewModelNavigatingEventArgs pending
            || !ReferenceEquals(pending.Publisher, this)
            || pending.Claim.Unclaimed is not { } request)
        {
            return;
        }

        // A request completes once, even if several views pass it on.
        pending.Claim = default;

        if (_state.IsRunning)
        {
            Commit(pending, request);
            return;
        }

        _state = _state with { IsRunning = true };
        try
        {
            Commit(pending, request);
        }
        finally
        {
            _state = _state with { IsRunning = false };
        }

        RunWaiting();
    }

    /// <summary>Applies a request unless it was canceled or the history changed underneath it.</summary>
    /// <param name="pending">The published navigation.</param>
    /// <param name="request">The request it carried.</param>
    private void Commit(ViewModelNavigatingEventArgs pending, in Request request)
    {
        var previous = _state.Current;
        if (previous?.View is not INotifiyNavigation { ISetupNavigating: true })
        {
            previous?.ViewModel.WhenNavigating(pending);
        }

        if (pending.Cancel || !TryUpdateHistory(request))
        {
            return;
        }

        var target = request.Target;
        _state = _state with { Current = target };
        target.View.ViewModel = target.ViewModel;
        _surface.Show(target.View, request.Type);
        PublishBackState();
        _currentViewModel.OnNext(target.ViewModel);
        Notify(new(previous?.ViewModel, target.ViewModel, request.Type, target.View, pending.HostName, request.Parameter), target.ViewModel, previous?.View);
        if (request.Type == NavigationType.Back)
        {
            RefreshOtherHosts();
        }
    }

    /// <summary>Moves the history to the target of an accepted request.</summary>
    /// <param name="request">The accepted request.</param>
    /// <returns><see langword="false"/> if a back request no longer matches the history.</returns>
    private bool TryUpdateHistory(in Request request)
    {
        if (request.Type == NavigationType.Back)
        {
            if (NavigationStack.Count < PreviousEntryOffset || !ReferenceEquals(PreviousEntry, request.Replaces))
            {
                return false;
            }

            RemoveNewest();
            if (_entries.Count > 0)
            {
                _entries[_entries.Count - 1] = request.Target;
            }

            return true;
        }

        if (request.ResetHistory)
        {
            ClearHistory();
        }

        Append(request.Target);
        return true;
    }

    /// <summary>Adds an entry to the history.</summary>
    /// <param name="entry">The entry.</param>
    private void Append(Entry entry)
    {
        _entries.Add(entry);
        NavigationStack.Add(entry.ViewModel.GetType());

        var depth = MaximumHistoryDepth ?? DefaultMaximumHistoryDepth;
        if (depth <= 0)
        {
            return;
        }

        TrimHistory(Math.Max(PreviousEntryOffset, depth));
    }

    /// <summary>Removes the oldest entries until no more than a number remain.</summary>
    /// <param name="count">The most entries to keep.</param>
    private void TrimHistory(int count)
    {
        while (NavigationStack.Count > count)
        {
            NavigationStack.RemoveAt(0);
        }

        var excess = _entries.Count - count;
        if (excess <= 0)
        {
            return;
        }

        var dropped = _surface is IRoutedNavigationHistorySurface ? _entries.GetRange(0, excess) : null;
        _entries.RemoveRange(0, excess);
        if (dropped is not null)
        {
            ReleaseViews((IRoutedNavigationHistorySurface)_surface, dropped);
        }
    }

    /// <summary>Tells a surface which views of the dropped entries no remaining entry holds.</summary>
    /// <param name="surface">The surface.</param>
    /// <param name="dropped">The dropped entries.</param>
    private void ReleaseViews(IRoutedNavigationHistorySurface surface, List<Entry> dropped)
    {
        List<IViewFor> released = [];
        foreach (var entry in dropped)
        {
            if (!Holds(entry.View))
            {
                released.Add(entry.View);
            }
        }

        if (released.Count == 0)
        {
            return;
        }

        surface.ReleaseViews(released);
    }

    /// <summary>Checks whether a history entry holds a view.</summary>
    /// <param name="view">The view.</param>
    /// <returns>Whether one does.</returns>
    private bool Holds(IViewFor view)
    {
        foreach (var entry in _entries)
        {
            if (ReferenceEquals(entry.View, view))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Removes the newest entry from the history.</summary>
    private void RemoveNewest()
    {
        NavigationStack.RemoveAt(NavigationStack.Count - 1);
        if (_entries.Count == 0)
        {
            return;
        }

        _entries.RemoveAt(_entries.Count - 1);
    }

    /// <summary>Refreshes every other registered host after a back navigation.</summary>
    private void RefreshOtherHosts()
    {
        foreach (var host in ViewModelRoutedViewHostMixins.GetNavigationHosts())
        {
            if (!ReferenceEquals(host, _host))
            {
                host.Refresh();
            }
        }
    }

    /// <summary>What changes in an engine as requests are made and run.</summary>
    /// <param name="Current">The entry on screen.</param>
    /// <param name="Requested">The target of the latest request.</param>
    /// <param name="Subscription">The subscription to accepted requests.</param>
    /// <param name="IsRunning">Whether a request is running.</param>
    internal readonly record struct EngineState(Entry? Current, IRxObject? Requested, IDisposable? Subscription, bool IsRunning);

    /// <summary>The request of a published navigation, until an engine takes it.</summary>
    /// <param name="Unclaimed">The request, or <see langword="null"/> once it has been taken.</param>
    internal readonly record struct ClaimState(Request? Unclaimed);

    /// <summary>A navigation that has not been accepted yet.</summary>
    /// <param name="Target">The entry to show.</param>
    /// <param name="Replaces">For a back request, the history entry that <paramref name="Target"/> stands for.</param>
    /// <param name="Type">The direction.</param>
    /// <param name="Parameter">Extra data passed with the navigation events.</param>
    /// <param name="ResetHistory">Whether to clear the history on acceptance.</param>
    internal readonly record struct Request(Entry Target, Entry? Replaces, NavigationType Type, object? Parameter, bool ResetHistory);

    /// <summary>A view model and the view that shows it.</summary>
    /// <param name="ViewModel">The view model.</param>
    /// <param name="View">The view.</param>
    internal sealed record Entry(IRxObject ViewModel, IViewFor View);
}
