// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A button drawn with two border layers, a highlight and an outline for hover and focus.</summary>
public interface ILayeredButton
{
    /// <summary>Gets or sets the outer corner radii.</summary>
    CornerRadius CornerRadius1 { get; set; }

    /// <summary>Gets or sets the inner corner radii.</summary>
    CornerRadius CornerRadius2 { get; set; }

    /// <summary>Gets or sets the hover outline thickness, which also sets the focus outline.</summary>
    Thickness FocusBorderThickness { get; set; }

    /// <summary>Gets or sets the brush of the focus outline.</summary>
    Brush FocusBrush { get; set; }

    /// <summary>Gets or sets the brush of the highlight.</summary>
    Brush GlareBrush { get; set; }

    /// <summary>Gets or sets the brush of the inner border.</summary>
    Brush MinorBorderBrush1 { get; set; }

    /// <summary>Gets or sets the thickness of the inner border.</summary>
    Thickness MinorBorderThickness1 { get; set; }
}
