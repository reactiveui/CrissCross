// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using ReactiveUI.Binding.Reactive;
using NavigationType = CrissCross.Reactive.NavigationType;
#else
using CrissCross.Avalonia;
using ReactiveUI;
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>What a routed view host should hold, and the steps that change it.</summary>
/// <param name="window">The window that owns the host.</param>
/// <param name="locator">The locator of the host.</param>
internal sealed class ViewModelRoutedViewHostModel(TestNavigationWindow window, PageViewLocator locator)
{
    /// <summary>The newest requested view model.</summary>
    private IRxObject? _requested;

    /// <summary>The entry that was last shown.</summary>
    private HostEntry? _current;

    /// <summary>Whether going back is allowed. The frame of a window starts with it allowed.</summary>
    private bool? _isEnabled = true;

    /// <summary>Whether the host has been disposed.</summary>
    private bool _isDisposed;

    /// <summary>One thing that can be done to a host.</summary>
    internal enum Step
    {
        /// <summary>Navigates by the compile time type.</summary>
        NavigateTyped = 0,

        /// <summary>Navigates by the runtime type.</summary>
        NavigateRuntime = 1,

        /// <summary>Navigates to a resolved pair.</summary>
        NavigateResolved = 2,

        /// <summary>Navigates by the compile time type and resets.</summary>
        ResetTyped = 3,

        /// <summary>Navigates by the runtime type and resets.</summary>
        ResetRuntime = 4,

        /// <summary>Navigates to a resolved pair and resets.</summary>
        ResetResolved = 5,

        /// <summary>Goes back.</summary>
        Back = 6,

        /// <summary>Forgets the history.</summary>
        ClearHistory = 7,

        /// <summary>Refreshes the host.</summary>
        Refresh = 8,

        /// <summary>Removes what is on screen.</summary>
        EmptyContent = 9,

        /// <summary>Allows going back.</summary>
        AllowBack = 10,

        /// <summary>Forbids going back.</summary>
        ForbidBack = 11,

        /// <summary>Gives the window a new host name.</summary>
        Rename = 12,

        /// <summary>Disposes the host.</summary>
        Dispose = 13,
    }

    /// <summary>Gets the host under test.</summary>
    internal ViewModelRoutedViewHost Host { get; } = window.NavigationFrame!;

    /// <summary>Gets every name the host has been known by.</summary>
    internal List<string> Names { get; } = [window.NavigationFrame!.Name, window.NavigationFrame!.HostName];

    /// <summary>Gets the visited entries, newest last.</summary>
    internal List<HostEntry> History { get; } = [];

    /// <summary>Gets the view model of the entry that was last shown.</summary>
    internal IRxObject? ShownViewModel => _current?.ViewModel;

    /// <summary>Gets the expected content.</summary>
    internal object? Content { get; private set; }

    /// <summary>Gets the expected back state.</summary>
    internal bool? CanGoBack { get; private set; }

