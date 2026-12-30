// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A button with an icon, an appearance and its own brushes for the pointer-over and pressed states.</summary>
public interface IInteractiveButton : IAppearanceControl, IIconControl
{
    /// <summary>Gets or sets the background while the pointer is over the button.</summary>
    IBrush? MouseOverBackground { get; set; }

    /// <summary>Gets or sets the border brush while the pointer is over the button.</summary>
    IBrush? MouseOverBorderBrush { get; set; }

    /// <summary>Gets or sets the foreground while the pointer is over the button.</summary>
    IBrush? MouseOverForeground { get; set; }

    /// <summary>Gets or sets the foreground while the button is pressed.</summary>
    IBrush? PressedForeground { get; set; }

    /// <summary>Gets or sets the background while the button is pressed.</summary>
    IBrush? PressedBackground { get; set; }

    /// <summary>Gets or sets the border brush while the button is pressed.</summary>
    IBrush? PressedBorderBrush { get; set; }

    /// <summary>Gets or sets how far the corners are rounded.</summary>
    CornerRadius CornerRadius { get; set; }
}
