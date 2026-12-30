// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The members of a themed text control that the shared text behaviour uses.</summary>
internal interface ITypographyTextHost : ITypographyText
{
    /// <summary>Gets the element that carries the typography style and the plain text.</summary>
    Microsoft.UI.Xaml.Controls.TextBlock StyledText { get; }

    /// <summary>Gets the element that the template shows.</summary>
    FrameworkElement TextElement { get; }

    /// <summary>Gets or sets the part of the template that holds the element.</summary>
    ContentPresenter? TextPresenter { get; set; }

    /// <summary>Gives the text element the font of the control.</summary>
    void ApplyFont();
}
