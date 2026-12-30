// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the avalonia workflow template tests share.</summary>
internal static class AvaloniaWorkflowTemplateFixtures
{
    /// <summary>The pressure field used by the form and search examples.</summary>
    internal const string PressureField = "pressure";

    /// <summary>The title typography size supplied by the CrissCross theme.</summary>
    internal const double TitleFontSize = 28;

    /// <summary>The caption typography size supplied by the CrissCross theme.</summary>
    internal const double CaptionFontSize = 12;

    /// <summary>The rounded corner size used by the native-template interop regression.</summary>
    internal const double CornerSize = 6;

    /// <summary>The disabled opacity used by standard light and dark themes.</summary>
    internal const double StandardDisabledOpacity = 0.5;

    /// <summary>Finds rendered text rather than an uninstantiated data template.</summary>
    /// <param name="control">The rendered control.</param>
    /// <param name="text">The expected text.</param>
    /// <returns>Whether a visible text element contains the text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool HasText(Control control, string text) =>
        HasVisual<TextBlock>(control, block => block.Text == text && block.IsEffectivelyVisible);

    /// <summary>Finds an attached template element matching a predicate.</summary>
    /// <typeparam name="TControl">The required element type.</typeparam>
    /// <param name="control">The rendered control.</param>
    /// <param name="predicate">The element condition.</param>
    /// <returns>The matching element.</returns>
    /// <exception cref="InvalidOperationException">No rendered control of the requested type matches the predicate.</exception>
    internal static TControl FindVisual<TControl>(Control control, Predicate<TControl> predicate)
        where TControl : Control
    {
        foreach (var descendant in control.GetVisualDescendants())
        {
            if (descendant is TControl candidate && predicate(candidate))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException($"The template did not render a matching {typeof(TControl).Name}.");
    }

    /// <summary>Checks whether a matching template element is present.</summary>
    /// <typeparam name="TControl">The required element type.</typeparam>
    /// <param name="control">The rendered control.</param>
    /// <param name="predicate">The element condition.</param>
    /// <returns>Whether a matching element exists.</returns>
    internal static bool HasVisual<TControl>(Control control, Predicate<TControl> predicate)
        where TControl : Control
    {
        foreach (var descendant in control.GetVisualDescendants())
        {
            if (descendant is TControl candidate && predicate(candidate))
            {
                return true;
            }
        }

        return false;
    }
}
