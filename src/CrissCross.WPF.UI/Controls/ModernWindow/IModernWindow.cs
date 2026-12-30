// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using ReactiveUI.Hosting.Extensions.Wpf;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using StringReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Windows.Visibility>;
#else
using StringReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<string>;
using VisibilityReplaySignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Windows.Visibility>;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A window with a navigation frame, a navigation bar, an application bar and a busy indicator.</summary>
public interface IModernWindow : INavigationHostWindow, IWpfShell, IListenForMessages, ICanShowMessages, IHaveAppBar, IDisposable
{
    /// <summary>Gets the route name of the window.</summary>
    new string? Name { get; }

    /// <summary>Gets the calls that are keeping the window busy, with their messages.</summary>
    Dictionary<string, string> BusyCalls { get; }

    /// <summary>Gets a value indicating whether the window has been disposed.</summary>
    bool IsDisposed { get; }

    /// <summary>Gets or sets the command that navigates back.</summary>
    ICommand BrowseBack { get; set; }

    /// <summary>Runs when the theme changes.</summary>
    /// <param name="theme">The name of the theme.</param>
    void ThemeChanged(string theme);
}
