// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Media.Animation;

#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<Microsoft.UI.Xaml.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Hosts view model navigation in a window with a navigation bar, a menu and an app bar.</summary>
/// <remarks>Restyle it through <see cref="ModernWindowChrome"/>. The window shows its own content, so add elements through its properties.</remarks>
/// <seealso cref="IModernWindow" />
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public partial class ModernWindow : Window, IModernWindow, IActivatableView, ICanActivate
{
    /// <summary>What the window releases when it closes.</summary>
    private readonly ModernWindowResources _resources;

    /// <summary>The activation and close state of the window.</summary>
    private NavigationWindowState _lifetime;

    /// <summary>The values that change.</summary>
    private ModernWindowState _state;

    /// <summary>Initializes a new instance of the <see cref="ModernWindow"/> class.</summary>
    public ModernWindow()
    {
        NavigationFrame = NavigationWindowLifetime.CreateFrame();
        Activated += OnWindowActivated;
        Closed += OnWindowClosed;
        _resources = ModernWindows.Open(this, Chrome, Frame, NavigationFrame, BusyCalls);
        Activated += OnActivationChanged;
    }

    /// <summary>Publishes a change of activation state, and registers the host on activation.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isActive">Whether the window is now active.</param>
    internal static void ApplyActivation(ModernWindow window, bool isActive)
    {
        if (!NavigationWindowLifetime.TryActivate(window, window.NavigationFrame, ref window._lifetime, isActive, window._resources.Deactivated))
        {
            return;
        }

        window.OnActivated();
        window._resources.Activated.OnNext(Unit.Default);
    }

    /// <summary>Releases the window's resources once a close has gone ahead.</summary>
    /// <param name="window">The window.</param>
    /// <param name="isCanceled">Whether a handler canceled the close.</param>
    internal static void CompleteClose(ModernWindow window, bool isCanceled)
    {
        if (isCanceled)
        {
            return;
        }

        window._lifetime = window._lifetime with { IsClosed = true };
        window.Dispose(disposing: true);
    }

    /// <summary>Runs before ReactiveUI publishes the activation of this window.</summary>
    protected virtual void OnActivated()
    {
    }
}
