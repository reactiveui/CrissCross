// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Hosts view model navigation in a window that has a view model of its own.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
/// <seealso cref="FluentNavigationWindow" />
/// <seealso cref="IViewFor&lt;TViewModel&gt;" />
[Microsoft.UI.Xaml.Markup.ContentProperty(Name = nameof(Content))]
[DebuggerDisplay("{GetType().Name,nq}: {BindingRoot}")]
public partial class FluentNavigationWindow<TViewModel> : Microsoft.UI.Xaml.Window, IFluentWindow, ISetNavigation, IUseNavigation, ICanActivate, IDisposable, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Publishes when the window becomes active.</summary>
    private readonly Signal<Unit> _activated = new();

    /// <summary>Publishes when the window loses activation.</summary>
    private readonly Signal<Unit> _deactivated = new();

    /// <summary>The values that change.</summary>
    private FluentNavigationWindowState _state;

    /// <summary>What has happened to the window.</summary>
    private FluentWindowState _fluent;

    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindow{TViewModel}"/> class.</summary>
    public FluentNavigationWindow()
    {
        Root = new();
        NavigationFrame = FluentNavigationWindows.Open(Root, Frame);
        Root.Loaded += OnChromeLoaded;
        Activated += OnWindowActivated;

        // A handler of Closed can still keep the window open.
        AppWindow.Destroying += OnWindowDestroying;
    }

    /// <summary>Gets the view model for bindings.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <summary>Gets or sets the view model. It is also the data context of the window's content.</summary>
    /// <remarks>If none is set, the first activation gets one from the service locator or creates it.</remarks>
    public TViewModel? ViewModel
    {
        get => Root.DataContext as TViewModel;
        set => Root.DataContext = value;
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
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
    protected virtual void OnActivated() => ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();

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
