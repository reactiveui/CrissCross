// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The typography properties, shared with the CrissCross TextBlock.</content>
public partial class BBCodeBlock : ITypographyText
{
    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly DependencyProperty FontTypographyProperty = TextBlock.FontTypographyProperty.AddOwner(
        typeof(BBCodeBlock),
        TypographyText.FontTypographyMetadata());

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = TextBlock.AppearanceProperty.AddOwner(
        typeof(BBCodeBlock),
        TypographyText.AppearanceMetadata());

    /// <summary>Gets or sets the typography level.</summary>
    public FontTypography FontTypography
    {
        get => (FontTypography)GetValue(FontTypographyProperty);
        set => SetValue(FontTypographyProperty, value);
    }

    /// <summary>Gets or sets the theme color of the text.</summary>
    public TextColor Appearance
    {
        get => (TextColor)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }
}
