// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Whether a control is copying a value between its own properties, so that the copy does not start another. Used on the UI thread only.</summary>
/// <param name="IsUpdating">Whether a copy is under way.</param>
internal readonly record struct UpdateState(bool IsUpdating);
