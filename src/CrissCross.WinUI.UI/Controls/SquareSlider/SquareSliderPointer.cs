// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>What the position of the pointer does to a <see cref="SquareSlider"/>.</summary>
internal static class SquareSliderPointer
{
    /// <summary>Clamps the pointer to the square and scales its position to both selection ranges.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="position">The pointer position relative to the slider; its vertical axis points down.</param>
    internal static void Select(SquareSlider slider, Point position)
    {
        slider.HeadX = SquareGradient.GetCoordinate(position.X, slider.ActualWidth, slider.RangeX);
        slider.HeadY = SquareGradient.GetCoordinate(slider.ActualHeight - position.Y, slider.ActualHeight, slider.RangeY);
    }

    /// <summary>Selects the color at the pointer while the user drags.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="isDragging">Whether the user drags.</param>
    /// <param name="position">The pointer position relative to the slider.</param>
    /// <returns>True when the movement was used.</returns>
    internal static bool Move(SquareSlider slider, bool isDragging, Point position)
    {
        if (!isDragging)
        {
            return false;
        }

        Select(slider, position);
        return true;
    }
}
