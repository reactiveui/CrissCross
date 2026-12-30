// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="CurrentWindow">The window that hosts this title bar.</param>
/// <param name="ListenedWindow">The window whose state changes are being followed, or null while unloaded.</param>
/// <param name="WindowSource">The message source the hook is attached to, or null while unloaded.</param>
/// <param name="WindowHook">The attached hook, kept so that it can be removed.</param>
/// <param name="Icon">The template presenter for the window icon.</param>
internal readonly record struct TitleBarState(
    System.Windows.Window CurrentWindow,
    System.Windows.Window? ListenedWindow,
    HwndSource? WindowSource,
    HwndSourceHook? WindowHook,
    ContentPresenter? Icon);
