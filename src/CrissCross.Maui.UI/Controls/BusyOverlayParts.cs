// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>The template parts of a busy overlay that it updates.</summary>
/// <param name="Activity">The activity indicator.</param>
internal readonly record struct BusyOverlayParts(ActivityIndicator Activity);
