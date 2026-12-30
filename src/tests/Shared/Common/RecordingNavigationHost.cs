// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A navigation host that records what it is asked to show. Each instance has a name of its own.</summary>
/// <remarks>The registry of hosts is global, so tests only ever look this host up by its name.</remarks>
internal sealed class RecordingNavigationHost : IViewModelRoutedViewHost
{
    /// <summary>Gets the models shown, newest last.</summary>
    public ObservableCollection<Type?> NavigationStack { get; } = [];

    /// <inheritdoc/>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Observable.Empty<INotifiyRoutableViewModel>();

    /// <inheritdoc/>
    public IObservable<bool?> CanNavigateBackObservable => Observable.Empty<bool?>();

    /// <inheritdoc/>
    public bool? CanNavigateBack { get; set; }

    /// <inheritdoc/>
    public bool? NavigateBackIsEnabled { get; set; }

    /// <inheritdoc/>
    public string Name { get; set; } = $"recording-{Guid.NewGuid():N}";

    /// <inheritdoc/>
    public string HostName { get => Name; set => Name = value; }

    /// <inheritdoc/>
    public bool RequiresSetup => false;

    /// <summary>Gets or sets the model that going back returns to.</summary>
    internal IRxObject? Previous { get; set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => NavigationStack.Clear();

    /// <inheritdoc/>
    public void Setup()
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => Navigate((IRxObject)viewModel, contract, parameter);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) => NavigationStack.Add(viewModel.GetType());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject => NavigateAndReset((IRxObject)viewModel, contract, parameter);

    /// <inheritdoc/>
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter)
    {
        ClearHistory();
        Navigate(viewModel, contract, parameter);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter) => Previous;

    /// <inheritdoc/>
    public void Refresh()
    {
    }

    /// <summary>Registers this host under its name.</summary>
    /// <returns>The host.</returns>
    internal static RecordingNavigationHost Register()
    {
        var host = new RecordingNavigationHost();
        new Owner(host.Name).SetMainNavigationHost(host);
        return host;
    }

    /// <summary>The window that owns a host.</summary>
    /// <param name="name">The name of the host.</param>
    private sealed class Owner(string name) : ISetNavigation
    {
        /// <inheritdoc/>
        public string? Name { get; } = name;
    }
}
