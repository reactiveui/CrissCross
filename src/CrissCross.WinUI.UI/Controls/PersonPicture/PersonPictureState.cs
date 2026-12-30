// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="PersonPicture"/> that change.</summary>
internal readonly record struct PersonPictureState
{
    /// <summary>Gets the template element that displays the initials.</summary>
    internal Microsoft.UI.Xaml.Controls.TextBlock? InitialsTextBlock { get; init; }

    /// <summary>Gets the template element that stands for one person.</summary>
    internal FrameworkElement? ContactIcon { get; init; }

    /// <summary>Gets the template element that stands for a group.</summary>
    internal FrameworkElement? PeopleIcon { get; init; }

    /// <summary>Gets the template element that displays the badge count.</summary>
    internal Microsoft.UI.Xaml.Controls.TextBlock? BadgeNumberTextBlock { get; init; }

    /// <summary>Gets the template icon that displays a badge glyph.</summary>
    internal Microsoft.UI.Xaml.Controls.FontIcon? BadgeGlyphIcon { get; init; }

    /// <summary>Gets the brush used to fill the badge with an image.</summary>
    internal ImageBrush? BadgeImageBrush { get; init; }

    /// <summary>Gets the template ellipse used to draw the badge.</summary>
    internal Ellipse? BadgingEllipse { get; init; }

    /// <summary>Gets the template ellipse behind the badge.</summary>
    internal Ellipse? BadgingBackgroundEllipse { get; init; }

    /// <summary>Gets the initials derived from the display name, used when explicit initials are empty.</summary>
    internal string? DisplayNameInitials { get; init; }
}
