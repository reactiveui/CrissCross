// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Builds the views that the data controls with action buttons share.</summary>
internal static class ActionViews
{
    /// <summary>The horizontal padding of an action button.</summary>
    private const double ButtonPaddingHorizontal = 10D;

    /// <summary>The vertical padding of an action button.</summary>
    private const double ButtonPaddingVertical = 6D;

    /// <summary>The vertical padding of a control's root layout.</summary>
    private const double RootPaddingVertical = 4D;

    /// <summary>Creates an accent colored action button.</summary>
    /// <param name="text">The button text.</param>
    /// <param name="minimumWidth">The minimum width of the button.</param>
    /// <returns>The button.</returns>
    internal static Button CreateButton(string text, double minimumWidth)
    {
        var button = new Button { Text = text, Padding = new(ButtonPaddingHorizontal, ButtonPaddingVertical), MinimumWidthRequest = minimumWidth };
        button.SetDynamicResource(Button.BackgroundColorProperty, "CrissCrossAccentColor");
        button.SetDynamicResource(Button.TextColorProperty, "CrissCrossAccentTextColor");
        return button;
    }

    /// <summary>Stacks the parts of a control from top to bottom.</summary>
    /// <param name="spacing">The space between the parts.</param>
    /// <param name="parts">The parts, in order.</param>
    /// <returns>The root layout.</returns>
    internal static VerticalStackLayout CreateRoot(double spacing, params ReadOnlySpan<View> parts)
    {
        var root = new VerticalStackLayout { Spacing = spacing, Padding = new(0D, RootPaddingVertical) };
        foreach (var part in parts)
        {
            root.Children.Add(part);
        }

        return root;
    }
}
