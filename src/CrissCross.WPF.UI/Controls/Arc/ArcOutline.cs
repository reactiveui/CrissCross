// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Everything the path of an arc depends on.</summary>
/// <param name="Size">The render size.</param>
/// <param name="StrokeThickness">The stroke thickness.</param>
/// <param name="StartAngle">The start angle.</param>
/// <param name="EndAngle">The end angle.</param>
/// <param name="IsLargeArc">Whether the larger sweep is drawn.</param>
/// <param name="SweepDirection">The direction of the sweep.</param>
internal readonly record struct ArcOutline(
    Size Size,
    double StrokeThickness,
    double StartAngle,
    double EndAngle,
    bool IsLargeArc,
    SweepDirection SweepDirection);
