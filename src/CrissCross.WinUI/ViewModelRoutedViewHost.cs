// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>Displays the WinUI view for the active route and preserves resolved views for back navigation.</summary>
/// <remarks>Register the host with <c>SetMainNavigationHost</c> and use it on its UI thread.</remarks>
[DebuggerDisplay("ViewModelRoutedViewHost: {HostName}")]
public partial class ViewModelRoutedViewHost : ContentControl, IResolvedViewModelRoutedViewHost, IDisposable, IRoutedNavigationSurface
{
    /// <summary>Identifies the <see cref="CanNavigateBack"/> dependency property.</summary>
    public static readonly DependencyProperty CanNavigateBackProperty = DependencyProperty.Register(
        nameof(CanNavigateBack),
        typeof(bool?),
        typeof(ViewModelRoutedViewHost),
        new(false));

    /// <summary>Identifies the <see cref="HostName"/> dependency property.</summary>
    public static readonly DependencyProperty HostNameProperty = DependencyProperty.Register(
        nameof(HostName),
        typeof(string),
        typeof(ViewModelRoutedViewHost),
        new(string.Empty));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(ViewModelRoutedViewHost),
        new(true, static (host, _) => ((ViewModelRoutedViewHost)host).Engine.PublishBackState()));

    /// <summary>Identifies the <see cref="MaximumHistoryDepth"/> dependency property.</summary>
    public static readonly DependencyProperty MaximumHistoryDepthProperty = DependencyProperty.Register(
        nameof(MaximumHistoryDepth),
        typeof(int?),
        typeof(ViewModelRoutedViewHost),
        new(null, static (host, args) => ((ViewModelRoutedViewHost)host).Engine.MaximumHistoryDepth = (int?)args.NewValue));

    /// <summary>Identifies the <see cref="NavigationTransitions"/> dependency property.</summary>
    public static readonly DependencyProperty NavigationTransitionsProperty = DependencyProperty.Register(
        nameof(NavigationTransitions),
        typeof(TransitionCollection),
        typeof(ViewModelRoutedViewHost),
        new(null));

    /// <summary>Whether the host has released its resources.</summary>
    private RoutedHostState _state;

    /// <summary>Initializes a new instance of the <see cref="ViewModelRoutedViewHost"/> class.</summary>
    public ViewModelRoutedViewHost()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        SetValue(NavigationTransitionsProperty, new TransitionCollection { new EntranceThemeTransition() });
    }

    /// <summary>Gets or sets the locator for requests that supply a view model without a resolved view.</summary>
    public IViewLocator? ViewLocator { get; set; } = AppLocator.Current.GetService<IViewLocator>();

    /// <inheritdoc/>
    public bool? CanNavigateBack
    {
        get => (bool?)GetValue(CanNavigateBackProperty);
        set => SetValue(CanNavigateBackProperty, value);
    }

    /// <inheritdoc/>
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <inheritdoc/>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

    /// <inheritdoc/>
    public string HostName
    {
        get => (string)GetValue(HostNameProperty);
        set => SetValue(HostNameProperty, value);
    }

    /// <inheritdoc/>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the most entries this host keeps in its history, the one on screen included.</summary>
    /// <value>The limit, or null, the default, to follow <see cref="RoutedNavigationEngine.DefaultMaximumHistoryDepth"/>.
    /// Zero or less keeps every entry. A new limit applies from the next navigation.</value>
    public int? MaximumHistoryDepth
    {
        get => (int?)GetValue(MaximumHistoryDepthProperty);
        set => SetValue(MaximumHistoryDepthProperty, value);
    }

    /// <summary>Gets the observable list of view model types in the route history.</summary>
    /// <remarks>Use the host navigation and history methods to update the journal.</remarks>
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <summary>Gets the WinUI transitions used for routed content. The default is an entrance transition.</summary>
    public TransitionCollection? NavigationTransitions => (TransitionCollection?)GetValue(NavigationTransitionsProperty);

    /// <inheritdoc/>
    public bool RequiresSetup => !_state.IsDisposed;

    /// <inheritdoc/>
    bool IRoutedNavigationSurface.HasContent => Content is not null;

    /// <inheritdoc/>
    string IViewModelRoutedViewHost.Name
    {
        // A lookup by name reads every registered host, and WinUI forbids reading one that lives on another UI thread.
        get => DispatcherQueue.HasThreadAccess ? Name : string.Empty;
        set => Name = value;
    }

    /// <summary>Gets the engine that runs navigation for this host.</summary>
    private RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <inheritdoc/>
    public void Setup()
    {
        ObjectDisposedExceptionHelper.ThrowIf(_state.IsDisposed, this);
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(HostName);
        Engine.Setup(observeOnMainThread: false);
    }

    /// <inheritdoc/>
    void IRoutedNavigationSurface.Show(IViewFor view, NavigationType navigationType)
    {
        ContentTransitions = view is INavigationAnimationPreference { AnimatesNavigation: false } ? null : NavigationTransitions;
        Content = view;
    }

    /// <inheritdoc/>
    void IRoutedNavigationSurface.UpdateBackState(bool hasPreviousEntry) => CanNavigateBack = CanGoBack(NavigateBackIsEnabled, hasPreviousEntry);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IRxObject? IRoutedNavigationSurface.ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) =>
        recorded;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IViewFor? IRoutedNavigationSurface.ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;

    /// <inheritdoc/>
    public void ClearHistory()
    {
        Engine.ClearHistory();
        Engine.PublishBackState();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => NavigateTyped(viewModel, contract, parameter, resetHistory: false);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateUntyped(viewModel, contract, parameter, resetHistory: false);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(NavigationResolution resolution) => NavigateResolved(resolution, resetHistory: false);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject => NavigateTyped(viewModel, contract, parameter, resetHistory: true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) =>
        NavigateUntyped(viewModel, contract, parameter, resetHistory: true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(NavigationResolution resolution) => NavigateResolved(resolution, resetHistory: true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter = null) => Engine.NavigateBack(parameter);

    /// <inheritdoc/>
    /// <remarks>Called from another thread, it runs later on the host's own thread.</remarks>
    public void Refresh()
    {
        // A back navigation refreshes every registered host, and another window can run on another UI thread.
        if (!DispatcherQueue.HasThreadAccess)
        {
            // Queue the engine, not this control: CsWinRT fails to convert a delegate that targets a WinRT object.
            _ = DispatcherQueue.TryEnqueue(Engine.Refresh);
            return;
        }

        Engine.Refresh();
    }

    /// <summary>Unregisters the host and releases the navigation journal and subscriptions.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Determines whether the host offers back navigation.</summary>
    /// <param name="navigateBackIsEnabled">Whether back navigation is permitted. Null does not permit it.</param>
    /// <param name="hasPreviousEntry">Whether the history holds an earlier entry.</param>
    /// <returns><see langword="true"/> if the host can navigate back.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool CanGoBack(bool? navigateBackIsEnabled, bool hasPreviousEntry) => navigateBackIsEnabled == true && hasPreviousEntry;

    /// <summary>Rejects a resolved view that WinUI cannot display.</summary>
    /// <param name="view">The resolved view, or null when none was found.</param>
    /// <exception cref="ArgumentException">The resolved view is not a WinUI element.</exception>
    internal static void ThrowIfNotElement(IViewFor? view)
    {
        if (view is null or UIElement)
        {
            return;
        }

        throw new ArgumentException("The resolved view must be a WinUI UIElement.", nameof(view));
    }

    /// <summary>Disconnects the route without disposing the visible view or its history.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Unregister() => Engine.Unregister();

    /// <summary>Releases the host's navigation resources.</summary>
    /// <param name="disposing">Whether managed resources should be disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || _state.IsDisposed)
        {
            return;
        }

        _state = _state with { IsDisposed = true };
        Engine.Dispose();
        NavigationStack.Clear();
        Content = null;
    }

    /// <summary>Resolves a view from a statically known view model type.</summary>
    /// <typeparam name="TViewModel">The concrete view model type.</typeparam>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The registered view contract.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    private void NavigateTyped<TViewModel>(TViewModel viewModel, string? contract, object? parameter, bool resetHistory)
        where TViewModel : class, IRxObject
    {
        ArgumentExceptionHelper.ThrowIfNull(viewModel);
        NavigateCore(viewModel, HostViewResolver.Resolve(ViewLocator, viewModel, contract), parameter, resetHistory);
    }

    /// <summary>Resolves a view using the runtime type of a supplied view model.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="contract">The registered view contract.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    private void NavigateUntyped(IRxObject viewModel, string? contract, object? parameter, bool resetHistory)
    {
        ArgumentExceptionHelper.ThrowIfNull(viewModel);
        NavigateCore(viewModel, HostViewResolver.ResolveRuntime(ViewLocator, viewModel, contract), parameter, resetHistory);
    }

    /// <summary>Starts a request that already contains a resolved WinUI view.</summary>
    /// <param name="resolution">The resolved view model and view.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    private void NavigateResolved(NavigationResolution resolution, bool resetHistory)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        NavigateCore(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory);
    }

    /// <summary>Publishes a pending request and serializes navigation initiated by notification handlers.</summary>
    /// <param name="viewModel">The destination view model.</param>
    /// <param name="view">The resolved view.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <param name="resetHistory">Whether to replace the history on success.</param>
    /// <exception cref="ArgumentException">The resolved view is not a WinUI element.</exception>
    private void NavigateCore(IRxObject viewModel, IViewFor? view, object? parameter, bool resetHistory)
    {
        ThrowIfNotElement(view);
        Engine.Navigate(viewModel, view, parameter, resetHistory);
    }
}
