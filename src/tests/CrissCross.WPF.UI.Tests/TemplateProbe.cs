// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Shows a control with its default style and reads what its template does.</summary>
internal static class TemplateProbe
{
    /// <summary>Shows a control in a window while a condition is checked.</summary>
    /// <typeparam name="TControl">The control type.</typeparam>
    /// <param name="control">The control.</param>
    /// <param name="holds">The condition.</param>
    /// <returns>What the condition returns.</returns>
    internal static bool Shown<TControl>(TControl control, Func<TControl, bool> holds)
        where TControl : Control
    {
        var window = new Window { Content = control };
        try
        {
            window.Show();
            _ = control.ApplyTemplate();
            window.UpdateLayout();
            return holds(control);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Finds a named part of a control's template.</summary>
    /// <typeparam name="TPart">The part type.</typeparam>
    /// <param name="control">The templated control.</param>
    /// <param name="name">The part name.</param>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">The template has no such part.</exception>
    internal static TPart Part<TPart>(Control control, string name)
        where TPart : class =>
        control.Template?.FindName(name, control) as TPart
        ?? throw new InvalidOperationException($"{control.GetType().Name} has no {name} of type {typeof(TPart).Name}.");

    /// <summary>Gets whether a brush is the one a resource names.</summary>
    /// <param name="scope">The element that looks the resource up.</param>
    /// <param name="brush">The brush in use.</param>
    /// <param name="key">The resource key, naming a brush or a color.</param>
    /// <returns>True when both paint the same color.</returns>
    internal static bool Paints(FrameworkElement scope, Brush? brush, string key) =>
        brush is SolidColorBrush used
        && scope.TryFindResource(key) switch
        {
            SolidColorBrush named => named.Color == used.Color,
            Color color =>color == used.Color,
            _ => false,
        };
}
