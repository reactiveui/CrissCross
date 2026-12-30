// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.System;
using Windows.UI.Core;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="ModernWindowChrome"/> that change.</summary>
internal readonly record struct ModernWindowChromeState
{
    /// <summary>Gets the regions that tell Windows which parts of the drag area receive ordinary input.</summary>
    internal TitleBarRegions? Regions { get; init; }

    /// <summary>Gets the area that moves the window.</summary>
    internal FrameworkElement? DragArea { get; init; }

    /// <summary>Gets the frame of the window.</summary>
    internal AppWindow? AppWindow { get; init; }

    /// <summary>Gets the app bar.</summary>
    internal FrameworkElement? AppBar { get; init; }

    /// <summary>Gets the logo in the top right corner.</summary>
    internal FrameworkElement? Logo { get; init; }

    /// <summary>Gets a value indicating whether the app bar is open.</summary>
    internal bool IsAppBarOpen { get; init; }

    /// <summary>Gets a value indicating whether the window is active.</summary>
    internal bool IsActive { get; init; }
}
