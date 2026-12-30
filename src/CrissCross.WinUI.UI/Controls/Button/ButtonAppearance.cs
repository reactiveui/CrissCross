// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Names the brushes that a button uses for each appearance.</summary>
internal static class ButtonAppearance
{
    /// <summary>The name of the background property, which ends the name of each background property.</summary>
    private const string BackgroundPart = "Background";

    /// <summary>Gets the resource key of a brush.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The brush property of <see cref="Button"/>.</param>
    /// <returns>The key, or <see langword="null"/> when the appearance keeps the brush of the style.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string? GetKey(ControlAppearance appearance, DependencyProperty property) =>
        GetKey(
            appearance,
            property,
            new(Button.MouseOverBackgroundProperty, Button.PressedBackgroundProperty, Button.PressedForegroundProperty, Button.PressedBorderBrushProperty));

    /// <summary>Selects the theme brush of an appearance for one property of a button.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <param name="property">The property that takes the brush.</param>
    /// <param name="own">The button's own pointer and pressed brush properties.</param>
    /// <returns>The resource key, or <see langword="null"/> when the style's brush applies.</returns>
    internal static string? GetKey(ControlAppearance appearance, DependencyProperty property, in ButtonBrushProperties own)
    {
        if (GetPart(property, own) is not { } part)
        {
            return null;
        }

        return appearance switch
        {
            ControlAppearance.Primary => GetPrimaryKey(part),
            ControlAppearance.Transparent => part == BackgroundPart ? "ButtonAppearanceTransparentBackground" : null,
            ControlAppearance.Dark or ControlAppearance.Light when !part.EndsWith("BorderBrush", StringComparison.Ordinal) =>
                $"ButtonAppearance{appearance}{part}",
            ControlAppearance.Info when part == "Foreground" => "ButtonAppearanceDarkForeground",
            ControlAppearance.Info or ControlAppearance.Danger or ControlAppearance.Success or ControlAppearance.Caution
                when part.EndsWith(BackgroundPart, StringComparison.Ordinal) => $"ButtonAppearance{appearance}{part}",
            _ => null,
        };
    }

    /// <summary>Creates the brushes that follow the appearance of a button.</summary>
    /// <param name="owner">The button.</param>
    /// <param name="own">The button's own pointer and pressed brush properties.</param>
    /// <returns>The brushes.</returns>
    internal static AppearanceBrushes CreateBrushes(Microsoft.UI.Xaml.Controls.Control owner, ButtonBrushProperties own) => new(
        owner,
        (appearance, property) => GetKey(appearance, property, own),
        Microsoft.UI.Xaml.Controls.Control.BackgroundProperty,
        own.MouseOverBackground,
        own.PressedBackground,
        Microsoft.UI.Xaml.Controls.Control.ForegroundProperty,
        own.PressedForeground,
        Microsoft.UI.Xaml.Controls.Control.BorderBrushProperty,
        own.PressedBorderBrush);

    /// <summary>Gets the theme key of a brush in the primary appearance.</summary>
    /// <param name="part">The name of the brush property.</param>
    /// <returns>The key.</returns>
    private static string GetPrimaryKey(string part) => part switch
    {
        BackgroundPart => "AccentButtonBackground",
        "MouseOverBackground" => "AccentButtonBackgroundPointerOver",
        "PressedBackground" => "AccentButtonBackgroundPressed",
        "Foreground" => "AccentButtonForeground",
        "PressedForeground" => "AccentButtonForegroundPointerOver",
        "BorderBrush" => "AccentControlElevationBorderBrush",
        _ => "AccentButtonBorderBrushPressed",
    };

    /// <summary>Gets the name of a brush property.</summary>
    /// <param name="property">The property.</param>
    /// <param name="own">The button's own pointer and pressed brush properties.</param>
    /// <returns>The name, or <see langword="null"/> when the property is not one that an appearance changes.</returns>
    private static string? GetPart(DependencyProperty property, in ButtonBrushProperties own)
    {
        ReadOnlySpan<ButtonPart> parts =
        [
            new(Microsoft.UI.Xaml.Controls.Control.BackgroundProperty, BackgroundPart),
            new(own.MouseOverBackground, "MouseOverBackground"),
            new(own.PressedBackground, "PressedBackground"),
            new(Microsoft.UI.Xaml.Controls.Control.ForegroundProperty, "Foreground"),
            new(own.PressedForeground, "PressedForeground"),
            new(Microsoft.UI.Xaml.Controls.Control.BorderBrushProperty, "BorderBrush"),
            new(own.PressedBorderBrush, "PressedBorderBrush"),
        ];

        foreach (var (candidate, name) in parts)
        {
            if (candidate == property)
            {
                return name;
            }
        }

        return null;
    }
}
