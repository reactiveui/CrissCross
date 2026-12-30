// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using SystemBorder = System.Windows.Controls.Border;
using SystemButton = System.Windows.Controls.Button;
using SystemGrid = System.Windows.Controls.Grid;
using SystemPanel = System.Windows.Controls.StackPanel;
using SystemText = System.Windows.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how the element tree is walked up and down.</summary>
public sealed class TreeExtensionsPropertyTests
{
    /// <summary>Verifies no element has no children and no parent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoElement_HasNothing()
    {
        DependencyObject none = null!;

        await Assert.That(Gather(none.FindChildren<DependencyObject>()).Count).IsEqualTo(0);
        await Assert.That(Gather(none.GetChildObjects()).Count).IsEqualTo(0);
        await Assert.That(none.GetParentObject()).IsNull();
    }

    /// <summary>Verifies children of an element are found at any depth, skipping plain objects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindChildren_WalksTheLogicalTree()
    {
        var text = new SystemText();
        var button = new SystemButton { Content = text };
        var panel = new SystemPanel();
        _ = panel.Children.Add(button);
        _ = panel.Children.Add(new SystemButton { Content = "plain" });
        var texts = Gather(panel.FindChildren<SystemText>());
        await Assert.That(Gather(panel.FindChildren<SystemButton>()).Count == 1 + 1
            && texts.Count == 1 && ReferenceEquals(texts[0], text)
            && Gather(button.FindChildren<SystemButton>()).Count == 0).IsTrue();
    }

    /// <summary>Verifies a visual that is not an element is walked through the visual tree.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetChildObjects_WalksTheVisualTreeOfAVisual()
    {
        var root = new ContainerVisual();
        var child = new DrawingVisual();
        var element = new SystemBorder();
        _ = root.Children.Add(child);
        _ = root.Children.Add(element);
        var found = Gather(root.GetChildObjects());
        await Assert.That(found.Count == 1 + 1 && ReferenceEquals(found[0], child) && ReferenceEquals(found[1], element)
            && ReferenceEquals(element.GetParentObject(), root)
            && ReferenceEquals(child.GetParentObject(), root)).IsTrue();
    }

    /// <summary>Verifies the parent of elements and content elements.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetParentObject_FindsEachKindOfParent()
    {
        var run = new Run();
        var span = new Span(run);
        var content = new ContentElement();
        var alone = content.GetParentObject() is null;
        var host = new SystemBorder();
        ContentOperations.SetParent(content, host);
        var button = new SystemButton();
        var panel = new SystemPanel();
        _ = panel.Children.Add(button);
        await Assert.That(alone
            && ReferenceEquals(content.GetParentObject(), host)
            && ReferenceEquals(run.GetParentObject(), span)
            && ReferenceEquals(button.GetParentObject(), panel)
            && panel.GetParentObject() is null).IsTrue();
    }

    /// <summary>Verifies the nearest ancestor of a type is found, and none when there is none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryFindParent_ClimbsToTheType()
    {
        var button = new SystemButton();
        var panel = new SystemPanel();
        var grid = new SystemGrid();
        _ = panel.Children.Add(button);
        _ = grid.Children.Add(panel);
        await Assert.That(ReferenceEquals(button.TryFindParent<SystemGrid>(), grid)
            && button.TryFindParent<SystemBorder>() is null).IsTrue();
    }

    /// <summary>Verifies the element under a point, or its ancestor, is found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryFindFromPoint_FindsTheElementUnderThePoint()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const double Side = 100D;
            var border = new SystemBorder { Background = Brushes.Red };
            var grid = new SystemGrid();
            _ = grid.Children.Add(border);
            var window = new System.Windows.Window { Content = grid, Width = Side, Height = Side };
            window.Show();
            try
            {
                window.UpdateLayout();
                var inside = new Point(1, 1);
                return ReferenceEquals(TreeExtensions.TryFindFromPoint<SystemBorder>(grid, inside), border)
                    && ReferenceEquals(TreeExtensions.TryFindFromPoint<SystemGrid>(grid, inside), grid)
                    && TreeExtensions.TryFindFromPoint<SystemBorder>(grid, new(-1, -1)) is null;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Lists what a walk returns.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="walk">The walk.</param>
    /// <returns>The elements.</returns>
    private static List<T> Gather<T>(IEnumerable<T> walk) => [.. walk];
}
