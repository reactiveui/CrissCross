// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui busy overlay composition tests share.</summary>
internal static class MauiBusyOverlayCompositionFixtures
{
    /// <summary>Provides the determinate progress used by the busy operation test.</summary>
    internal const double DeterminateProgress = 0.4D;

    /// <summary>Provides the expected single template part count.</summary>
    internal const int ExpectedSingleCount = 1;

    /// <summary>Provides the expected root child count.</summary>
    internal const int ExpectedRootChildCount = 2;

    /// <summary>Provides the operation title used by busy overlay tests.</summary>
    internal const string OperationTitle = "Saving";

    /// <summary>Provides the operation message used by busy overlay tests.</summary>
    internal const string OperationMessage = "Writing values";

    /// <summary>Creates the root visual from an overlay template.</summary>
    /// <param name="overlay">The overlay under test.</param>
    /// <returns>The template root grid.</returns>
    internal static Grid CreateTemplateRoot(BusyOverlay overlay) =>
        (Grid)GetSingleVisualChild(overlay);

    /// <summary>Gets the overlay layer that blocks covered content while busy.</summary>
    /// <param name="root">The template root.</param>
    /// <returns>The blocking layer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Grid GetBlockingLayer(Grid root) =>
        FindChild<Grid>(root);

    /// <summary>Finds a single descendant of the requested type.</summary>
    /// <typeparam name="T">The descendant type.</typeparam>
    /// <param name="root">The root element.</param>
    /// <returns>The matching descendant.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static T FindSingleDescendant<T>(Element root)
        where T : Element =>
        GetSingle(FindDescendants<T>(root));

    /// <summary>Counts direct visual children of the requested type.</summary>
    /// <typeparam name="T">The child type.</typeparam>
    /// <param name="root">The root layout.</param>
    /// <returns>The number of matching direct children.</returns>
    internal static int CountChildrenOfType<T>(Layout root)
        where T : Element
    {
        var count = 0;
        foreach (var child in root.Children)
        {
            if (child is T)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Finds the single direct visual child of the requested type.</summary>
    /// <typeparam name="T">The child type.</typeparam>
    /// <param name="root">The root layout.</param>
    /// <returns>The matching direct child.</returns>
    internal static T FindChild<T>(Layout root)
        where T : Element
    {
        var matches = new List<T>();
        foreach (var child in root.Children)
        {
            if (child is T typedChild)
            {
                matches.Add(typedChild);
            }
        }

        return GetSingle(matches);
    }

    /// <summary>Gets the only visual child from a templated element.</summary>
    /// <param name="element">The visual tree element.</param>
    /// <returns>The only child element.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>match is not null</c>.</exception>
    internal static IVisualTreeElement GetSingleVisualChild(IVisualTreeElement element)
    {
        IVisualTreeElement? match = null;
        foreach (var child in element.GetVisualChildren())
        {
            if (match is not null)
            {
                throw new InvalidOperationException("Expected a single visual child.");
            }

            match = child;
        }

        return match ?? throw new InvalidOperationException("Expected a visual child.");
    }

    /// <summary>Gets a single item from a list.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items to inspect.</param>
    /// <returns>The only item.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>items.Count != ExpectedSingleCount</c>.</exception>
    internal static T GetSingle<T>(List<T> items)
    {
        if (items.Count != ExpectedSingleCount)
        {
            throw new InvalidOperationException("Expected a single matching item.");
        }

        return items[0];
    }

    /// <summary>Finds descendants of the requested type.</summary>
    /// <typeparam name="T">The descendant type.</typeparam>
    /// <param name="root">The root element.</param>
    /// <returns>The matching descendants.</returns>
    internal static List<T> FindDescendants<T>(Element root)
        where T : Element
    {
        var matches = new List<T>();
        AddDescendants(root, matches);
        return matches;
    }

    /// <summary>Adds descendants of the requested type to the supplied list.</summary>
    /// <typeparam name="T">The descendant type.</typeparam>
    /// <param name="element">The element to inspect.</param>
    /// <param name="matches">The collected matches.</param>
    internal static void AddDescendants<T>(Element element, ICollection<T> matches)
        where T : Element
    {
        if (element is T match)
        {
            matches.Add(match);
        }

        if (element is Layout layout)
        {
            foreach (var child in layout.Children)
            {
                if (child is not Element childElement)
                {
                    continue;
                }

                AddDescendants(childElement, matches);
            }
        }

        if (element is Border { Content: Element borderContent })
        {
            AddDescendants(borderContent, matches);
        }

        if (element is not ContentView { Content: Element content })
        {
            return;
        }

        AddDescendants(content, matches);
    }

    /// <summary>Tracks command executions from the busy overlay cancel button.</summary>
    internal sealed class TrackingCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets the number of executions.</summary>
        public int ExecutionCount { get; private set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
            ExecutionCount++;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
