// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A color at a position along a brush.</summary>
/// <param name="Offset">The position from 0 to 1.</param>
/// <param name="Color">The color.</param>
internal readonly record struct BrushStop(double Offset, Color Color);
