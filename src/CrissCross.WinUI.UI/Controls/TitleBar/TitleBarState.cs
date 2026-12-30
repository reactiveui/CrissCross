// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Designer;
#else
using CrissCross.WinUI.UI.Designer;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TitleBar"/> that change.</summary>
internal readonly record struct TitleBarState
{
    /// <summary>Gets the window that shows this title bar.</summary>
    internal Microsoft.UI.Xaml.Window? Window { get; init; }

    /// <summary>Gets the frame of the window.</summary>
    internal AppWindow? AppWindow { get; init; }

    /// <summary>Gets the element that shows the icon.</summary>
    internal FrameworkElement? Icon { get; init; }

    /// <summary>Gets the icon and the title.</summary>
    internal FrameworkElement? TitlePanel { get; init; }

    /// <summary>Gets the help button.</summary>
    internal TitleBarButton? HelpButton { get; init; }

    /// <summary>Gets the minimize button.</summary>
    internal TitleBarButton? MinimizeButton { get; init; }

    /// <summary>Gets the button that maximizes and restores.</summary>
    internal TitleBarButton? MaximizeButton { get; init; }

    /// <summary>Gets the close button.</summary>
    internal TitleBarButton? CloseButton { get; init; }
}
