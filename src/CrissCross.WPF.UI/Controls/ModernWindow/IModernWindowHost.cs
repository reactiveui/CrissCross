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

/// <summary>What <see cref="ModernWindows"/> needs from a window.</summary>
internal interface IModernWindowHost : IModernWindow
{
    /// <summary>Gets or sets the values that change while the window is in use.</summary>
    ModernWindowState ShellState { get; set; }

    /// <summary>Gets or sets a value indicating whether the application bar stays open.</summary>
    new bool AppBarIsSticky { get; set; }

    /// <summary>Gets the items on the left of the application bar.</summary>
    ObservableCollection<FrameworkElement> AppBarLeft { get; }

    /// <summary>Gets the items on the right of the application bar.</summary>
    ObservableCollection<FrameworkElement> AppBarRight { get; }

    /// <summary>Gets the items on the left of the navigation bar.</summary>
    ObservableCollection<FrameworkElement> NavBarLeft { get; }

    /// <summary>Gets the items of the navigation bar.</summary>
    ObservableCollection<FrameworkElement> NavBar { get; }

    /// <summary>Gets the items of the main menu.</summary>
    ObservableCollection<FrameworkElement> MainMenu { get; }

    /// <summary>Gets a value indicating whether the application bar can be shown.</summary>
    bool AppBarEnabled { get; }

    /// <summary>Gets or sets the command that navigates back.</summary>
    new ICommand BrowseBack { get; set; }

    /// <summary>Gets the busy calls of the window and the signals that report them.</summary>
    ModernWindowBusy Busy { get; }
}
