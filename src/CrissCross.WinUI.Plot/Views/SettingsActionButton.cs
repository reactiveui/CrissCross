// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.WinUI.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.WinUI.UI.Controls.AppBarIcons;
#else
using AppBarButton = CrissCross.WinUI.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.WinUI.UI.Controls.AppBarIcons;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>A button of the plot settings whose icon shows a state, with the way to read that state.</summary>
/// <param name="Button">The button.</param>
/// <param name="Icon">Gets the icon for the current state.</param>
[System.Diagnostics.DebuggerDisplay("SettingsActionButton: {ToString(),nq}")]
internal readonly record struct SettingsActionButton(AppBarButton Button, Func<AppBarIcons> Icon);
