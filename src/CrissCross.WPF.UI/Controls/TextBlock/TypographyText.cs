// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The behavior the themed text blocks share.</summary>
internal static class TypographyText
{
    /// <summary>The metadata of the typography level.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata FontTypographyMetadata() => new(FontTypography.Body, OnFontTypographyChanged);

    /// <summary>The metadata of the theme color.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata AppearanceMetadata() => new(TextColor.Primary, OnAppearanceChanged);

    /// <summary>Takes the style of the new typography level.</summary>
    /// <param name="d">The text.</param>
    /// <param name="args">The change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnFontTypographyChanged(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((FrameworkElement)d).SetResourceReference(FrameworkElement.StyleProperty, ((FontTypography)args.NewValue).ToResourceValue());

    /// <summary>Takes the brush of the new theme color.</summary>
    /// <param name="d">The text.</param>
    /// <param name="args">The change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnAppearanceChanged(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((FrameworkElement)d).SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, ((TextColor)args.NewValue).ToResourceValue());
}
