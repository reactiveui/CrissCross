// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the avalonia button appearance tests share.</summary>
internal static class AvaloniaButtonAppearanceFixtures
{
    /// <summary>Resolves a semantic brush or a literal appearance color.</summary>
    /// <param name="brushName">The name of a semantic brush or a color.</param>
    /// <param name="variant">The active palette.</param>
    /// <returns>The resolved color.</returns>
    internal static Color ResolveColor(string brushName, ThemeVariant variant)
    {
        if (Application.Current!.TryGetResource(brushName, variant, out var resource))
        {
            return resource is Color color ? color : GetBrushColor(resource as IBrush);
        }

        return Color.Parse(brushName);
    }

    /// <summary>Reads a rendered solid brush.</summary>
    /// <param name="brush">The rendered brush.</param>
    /// <returns>The solid color.</returns>
    /// <exception cref="InvalidOperationException">The template brush is not a solid color.</exception>
    internal static Color GetBrushColor(IBrush? brush) =>
        brush is ISolidColorBrush solid ? solid.Color : throw new InvalidOperationException("The template requires a solid brush.");

    /// <summary>Locates the border that displays the button background.</summary>
    /// <param name="button">The attached button.</param>
    /// <returns>The rendered root border.</returns>
    /// <exception cref="InvalidOperationException">The button template did not render a root border.</exception>
    internal static Border GetRootBorder(Control button)
    {
        foreach (var descendant in button.GetVisualDescendants())
        {
            if (descendant is Border { Name: "RootBorder" } border)
            {
                return border;
            }
        }

        throw new InvalidOperationException("The button template did not render its root border.");
    }

    /// <summary>Exposes interaction pseudo-classes for deterministic template verification.</summary>
    internal sealed class InteractionButton : Controls.Button
    {
        /// <summary>Sets pointer-over and pressed states without desktop input timing.</summary>
        /// <param name="pointerOver">Whether the pointer is over the button.</param>
        /// <param name="pressed">Whether the button is pressed.</param>
        internal void SetInteractionState(bool pointerOver, bool pressed)
        {
            PseudoClasses.Set(":pointerover", pointerOver);
            PseudoClasses.Set(":pressed", pressed);
        }
    }
}
