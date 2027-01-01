// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using CrissCrossItem =
#if REACTIVELIST_REACTIVE
    CrissCross.Reactive.WPF.UI.Controls.TreeViewItem;
#else
    CrissCross.WPF.UI.Controls.TreeViewItem;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the protected members of the tree.</summary>
public sealed partial class ReactiveTreeViewPropertyTests
{
    /// <summary>The selected item property holds the selected tree item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedItemProperty_HoldsTheSelectedItem()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    ReactiveTreeView tree = new();
                    NamedTreeItem item = new(name);
                    tree.SelectedItem = item;
                    var held = ReferenceEquals(tree.GetValue(ReactiveTreeView.SelectedItemProperty), item);
                    tree.SetValue(ReactiveTreeView.SelectedItemProperty, null);
                    return held && tree.SelectedItem is null;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>Each row is in a container unless it already is one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetContainerForItemOverrideAndIsItemItsOwnContainerOverride_WrapOnlyWhatIsNotAContainer()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    ReactiveTreeView tree = new();
                    var container = ContainerFor(tree);
                    return container.GetType() == typeof(CrissCrossItem) && IsOwnContainer(tree, container) && !IsOwnContainer(tree, name);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>The selected item follows a selection, and is nothing when the row is not a tree item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSelectedItemChanged_TakesOnlyTreeItems()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(
                static (name, isItem) =>
                {
                    ReactiveTreeView tree = new();
                    object row = isItem ? new NamedTreeItem(name) : name;
                    SelectionChanged(tree, new(new(), row, System.Windows.Controls.TreeView.SelectedItemChangedEvent));
                    return ReferenceEquals(tree.SelectedItem, isItem ? row : null);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>Calls the protected container factory; a subclass in this assembly cannot load the XAML.</summary>
    /// <param name="tree">The tree.</param>
    /// <returns>The container.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "GetContainerForItemOverride")]
    private static extern DependencyObject ContainerFor(ReactiveTreeView tree);

    /// <summary>Calls the protected container check.</summary>
    /// <param name="tree">The tree.</param>
    /// <param name="item">The row.</param>
    /// <returns>Whether the row is its own container.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "IsItemItsOwnContainerOverride")]
    private static extern bool IsOwnContainer(ReactiveTreeView tree, object item);

    /// <summary>Calls the protected selection handler.</summary>
    /// <param name="tree">The tree.</param>
    /// <param name="e">The change.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnSelectedItemChanged")]
    private static extern void SelectionChanged(ReactiveTreeView tree, RoutedPropertyChangedEventArgs<object> e);
}
