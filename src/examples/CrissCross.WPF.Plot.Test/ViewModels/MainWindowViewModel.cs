// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.Plot.Test.Views;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using Splat;

namespace CrissCross.WPF.Plot.Test.ViewModels;

/// <summary>The view model for the main window. It sets up the navigation menu, window tracking and view registrations.</summary>
/// <seealso cref="IRxObject" />
[System.Diagnostics.DebuggerDisplay("MainWindowViewModel: {NavigationModels}")]
public sealed partial class MainWindowViewModel : ReactiveObject, IRxObject
{
    /// <summary>Provides access to persisted window tracking.</summary>
    private readonly Tracker? _tracker;

    /// <summary>Provides the application title.</summary>
    [Reactive]
    private string _applicationTitle = "CrissCross UI Plot Test";

    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="MainWindowViewModel"/> class.</summary>
    public MainWindowViewModel()
    {
        _tracker = new();
        SetupTracker();
        NavigationModels = [];
        var menuIcon = new SymbolIcon(SymbolRegular.LineHorizontal320);
        var homeIcon = new SymbolIcon(SymbolRegular.Home20);
        NavigationModels.AddRange([
            new(null, NavigationModels) { IsExpander = true, Icon = menuIcon },
            new(typeof(MainViewModel), NavigationModels) { Name = "Main", Icon = homeIcon, IsSelected = true },]);

        // Register ViewModels and Views
        AppLocator
            .CurrentMutable.RegisterLazySingletonAnd(static () => new MainViewModel())
            .Register<IViewFor<MainViewModel>>(static () => new MainView());
        AppLocator.CurrentMutable.SetupComplete();
    }

    /// <summary>Gets the entries shown in the navigation menu.</summary>
    /// <value>
    /// The menu expander entry, followed by the entry for the main view, which starts selected.
    /// </value>
    public List<NavigationModel> NavigationModels { get; }

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _state.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _state, value);
    }

    /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _state);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose() => RxObjectOperations.Dispose(in _state, true);

    /// <inheritdoc/>
    public void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Saves the main window size, position and state when it closes. Settings are kept separately for each virtual screen size.</summary>
    private void SetupTracker()
    {
        var windowId = $"[Width={SystemParameters.VirtualScreenWidth},Height={SystemParameters.VirtualScreenHeight}]";
        AppLocator.CurrentMutable.RegisterConstant(_tracker);
        _tracker
            ?.Configure(new TrackingRequest<MainWindow>())
            .Id(static w => w.Name, windowId)
            .TrackWindowPlacement();
    }
}
