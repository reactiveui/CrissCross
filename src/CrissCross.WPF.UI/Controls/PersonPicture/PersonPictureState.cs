// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Shapes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="InitialsTextBlock">The template element that displays the initials.</param>
/// <param name="BadgeNumberTextBlock">The template element that displays the badge count.</param>
/// <param name="BadgeGlyphIcon">The template icon that displays a badge glyph.</param>
/// <param name="BadgeImageBrush">The brush used to fill the badge with an image.</param>
/// <param name="BadgingEllipse">The template ellipse used to draw the badge.</param>
/// <param name="BadgingBackgroundEllipse">The template ellipse behind the badge.</param>
/// <param name="DisplayNameInitials">The initials derived from the display name, used when explicit initials are empty.</param>
internal readonly record struct PersonPictureState(
    System.Windows.Controls.TextBlock? InitialsTextBlock,
    System.Windows.Controls.TextBlock? BadgeNumberTextBlock,
    FontIcon? BadgeGlyphIcon,
    ImageBrush? BadgeImageBrush,
    Ellipse? BadgingEllipse,
    Ellipse? BadgingBackgroundEllipse,
    string? DisplayNameInitials);
