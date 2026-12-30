// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>A WinUI window whose content is supplied by a CrissCross routed view host.</summary>
[DebuggerDisplay("NavigationWindow: {HostName}")]
public partial class NavigationWindow : Window, INavigationHostWindow, IActivatableView, ICanActivate, IDisposable
{
    /// <summary>Initializes a new instance of the <see cref="NavigationWindow"/> class.</summary>
    public NavigationWindow()
    {
        NavigationFrame = NavigationWindowLifetime.CreateFrame();
        Content = NavigationFrame;
        Activated += OnWindowActivated;
        Closed += OnWindowClosed;
    }

    /// <inheritdoc/>
    string ISetNavigation.Name => RouteName;

    /// <inheritdoc/>
    string IUseNavigation.Name => RouteName;

    /// <inheritdoc/>
    string? INavigationHostWindow.Name => RouteName;

    /// <inheritdoc/>
    string IUseHostedNavigation.Name => RouteName;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Activated => _activated;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Deactivated => _deactivated;

    /// <summary>Gets the host name, or the generated name the window registers under on first activation.</summary>
    private string RouteName => NavigationWindowLifetime.RouteName(NavigationFrame);

    /// <summary>Closes the window and releases the navigation and activation resources.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Publishes a change of activation state, and registers the host on activation.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isActive">Whether the window is now active.</param>
    internal static void ApplyActivation(NavigationWindow window, bool isActive)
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
    internal static void CompleteClose(NavigationWindow window, bool isCanceled)
    {
        if (isCanceled)
        {
            return;
        }

        window._state = window._state with { IsClosed = true };
        window.Dispose(disposing: true);
    }

    /// <summary>Runs before ReactiveUI publishes the activation of this window.</summary>
    protected virtual void OnActivated() { }
}
