// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="SquareSlider"/> that change.</summary>
internal readonly record struct SquareSliderState
{
    /// <summary>Gets the template part that shows the colors.</summary>
    internal Microsoft.UI.Xaml.Controls.Image? Image { get; init; }

    /// <summary>Gets the template part that takes the pointer input.</summary>
    internal FrameworkElement? Surface { get; init; }

    /// <summary>Gets the template part that moves the marker.</summary>
    internal TranslateTransform? HeadOffset { get; init; }

    /// <summary>Gets a value indicating whether the user drags the marker.</summary>
    internal bool IsDragging { get; init; }
}
