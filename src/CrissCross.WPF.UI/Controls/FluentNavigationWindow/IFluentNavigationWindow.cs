// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A fluent window with a navigation frame and content around it.</summary>
public interface IFluentNavigationWindow : IFluentWindow, ISetNavigation, IUseNavigation
{
    /// <summary>Gets the route name of the window.</summary>
    new string? Name { get; }

    /// <summary>Gets the value of <c>CanNavigateBack</c>.</summary>
    IObservable<bool?> CanNavigateBack { get; }

    /// <summary>Gets or sets the value of <c>NavigateBackIsEnabled</c>.</summary>
    bool? NavigateBackIsEnabled { get; set; }

    /// <summary>Gets or sets the value of <c>TitleIcon</c>.</summary>
    ImageSource? TitleIcon { get; set; }

    /// <summary>Gets or sets the value of <c>TitleContent</c>.</summary>
    object? TitleContent { get; set; }

    /// <summary>Gets or sets the value of <c>TopContent</c>.</summary>
    object? TopContent { get; set; }

    /// <summary>Gets or sets the value of <c>BottomContent</c>.</summary>
    object? BottomContent { get; set; }

    /// <summary>Gets or sets the value of <c>LeftContent</c>.</summary>
    object? LeftContent { get; set; }

    /// <summary>Gets or sets the value of <c>RightContent</c>.</summary>
    object? RightContent { get; set; }

    /// <summary>Gets or sets the value of <c>TitleHeader</c>.</summary>
    object? TitleHeader { get; set; }

    /// <summary>Gets or sets the value of <c>ShowMaximize</c>.</summary>
    bool ShowMaximize { get; set; }

    /// <summary>Gets or sets the value of <c>ShowMinimize</c>.</summary>
    bool ShowMinimize { get; set; }

    /// <summary>Gets or sets the value of <c>ShowHelp</c>.</summary>
    bool ShowHelp { get; set; }

    /// <summary>Gets or sets the value of <c>ShowClose</c>.</summary>
    bool ShowClose { get; set; }

    /// <summary>Gets the value of <c>NavigationFrame</c>.</summary>
    ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets or sets the value of <c>Transition</c>.</summary>
    TransitionType Transition { get; set; }
}
