// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>A color slider that shows a preview of the color along its track.</summary>
public interface IPreviewColorSlider : INotifyPropertyChanged
{
    /// <summary>Gets or sets the color that the preview is made from.</summary>
    ColorState CurrentColorState { get; set; }

    /// <summary>Gets or sets the small change, for bindings.</summary>
    double SmallChangeBindable { get; set; }

    /// <summary>Gets the gradient stops of the track.</summary>
    GradientStopCollection BackgroundGradient { get; }

    /// <summary>Gets or sets the brush of the left end of the track.</summary>
    SolidColorBrush LeftCapColor { get; set; }

    /// <summary>Gets or sets the brush of the right end of the track.</summary>
    SolidColorBrush RightCapColor { get; set; }
}
