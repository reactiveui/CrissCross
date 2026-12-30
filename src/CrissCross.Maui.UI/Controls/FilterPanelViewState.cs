// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>What changes as a data filter panel is used.</summary>
/// <param name="ApplyHandler">The weak handler on the apply command, or <see langword="null"/> when none is attached.</param>
/// <param name="AppliedSearchText">The search text last loaded or sent.</param>
/// <param name="IsUnloaded">Whether the panel is unloaded.</param>
/// <param name="IsLoading">Whether a filter state is being loaded.</param>
internal readonly record struct FilterPanelViewState(EventHandler? ApplyHandler, string? AppliedSearchText, bool IsUnloaded, bool IsLoading);
