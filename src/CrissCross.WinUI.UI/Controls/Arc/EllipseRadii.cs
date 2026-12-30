// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The two radii of an ellipse.</summary>
/// <param name="Horizontal">The horizontal radius.</param>
/// <param name="Vertical">The vertical radius.</param>
internal readonly record struct EllipseRadii(double Horizontal, double Vertical);
