// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.WPF.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.WPF.UI.Controls.AppBarIcons;
#else
using AppBarButton = CrissCross.WPF.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.WPF.UI.Controls.AppBarIcons;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>A settings button whose icon shows the current state of its action.</summary>
/// <param name="Button">The button.</param>
/// <param name="Icon">Gets the icon for the current state.</param>
[System.Diagnostics.DebuggerDisplay("SettingsActionButton: {ToString(),nq}")]
internal readonly record struct SettingsActionButton(AppBarButton Button, Func<AppBarIcons> Icon);
