// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The parts of a title bar that decide which part of the window frame a position is.</summary>
/// <param name="Bar">The title bar.</param>
/// <param name="Icon">The icon, or null when the template has none.</param>
/// <param name="IconIsSystemMenu">Whether the icon stands for the system menu.</param>
/// <param name="Header">The header content.</param>
/// <param name="TitleContent">The title content.</param>
internal readonly record struct TitleBarFrameParts(UIElement Bar, UIElement? Icon, bool IconIsSystemMenu, object? Header, object? TitleContent);
