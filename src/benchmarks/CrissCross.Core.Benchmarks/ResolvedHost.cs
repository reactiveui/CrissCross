// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CrissCross.Tests;

namespace CrissCross.Core.Benchmarks;

/// <summary>A host that takes resolved navigation and keeps only the latest one, so that the request itself is measured.</summary>
/// <param name="inner">The host that answers everything else.</param>
[System.Diagnostics.DebuggerDisplay("ResolvedHost: {HostName}")]
internal sealed class ResolvedHost(EngineHost inner) : IResolvedViewModelRoutedViewHost, ISetNavigation, IDisposable
{
    /// <summary>Gets the latest resolution received.</summary>
    public NavigationResolution? Latest { get; private set; }

    /// <inheritdoc/>
    public ObservableCollection<Type?> NavigationStack => inner.NavigationStack;

    /// <inheritdoc/>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => inner.CurrentViewModel;

    /// <inheritdoc/>
    public bool? CanNavigateBack
    {
        get => inner.CanNavigateBack;
        set => inner.CanNavigateBack = value;
    }

    /// <inheritdoc/>
    public IObservable<bool?> CanNavigateBackObservable => inner.CanNavigateBackObservable;

    /// <inheritdoc/>
    public bool? NavigateBackIsEnabled
    {
        get => inner.NavigateBackIsEnabled;
        set => inner.NavigateBackIsEnabled = value;
    }

    /// <inheritdoc/>
    public string Name
    {
        get => inner.Name;
        set => inner.Name = value;
    }

    /// <inheritdoc/>
    public string HostName
    {
        get => inner.HostName;
        set => inner.HostName = value;
    }

    /// <inheritdoc/>
    public bool RequiresSetup => inner.RequiresSetup;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => inner.ClearHistory();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Setup() => inner.Setup();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(NavigationResolution resolution) => Latest = resolution;

    /// <inheritdoc/>
    public void Navigate<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => throw new NotSupportedException();

    /// <inheritdoc/>
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) => throw new NotSupportedException();

    /// <inheritdoc/>
    public void NavigateAndReset<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => throw new NotSupportedException();

    /// <inheritdoc/>
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) => throw new NotSupportedException();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(NavigationResolution resolution) => Navigate(resolution);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter) => inner.NavigateBack(parameter);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh() => inner.Refresh();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => inner.Dispose();
}
