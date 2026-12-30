// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>A slider whose gradient and end colors preview changes to a color component.</summary>
public interface IPreviewColorSlider : INotifyPropertyChanged
{
    /// <summary>Gets or sets the color used to draw the gradient. A change rebuilds the preview.</summary>
    ColorState CurrentColorState { get; set; }

    /// <summary>Gets or sets the small step in slider units.</summary>
    double SmallChangeBindable { get; set; }

    /// <summary>Gets the live collection of gradient stops in the slider track.</summary>
    GradientStopCollection BackgroundGradient { get; }

    /// <summary>Gets or sets the brush at the low end of the slider's color preview.</summary>
    SolidColorBrush LeftCapColor { get; set; }

    /// <summary>Gets or sets the brush at the high end of the slider's color preview.</summary>
    SolidColorBrush RightCapColor { get; set; }
}
