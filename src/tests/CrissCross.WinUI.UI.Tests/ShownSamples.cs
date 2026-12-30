// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Runs properties of elements that are shown in one window for all samples.</summary>
internal static class ShownSamples
{
    /// <summary>The samples of each property. Each one lays out a new element, so this is below the default.</summary>
    private const int Iterations = 10;

    /// <summary>Checks a condition for generated values with a shown panel that is empty before each sample.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="values">Generates the values.</param>
    /// <param name="holds">The condition, given the shown panel.</param>
    /// <returns>True when the condition holds for every value; a failure throws.</returns>
    internal static async Task<bool> Sample<TValue>(Gen<TValue> values, Func<NativeGrid, TValue, bool> holds)
    {
        var panel = new NativeGrid();
        await TestWindow.Show(panel, () => values.Sample(
            value =>
            {
                try
                {
                    return holds(panel, value);
                }
                finally
                {
                    panel.Children.Clear();
                }
            },
            iter: Iterations,
            threads: 1));
        return true;
    }

    /// <summary>Finds the visual state that a templated control is in, out of some candidates.</summary>
    /// <param name="control">The control.</param>
    /// <param name="candidates">The states of one group.</param>
    /// <returns>The current state, or <see langword="null"/> when none of the candidates has been entered.</returns>
    internal static string? State(FrameworkElement control, params ReadOnlySpan<string> candidates)
    {
        if (VisualTreeHelper.GetChildrenCount(control) == 0 || VisualTreeHelper.GetChild(control, 0) is not FrameworkElement root)
        {
            return null;
        }

        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            if (group.CurrentState?.Name is { } name && candidates.Contains(name))
            {
                return name;
            }
        }

        return null;
    }

    /// <summary>Gets whether an element or one of its visual descendants meets a condition.</summary>
    /// <param name="root">Where to look.</param>
    /// <param name="condition">The condition.</param>
    /// <returns>Whether one meets it.</returns>
    internal static bool Contains(DependencyObject root, Predicate<DependencyObject> condition)
    {
        if (condition(root))
        {
            return true;
        }

        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            if (Contains(VisualTreeHelper.GetChild(root, index), condition))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds the first visual descendant of a type.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="root">Where to look.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    internal static T? Descendant<T>(DependencyObject root)
        where T : class
    {
        T? found = null;
        _ = Contains(root, element => (found = element as T) is not null);
        return found;
    }

    /// <summary>Adds an element to a shown panel and lays it out.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="element">The element.</param>
    /// <returns>Whether the element has visual children, as a templated control does.</returns>
    internal static bool Place(NativeGrid panel, FrameworkElement element)
    {
        panel.Children.Add(element);
        panel.UpdateLayout();
        return VisualTreeHelper.GetChildrenCount(element) > 0;
    }
}
