// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Windows.UI.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#else
using CrissCross.WinUI.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The behaviour that the themed text controls share.</summary>
internal static class TypographyTexts
{
    /// <summary>The name of the part of the template that holds the text.</summary>
    internal const string PartTextHost = "PART_TextHost";

    /// <summary>Creates the element that carries the text of a control.</summary>
    /// <returns>The element, with an empty style so that it takes no implicit one.</returns>
    internal static Microsoft.UI.Xaml.Controls.TextBlock CreateText() => new() { Style = new(typeof(Microsoft.UI.Xaml.Controls.TextBlock)) };

    /// <summary>Creates the metadata of the TextWrapping property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata TextWrappingMetadata() =>
        new(TextWrapping.NoWrap, static (d, e) => ((ITypographyTextHost)d).StyledText.TextWrapping = (TextWrapping)e.NewValue);

    /// <summary>Creates the metadata of the TextTrimming property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata TextTrimmingMetadata() =>
        new(TextTrimming.None, static (d, e) => ((ITypographyTextHost)d).StyledText.TextTrimming = (TextTrimming)e.NewValue);

    /// <summary>Creates the metadata of the TextAlignment property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata TextAlignmentMetadata() =>
        new(TextAlignment.Left, static (d, e) => ((ITypographyTextHost)d).StyledText.TextAlignment = (TextAlignment)e.NewValue);

    /// <summary>Creates the metadata of the TextDecorations property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata TextDecorationsMetadata() =>
        new(TextDecorations.None, static (d, e) => ((ITypographyTextHost)d).StyledText.TextDecorations = (TextDecorations)e.NewValue);

    /// <summary>Creates the metadata of the LineHeight property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata LineHeightMetadata() =>
        new(0D, static (d, e) => ((ITypographyTextHost)d).StyledText.LineHeight = (double)e.NewValue);

    /// <summary>Creates the metadata of the LineStackingStrategy property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata LineStackingStrategyMetadata() =>
        new(LineStackingStrategy.MaxHeight, static (d, e) => ((ITypographyTextHost)d).StyledText.LineStackingStrategy = (LineStackingStrategy)e.NewValue);

    /// <summary>Creates the metadata of the MaxLines property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata MaxLinesMetadata() =>
        new(0, static (d, e) => ((ITypographyTextHost)d).StyledText.MaxLines = (int)e.NewValue);

    /// <summary>Creates the metadata of the IsTextSelectionEnabled property.</summary>
    /// <returns>The metadata.</returns>
    internal static PropertyMetadata IsTextSelectionEnabledMetadata() =>
        new(false, static (d, e) => ((ITypographyTextHost)d).StyledText.IsTextSelectionEnabled = (bool)e.NewValue);

    /// <summary>Puts the text element into the part of a new template.</summary>
    /// <param name="host">The control.</param>
    /// <param name="presenter">The part of the new template.</param>
    internal static void Attach(ITypographyTextHost host, ContentPresenter? presenter)
    {
        // An element can have only one parent.
        host.TextPresenter?.Content = null;
        host.TextPresenter = presenter;
        presenter?.Content = host.TextElement;
    }

    /// <summary>Gives the text the style of the typography of a control.</summary>
    /// <param name="control">The control.</param>
    /// <param name="host">The text members of the same control.</param>
    /// <param name="typographyProperty">The typography property of the control.</param>
    internal static void ApplyTypography(Control control, ITypographyTextHost host, DependencyProperty typographyProperty)
    {
        // The default typography adds nothing, so the text takes the font of the elements around it.
        host.StyledText.Style =
            control.ReadLocalValue(typographyProperty) != DependencyProperty.UnsetValue
            && ThemeResources.Find(control, host.FontTypography.ToResourceValue()) is Style style
                ? style
                : new(typeof(Microsoft.UI.Xaml.Controls.TextBlock));
        host.ApplyFont();
    }

    /// <summary>Copies the font that was set on a control to its text element.</summary>
    /// <param name="control">The control.</param>
    /// <param name="text">The text element.</param>
    internal static void CopyFont(Control control, Microsoft.UI.Xaml.Controls.TextBlock text)
    {
        CopyLocalValue(control, Control.FontSizeProperty, text, Microsoft.UI.Xaml.Controls.TextBlock.FontSizeProperty);
        CopyLocalValue(control, Control.FontWeightProperty, text, Microsoft.UI.Xaml.Controls.TextBlock.FontWeightProperty);
        CopyLocalValue(control, Control.FontFamilyProperty, text, Microsoft.UI.Xaml.Controls.TextBlock.FontFamilyProperty);
        CopyLocalValue(control, Control.FontStyleProperty, text, Microsoft.UI.Xaml.Controls.TextBlock.FontStyleProperty);
    }

    /// <summary>Copies a value that was set, or clears the target.</summary>
    /// <param name="source">The object that may hold a value.</param>
    /// <param name="sourceProperty">The property to read.</param>
    /// <param name="target">The object to change.</param>
    /// <param name="targetProperty">The property to write.</param>
    internal static void CopyLocalValue(
        DependencyObject source,
        DependencyProperty sourceProperty,
        DependencyObject target,
        DependencyProperty targetProperty)
    {
        if (source.ReadLocalValue(sourceProperty) == DependencyProperty.UnsetValue)
        {
            target.ClearValue(targetProperty);
            return;
        }

        target.SetValue(targetProperty, source.GetValue(sourceProperty));
    }

    /// <summary>Goes to the visual state of a text color.</summary>
    /// <param name="control">The control.</param>
    /// <param name="appearance">The text color.</param>
    internal static void UpdateAppearanceState(Control control, TextColor appearance) =>
        _ = VisualStateManager.GoToState(control, appearance.ToString(), false);

    /// <summary>Applies a changed font property.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="property">The property.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void OnFontChanged(DependencyObject sender, DependencyProperty property) => ((ITypographyTextHost)sender).ApplyFont();
}
