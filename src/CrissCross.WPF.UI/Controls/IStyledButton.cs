// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A CrissCross button that has an appearance, an icon and its own pointer and pressed brushes.</summary>
public interface IStyledButton : IAppearanceControl, IIconControl
{
    /// <summary>Gets or sets the background while the pointer is over the button.</summary>
    Brush MouseOverBackground { get; set; }

    /// <summary>Gets or sets the border while the pointer is over the button.</summary>
    Brush MouseOverBorderBrush { get; set; }

    /// <summary>Gets or sets the foreground while the button is pressed.</summary>
    Brush PressedForeground { get; set; }

    /// <summary>Gets or sets the background while the button is pressed.</summary>
    Brush PressedBackground { get; set; }

    /// <summary>Gets or sets the border while the button is pressed.</summary>
    Brush PressedBorderBrush { get; set; }

    /// <summary>Gets or sets how round the corners are.</summary>
    CornerRadius CornerRadius { get; set; }
}
