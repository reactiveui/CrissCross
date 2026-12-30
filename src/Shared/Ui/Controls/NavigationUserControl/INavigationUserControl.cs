// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using static ReactiveUI.Reactive.TransitioningContentControl;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using static ReactiveUI.TransitioningContentControl;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A control that hosts a navigation region.</summary>
public interface INavigationUserControl : ISetNavigation, IUseNavigation
{
    /// <summary>Gets the name of the control, which names its navigation host.</summary>
    new string? Name { get; }

    /// <summary>Gets the stream that reports whether the host can navigate back.</summary>
    IObservable<bool?> CanNavigateBack { get; }

    /// <summary>Gets or sets the back navigation setting of the host.</summary>
    bool? NavigateBackIsEnabled { get; set; }

    /// <summary>Gets the host the control navigates in, once it has loaded.</summary>
    ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets or sets the transition between views.</summary>
    TransitionType Transition { get; set; }
}
