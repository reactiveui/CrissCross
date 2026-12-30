// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The template parts of a square slider.</summary>
/// <param name="Canvas">The canvas that receives pointer input, or <see langword="null"/> when the template has none.</param>
/// <param name="Thumb">The element that marks the selected point, or <see langword="null"/> when the template has none.</param>
internal readonly record struct SquareSliderState(global::Avalonia.Controls.Canvas? Canvas, global::Avalonia.Controls.Border? Thumb);
