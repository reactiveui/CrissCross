// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveTreeItemHost = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeItemHost;
using ReactiveTreeView = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeView;
using ReactiveTreeViewModel = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ReactiveTreeItemHost = CrissCross.WinUI.UI.Controls.ReactiveTreeItemHost;
using ReactiveTreeView = CrissCross.WinUI.UI.Controls.ReactiveTreeView;
using ReactiveTreeViewModel = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that the rows of a shown tree keep the selection of the tree and of their nodes the same.</summary>
public sealed class ReactiveTreeItemHostTests
{
    /// <summary>A node selected before or after it is shown becomes the selection, and clearing it clears the selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSelected_SelectsTheNodeInItsTree()
    {
        var first = new TestTreeItem("first") { IsSelected = true };
        var second = new TestTreeItem("second");
        var model = new ReactiveTreeViewModel();
        model.Children.Add(first);
        model.Children.Add(second);
        var tree = new ReactiveTreeView { ViewModel = model };

        var seen = string.Empty;
        var initially = false;
        var moved = false;
        var cleared = false;
        await TestWindow.Show(tree, async () =>
        {
            initially = await TestWindow.WaitUntil(() => ReferenceEquals(tree.SelectedItem, first));
            seen = initially ? string.Empty : $"rows {Rows(tree)}, selected {tree.SelectedItem}, native {((Microsoft.UI.Xaml.Controls.TreeView)tree).SelectedItem}, roots {tree.RootNodes.Count}";
            second.IsSelected = true;
            moved = await TestWindow.WaitUntil(() => ReferenceEquals(tree.SelectedItem, second));
            second.IsSelected = false;
            cleared = await TestWindow.WaitUntil(() => tree.SelectedItem is null);
        });

        await Assert.That(seen).IsEqualTo(string.Empty);
        await Assert.That(initially).IsTrue();
        await Assert.That(moved).IsTrue();
        await Assert.That(cleared).IsTrue();
    }

    /// <summary>Counts the loaded rows of a tree.</summary>
    /// <param name="element">Where to look.</param>
    /// <returns>The number of rows.</returns>
    private static int Rows(Microsoft.UI.Xaml.DependencyObject element)
    {
        var found = element is ReactiveTreeItemHost { IsLoaded: true } ? 1 : 0;
        for (var i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(element); i++)
        {
            found += Rows(Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(element, i));
        }

        return found;
    }
}
