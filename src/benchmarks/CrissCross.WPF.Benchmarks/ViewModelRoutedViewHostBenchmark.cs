// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using ReactiveUI;
using Splat;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures the speed and memory use of navigation in <see cref="ViewModelRoutedViewHost"/>.</summary>
[System.Diagnostics.DebuggerDisplay("ViewModelRoutedViewHostBenchmark: {_host}")]
[MemoryDiagnoser]
public class ViewModelRoutedViewHostBenchmark : IDisposable
{
    /// <summary>The thread that owns the host, or null before setup and after cleanup.</summary>
    private UiStaThread? _thread;

    /// <summary>The navigation host under test, or null before setup and after cleanup.</summary>
    private ViewModelRoutedViewHost? _host;

    /// <summary>The stand-in view model that the benchmarks navigate to, or null before setup and after cleanup.</summary>
    private IRxObject? _dummyViewModel;

    /// <summary>Records disposal: 0 while the object is in use, and 1 after disposal.</summary>
    private int _disposedValue;

    /// <summary>Starts the user interface thread, then makes the host and the dummy view model on it.</summary>
    /// <returns>A task that completes when they are made.</returns>
    [GlobalSetup]
    public async Task Setup()
    {
        // A WPF control must be made and used on a single-threaded apartment thread, which the benchmark runner's is not.
        _thread = await UiStaThread.StartAsync();
        ResetBeforeIteration();
    }

    /// <summary>Restores the host to the same empty navigation state before each measured iteration.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationSetup]
    public void ResetBeforeIteration() => _thread!.Run(ResetState);

    /// <summary>Seeds one history entry before measuring navigation back.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationSetup(Target = nameof(NavigateBack))]
    public void SeedHistoryForNavigateBack() => _thread!.Run(SeedNavigationHistory);

    /// <summary>Seeds one history entry before measuring history clearing.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationSetup(Target = nameof(ClearHistory))]
    public void SeedHistoryForClearHistory() => SeedHistoryForNavigateBack();

    /// <summary>Releases benchmark resources after all iterations complete.</summary>
    [GlobalCleanup]
    public void Cleanup()
    {
        if (_thread is not { } thread)
        {
            return;
        }

        _thread = null;
        thread.Run(DisposeState);
        thread.Dispose();
    }

    /// <summary>Benchmarks navigation to a new view model type.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void Navigate() => _thread!.Run(() => _host!.Navigate(new NavigationKeyRequest<DummyRxObject>()));

    /// <summary>Benchmarks navigation with a view model instance.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateWithInstance() => _thread!.Run(() => _host!.Navigate(_dummyViewModel!));

    /// <summary>Benchmarks navigation and reset to a new view model type.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateAndReset() => _thread!.Run(() => _host!.NavigateAndReset(new NavigationKeyRequest<DummyRxObject>()));

    /// <summary>Benchmarks navigating back in the navigation stack.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void NavigateBack() => _thread!.Run(() => _host!.NavigateBack());

    /// <summary>Benchmarks clearing the navigation history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void ClearHistory() => _thread!.Run(() => _host!.ClearHistory());

    /// <summary>Disposes the navigation host and view model, and removes the view model registration.</summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release
    /// only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        // With no thread there was no setup, or the cleanup has already run.
        if (_thread is null)
        {
            DisposeState();
            return;
        }

        Cleanup();
    }

    /// <summary>Creates a fresh host and a fresh navigation view model.</summary>
    private void ResetState()
    {
        DisposeState();
        _host = new ViewModelRoutedViewHost { HostName = "BenchmarkHost" };
        _host.Setup();
        _dummyViewModel = new DummyRxObject();
        AppLocator.CurrentMutable.RegisterConstant((DummyRxObject)_dummyViewModel);
    }

    /// <summary>Creates the single deterministic history entry required by history benchmarks.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SeedNavigationHistory() => _host!.Navigate(_dummyViewModel!);

    /// <summary>Disposes state created for the current benchmark invocation.</summary>
    private void DisposeState()
    {
        AppLocator.CurrentMutable.UnregisterAll<DummyRxObject>();
        _host?.Dispose();
        (_dummyViewModel as IDisposable)?.Dispose();
        _host = null;
        _dummyViewModel = null;
    }

    /// <summary>A stand-in <see cref="IRxObject"/> for benchmarks. It sends no notifications and ignores navigation callbacks.</summary>
    [System.Diagnostics.DebuggerDisplay("DummyRxObject: {DisplayName}")]
    public sealed class DummyRxObject : IRxObject
    {
        /// <summary>Occurs after a property changes. This stand-in discards handlers and never raises the event.</summary>
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add { }
            remove { }
        }

        /// <summary>Occurs before a property changes. This stand-in discards handlers and never raises the event.</summary>
        public event PropertyChangingEventHandler? PropertyChanging
        {
            add { }
            remove { }
        }

        /// <summary>Gets or sets the display name.</summary>
        public string? DisplayName { get; set; }

        /// <summary>Gets or sets the name.</summary>
        public string? Name { get; set; }

        /// <summary>Gets a value indicating whether this object has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <summary>Gets an empty stream of exceptions. The stream completes without sending any.</summary>
        public IObservable<Exception> ThrownExceptions => Observable.Empty<Exception>();

        /// <summary>Gets an empty stream of notifications for properties that are about to change.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changing =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Gets an empty stream of notifications for properties that have changed.</summary>
        public IObservable<IReactivePropertyChangedEventArgs<IReactiveObject>> Changed =>
            Observable.Empty<IReactivePropertyChangedEventArgs<IReactiveObject>>();

        /// <summary>Marks this object as disposed.</summary>
        public void Dispose() => IsDisposed = true;

        /// <summary>Returns an empty handle, because this stand-in sends no change notifications to suppress.</summary>
        /// <returns>A handle that does nothing when disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable SuppressChangeNotifications() => EmptyDisposable.Instance;

        /// <summary>Ignores a request to report that a property is about to change.</summary>
        /// <param name="args">The details of the property change. They are not used.</param>
        public void RaisePropertyChanging(PropertyChangingEventArgs args) { }

        /// <summary>Ignores a request to report that a property has changed.</summary>
        /// <param name="args">The details of the property change. They are not used.</param>
        public void RaisePropertyChanged(PropertyChangedEventArgs args) { }

        /// <summary>Does nothing when navigation leaves this view model.</summary>
        /// <param name="e">The navigation details. They are not used.</param>
        public void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <summary>Does nothing when navigation arrives at this view model.</summary>
        /// <param name="e">The navigation details. They are not used.</param>
        /// <param name="disposables">The collection for resources tied to this visit. Nothing is added to it.</param>
        public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <summary>Does nothing while navigation is in progress, so it never cancels navigation.</summary>
        /// <param name="e">The details of the pending navigation. They are not used.</param>
        public void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }
}
