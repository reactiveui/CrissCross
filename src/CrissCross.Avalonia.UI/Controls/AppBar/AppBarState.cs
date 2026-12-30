// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What an application bar listens to.</summary>
/// <param name="TopLevel">The window that reports clicks outside the bar, while the bar is in one.</param>
internal readonly record struct AppBarState(global::Avalonia.Controls.TopLevel? TopLevel);
