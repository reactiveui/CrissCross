// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>A navigation window with a strongly typed ReactiveUI view model.</summary>
/// <typeparam name="TViewModel">The type of the window's view model.</typeparam>
/// <remarks>
/// It behaves as <see cref="NavigationWindow"/> does, and takes its view model from the service locator, or creates
/// one, when it is activated.
/// </remarks>
[DebuggerDisplay("NavigationWindow: {BindingRoot}")]
public partial class NavigationWindow<TViewModel> : Window, INavigationHostWindow, ICanActivate, IDisposable, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Initializes a new instance of the <see cref="NavigationWindow{TViewModel}"/> class.</summary>
    public NavigationWindow()
    {
        NavigationFrame = NavigationWindowLifetime.CreateFrame();
        Content = NavigationFrame;
        Activated += OnWindowActivated;
        Closed += OnWindowClosed;
    }

    /// <summary>Gets the window view model used as the binding root.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TViewModel? ViewModel
    {
        get => NavigationFrame.DataContext as TViewModel;
        set => NavigationFrame.DataContext = value;
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    /// <inheritdoc/>
    string ISetNavigation.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    string IUseNavigation.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    string? INavigationHostWindow.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    string IUseHostedNavigation.Name => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Activated => _activated;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Deactivated => _deactivated;

    /// <summary>Closes the window and releases the navigation and activation resources.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Publishes a change of activation state, and registers the host on activation.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isActive">Whether the window is now active.</param>
    internal static void ApplyActivation(NavigationWindow<TViewModel> window, bool isActive)
    {
        if (!NavigationWindowLifetime.TryActivate(window, window.NavigationFrame, ref window._state, isActive, window._deactivated))
        {
            return;
        }

        window.OnActivated();
        window._activated.OnNext(Unit.Default);
    }

    /// <summary>Releases the window's resources once a close has gone ahead.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isCanceled">Whether a handler canceled the close.</param>
    internal static void CompleteClose(NavigationWindow<TViewModel> window, bool isCanceled)
    {
        if (isCanceled)
        {
            return;
        }

        window._state = window._state with { IsClosed = true };
        window.Dispose(disposing: true);
    }

    /// <summary>Supplies the view model before ReactiveUI publishes the activation of this window.</summary>
    protected virtual void OnActivated() => ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();
}
