// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="RangeX">The upper limit for the horizontal selection coordinate.</param>
/// <param name="RangeY">The upper limit for the vertical selection coordinate.</param>
/// <param name="GradientBitmap">Stores the bitmap that displays the color gradient.</param>
internal readonly record struct SquareSliderState(
    double RangeX,
    double RangeY,
    WriteableBitmap? GradientBitmap);