    /// <summary>Gets whether a stack holds the view model types the model visited.</summary>
    /// <param name="stack">The stack of the host.</param>
    /// <returns>Whether they match.</returns>
    internal bool HasSameHistory(ObservableCollection<Type?> stack)
    {
        if (stack.Count != History.Count)
        {
            return false;
        }

        for (var index = 0; index < stack.Count; index++)
        {
            if (stack[index] != History[index].ViewModel.GetType())
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Does one step to the host and the model.</summary>
    /// <param name="step">The step.</param>
    /// <param name="other">Whether a navigation uses the second view model type.</param>
    /// <param name="contract">The contract of a navigation.</param>
    /// <param name="parameter">The parameter of a navigation.</param>
    /// <returns>Whether what the step returned, passed on and showed was right.</returns>
    internal bool Apply(Step step, bool other, string? contract, string? parameter)
    {
        var isRight = step switch
        {
            Step.Back => Back(Host.NavigateBack(parameter), parameter),
            Step.Dispose => Dispose(parameter),
            <= Step.ResetResolved => Forward(step, other, contract, parameter),
            _ => Change(step),
        };

        return isRight && (!_isDisposed || !Names.Exists(IsRegistered));
    }

    /// <summary>Asks the host for a view in one of the ways it offers.</summary>
    /// <param name="host">The host.</param>
    /// <param name="step">The way to ask.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="view">The view of a resolved pair.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The parameter.</param>
    private static void Request(
        ViewModelRoutedViewHost host,
        Step step,
        IRxObject viewModel,
        IViewFor view,
        string? contract,
        string? parameter)
    {
        if (step == Step.NavigateRuntime)
        {
            host.Navigate(viewModel, contract, parameter);
        }
        else if (step == Step.ResetRuntime)
        {
            host.NavigateAndReset(viewModel, contract, parameter);
        }
        else if (step == Step.NavigateResolved)
        {
            host.Navigate(new(viewModel, view, contract, parameter, NavigationType.New));
        }
        else if (step == Step.ResetResolved)
        {
            host.NavigateAndReset(new(viewModel, view, contract, parameter, NavigationType.New));
        }
        else if (viewModel is OtherViewModel other)
        {
            RequestTyped(host, step == Step.ResetTyped, other, contract, parameter);
        }
        else
        {
            RequestTyped(host, step == Step.ResetTyped, (PageViewModel)viewModel, contract, parameter);
        }
    }

    /// <summary>Asks the host for a view through its generic members.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="host">The host.</param>
    /// <param name="reset">Whether to reset the history.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RequestTyped<T>(ViewModelRoutedViewHost host, bool reset, T viewModel, string? contract, string? parameter)
        where T : class, IRxObject
    {
        if (reset)
        {
            host.NavigateAndReset(viewModel, contract, parameter);
            return;
        }

        host.Navigate(viewModel, contract, parameter);
    }

    /// <summary>Gets whether the locator was asked what the way of navigating needs, with the contract given.</summary>
    /// <param name="lookups">The requests the locator received during the step.</param>
    /// <param name="step">The way of navigating.</param>
    /// <param name="viewModel">The view model navigated to.</param>
    /// <param name="contract">The contract given.</param>
    /// <returns>Whether the requests were right.</returns>
    private static bool WasAsked(List<Lookup> lookups, Step step, IRxObject viewModel, string? contract)
    {
        if (step is Step.NavigateResolved or Step.ResetResolved)
        {
            return lookups.Count == 0;
        }

        var expected = new Lookup(viewModel, contract, step is Step.NavigateRuntime or Step.ResetRuntime);
        return lookups.Count == 1 && lookups[0] == expected;
    }

    /// <summary>Navigates forward.</summary>
    /// <param name="step">The way to ask.</param>
    /// <param name="other">Whether to use the second view model type.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>Whether the request was passed on and its view shown, or ignored by a disposed host.</returns>
    private bool Forward(Step step, bool other, string? contract, string? parameter)
    {
        RecordingViewModel viewModel = other ? new OtherViewModel() : new PageViewModel();
        var resolved = new PageViewLocator().ResolveView((object)viewModel, null)!;
        var before = Host.Content;
        locator.Lookups.Clear();
        Request(Host, step, viewModel, resolved, contract, parameter);
        if (!WasAsked(locator.Lookups, step, viewModel, contract))
        {
            return false;
        }

        if (_isDisposed)
        {
            return viewModel.Arrivals.Count == 0;
        }

        if (Host.Content is not IViewFor view || ReferenceEquals(view, before) || !ReferenceEquals(view.ViewModel, viewModel))
        {
            return false;
        }

        if (step >= Step.ResetTyped)
        {
            History.Clear();
        }

        HostEntry entry = new(viewModel, view);
        History.Add(entry);
        _current = entry;
        _requested = viewModel;
        Content = view;
        CanGoBack = History.Count > 1;
        return view.GetType() == (other ? typeof(PageView<OtherViewModel>) : typeof(PageView<PageViewModel>))
            && HasArrived(viewModel, 1, NavigationType.New, parameter);
    }

    /// <summary>Gets whether a view model was told about its newest navigation.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="count">The number of navigations it should have received.</param>
    /// <param name="type">The direction of the newest one.</param>
    /// <param name="parameter">The parameter of the newest one.</param>
    /// <returns>Whether it was told.</returns>
    private bool HasArrived(RecordingViewModel viewModel, int count, NavigationType type, string? parameter) =>
        viewModel.Arrivals.Count == count
        && viewModel.Arrivals[^1].NavigationType == type
        && viewModel.Arrivals[^1].HostName == Host.HostName
        && ReferenceEquals(viewModel.Arrivals[^1].NavigationParameter, parameter);

    /// <summary>Records a back request and checks its result.</summary>
    /// <param name="target">What the request returned.</param>
    /// <param name="parameter">The parameter of the request.</param>
    /// <returns>Whether the returned view model and what it was told were right.</returns>
    private bool Back(IRxObject? target, string? parameter)
    {
        if (_isDisposed || _isEnabled != true || History.Count <= 1)
        {
            CanGoBack = _isDisposed ? CanGoBack : History.Count > 1;
            return ReferenceEquals(target, _requested);
        }

        History.RemoveAt(History.Count - 1);
        var (viewModel, view) = History[^1];
        _current = History[^1];
        _requested = viewModel;
        Content = view;
        CanGoBack = History.Count > 1;

        // The entry was told once when it was first shown, and once for each earlier return to it.
        return ReferenceEquals(target, viewModel)
            && HasArrived(viewModel, viewModel.Arrivals.Count, NavigationType.Back, parameter);
    }

    /// <summary>Disposes the host, after checking each of its names still reaches it.</summary>
    /// <param name="parameter">The parameter of the requests made by name.</param>
    /// <returns>Whether every name reached the host before it was disposed.</returns>
    private bool Dispose(string? parameter)
    {
        if (!_isDisposed)
        {
            foreach (var name in Names)
            {
                if (!Back(new HostedNavigator().NavigateBack(name, parameter), parameter))
                {
                    return false;
                }
            }
        }

        Host.Dispose();
        _isDisposed = true;
        _requested = null;
        return Host.IsDisposed;
    }

    /// <summary>Changes a host without navigating.</summary>
    /// <param name="step">The change.</param>
    /// <returns>Always <see langword="true"/>; the caller compares the host with the model.</returns>
    private bool Change(Step step)
    {
        if (step == Step.ClearHistory)
        {
            Host.ClearHistory();
            History.Clear();
        }
        else if (step == Step.Refresh)
        {
            Refresh();
        }
        else if (step == Step.EmptyContent)
        {
            Host.Content = null;
            Content = null;
        }
        else if (step == Step.Rename)
        {
            var name = UniqueName("renamed");
            window.HostName = name;
            Names.Add(name);
        }
        else
        {
            _isEnabled = step == Step.AllowBack;
            Host.NavigateBackIsEnabled = _isEnabled;
        }

        return true;
    }

    /// <summary>Refreshes the host and the model.</summary>
    private void Refresh()
    {
        Host.Refresh();
        if (_isDisposed)
        {
            return;
        }

        Content ??= _current?.View;
        if (_isEnabled != false || History.Count <= 1)
        {
            return;
        }

        History.RemoveRange(0, History.Count - 1);
    }
}
