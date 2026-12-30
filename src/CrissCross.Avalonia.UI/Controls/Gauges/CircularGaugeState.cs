// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The template parts of a circular gauge. Each is <see langword="null"/> until the template provides it.</summary>
/// <param name="ScaleCanvas">The canvas that holds the scale.</param>
/// <param name="Pointer">The pointer.</param>
/// <param name="PointerCap">The cap at the pivot of the pointer.</param>
internal readonly record struct CircularGaugeState(
    global::Avalonia.Controls.Canvas? ScaleCanvas,
    global::Avalonia.Controls.Shapes.Path? Pointer,
    global::Avalonia.Controls.Shapes.Ellipse? PointerCap);
