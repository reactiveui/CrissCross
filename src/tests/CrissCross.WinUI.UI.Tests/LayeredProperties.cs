// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The dependency properties of one layered button.</summary>
/// <param name="CornerRadius1">The property of the outer corners.</param>
/// <param name="CornerRadius2">The property of the inner corners.</param>
/// <param name="FocusBorderThickness">The property of the outline.</param>
/// <param name="FocusBrush">The property of the brush of the outline.</param>
/// <param name="GlareBrush">The property of the glare.</param>
/// <param name="MinorBorderBrush1">The property of the brush of the inner border.</param>
/// <param name="MinorBorderThickness1">The property of the inner border.</param>
internal sealed record LayeredProperties(
    DependencyProperty CornerRadius1,
    DependencyProperty CornerRadius2,
    DependencyProperty FocusBorderThickness,
    DependencyProperty FocusBrush,
    DependencyProperty GlareBrush,
    DependencyProperty MinorBorderBrush1,
    DependencyProperty MinorBorderThickness1);
