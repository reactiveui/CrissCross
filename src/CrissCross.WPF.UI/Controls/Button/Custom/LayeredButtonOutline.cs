// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SystemControl = System.Windows.Controls.Control;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws the hover, focus and disabled states of a layered button onto the border its template names.</summary>
public static class LayeredButtonOutline
{
    /// <summary>The name of the template border that shows the outline and disabled shading.</summary>
    internal const string PartName = "PART_UserHintBorder";

    /// <summary>The opacity of the shade over a disabled button.</summary>
    private const byte DisabledShadeAlpha = 0x55;

    /// <summary>The shade over a disabled button.</summary>
    private static readonly SolidColorBrush _disabledShade = CreateDisabledShade();

    /// <summary>Gets the outline for a button that the pointer has left.</summary>
    /// <param name="isFocused">Whether the button has focus.</param>
    /// <returns>The focus outline or no outline.</returns>
    public static ButtonOutlineKind AfterPointerLeft(bool isFocused) => isFocused ? ButtonOutlineKind.Focus : ButtonOutlineKind.None;

    /// <summary>Applies an outline to the template border of a button.</summary>
    /// <param name="button">The button. Its template names the border <c>PART_UserHintBorder</c>.</param>
    /// <param name="kind">The outline to show.</param>
    /// <param name="isInset">Whether a thin focus outline moves inside the edge of the button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Show(SystemControl button, ButtonOutlineKind kind, bool isInset)
    {
        ArgumentExceptionHelper.ThrowIfNull(button);
        Show(FindBorder(button), kind, (Thickness)button.GetValue(LayeredButtonProperties.FocusBorderThicknessProperty), isInset);
    }

    /// <summary>Shades the button for its new enabled state. Subscribe it to the enabled change of a button.</summary>
    /// <param name="sender">The button that raised the event.</param>
    /// <param name="e">The property change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) => UpdateDisabledShade((SystemControl)sender);

    /// <summary>Clears the outline and applies the disabled shading. Subscribe it to the loading of a button.</summary>
    /// <param name="sender">The button that loaded.</param>
    /// <param name="e">The load notification.</param>
    public static void OnLoaded(object sender, RoutedEventArgs e)
    {
        var button = (SystemControl)sender;
        Show(button, ButtonOutlineKind.None, false);
        UpdateDisabledShade(button);
    }

    /// <summary>Shows no outline, the focus outline or the hover outline.</summary>
    /// <param name="border">The template border, or null when the template has none.</param>
    /// <param name="kind">The outline to show.</param>
    /// <param name="hover">The hover outline thickness.</param>
    /// <param name="isInset">Whether a thin focus outline moves inside the edge of the button.</param>
    internal static void Show(System.Windows.Controls.Border? border, ButtonOutlineKind kind, Thickness hover, bool isInset)
    {
        if (border is null)
        {
            return;
        }

        if (kind == ButtonOutlineKind.None)
        {
            border.BorderThickness = new(0);
            return;
        }

        if (kind == ButtonOutlineKind.Hover)
        {
            border.BorderThickness = hover;
            return;
        }

        border.BorderThickness = ButtonOutline.Focused(hover);
        if (!isInset)
        {
            return;
        }

        border.Margin = DoubleComparison.AreClose(border.BorderThickness.Left, 1D) ? new(1) : new(0);
    }

    /// <summary>Shades the template border of a disabled button and clears the shade of an enabled one.</summary>
    /// <param name="button">The button.</param>
    internal static void UpdateDisabledShade(SystemControl button)
    {
        var border = FindBorder(button);

        border?.Background = button.IsEnabled ? null : _disabledShade;
    }

    /// <summary>Creates the brush that shades a disabled button.</summary>
    /// <returns>The brush, frozen so every button shares it.</returns>
    private static SolidColorBrush CreateDisabledShade()
    {
        var brush = new SolidColorBrush(Color.FromArgb(DisabledShadeAlpha, 0, 0, 0));
        brush.Freeze();
        return brush;
    }

    /// <summary>Finds the template border of a button.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The named border, or null if the template has no such border.</returns>
    private static System.Windows.Controls.Border? FindBorder(SystemControl button) =>
        button.Template?.FindName(PartName, button) as System.Windows.Controls.Border;
}
