// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Hosts view model navigation in a window with a title bar and optional content around the frame.</summary>
/// <seealso cref="FluentWindow" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[Microsoft.UI.Xaml.Markup.ContentProperty(Name = nameof(Content))]
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public partial class FluentNavigationWindow : Microsoft.UI.Xaml.Window, IFluentWindow, ISetNavigation, IUseNavigation, IActivatableView, ICanActivate, IDisposable
{
    /// <summary>Publishes when the window becomes active.</summary>
    private readonly Signal<Unit> _activated = new();

    /// <summary>Publishes when the window loses activation.</summary>
    private readonly Signal<Unit> _deactivated = new();

    /// <summary>The values that change.</summary>
    private FluentNavigationWindowState _state;

    /// <summary>What has happened to the window.</summary>
    private FluentWindowState _fluent;

    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindow"/> class.</summary>
    public FluentNavigationWindow()
    {
        Root = new();
        NavigationFrame = FluentNavigationWindows.Open(Root, Frame);
        Root.Loaded += OnChromeLoaded;
        Activated += OnWindowActivated;

        // A handler of Closed can still keep the window open.
        AppWindow.Destroying += OnWindowDestroying;
    }

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Activated => _activated;

    /// <inheritdoc/>
    IObservable<Unit> ICanActivate.Deactivated => _deactivated;

    /// <summary>Gets the control at the root of the window.</summary>
    private FluentNavigationWindowChrome Root { get; }

    /// <inheritdoc/>
    string ICanShowMessages.Owner => Name;

    /// <summary>Closes the window and releases the frame and the activation streams.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs before ReactiveUI publishes the activation of this window.</summary>
    protected virtual void OnActivated()
    {
    }

    /// <summary>Releases the navigation frame and the activation streams.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected virtual void Dispose(bool disposing) =>
        FluentNavigationWindows.Release(this, NavigationFrame, ref _state, _activated, _deactivated, OnWindowActivated, disposing);

    /// <summary>Follows the activation of the window.</summary>
    /// <param name="sender">The window raising the event.</param>
    /// <param name="args">The native activation state.</param>
    private void OnWindowActivated(object sender, WindowActivatedEventArgs args)
    {
        var isActive = args.WindowActivationState != WindowActivationState.Deactivated;
        if (!FluentNavigationWindows.TryActivate(this, NavigationFrame, Name, ref _state, isActive, _deactivated))
        {
            return;
        }

        OnActivated();
        _activated.OnNext(Unit.Default);
    }

    /// <summary>Releases the frame and the activation streams.</summary>
    /// <param name="sender">The frame of the window.</param>
    /// <param name="args">The event has no data.</param>
    private void OnWindowDestroying(Microsoft.UI.Windowing.AppWindow sender, object args)
    {
        _state = _state with { Closed = true };
        Dispose(disposing: true);
    }
}
