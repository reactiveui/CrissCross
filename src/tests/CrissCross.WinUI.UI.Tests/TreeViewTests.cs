// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeTreeView = Microsoft.UI.Xaml.Controls.TreeView;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using TreeView = CrissCross.Reactive.WinUI.UI.Controls.TreeView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using TreeView = CrissCross.WinUI.UI.Controls.TreeView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <c>TreeView</c> takes over the selection of the WinUI tree.</summary>
public sealed class TreeViewTests
{
    /// <summary>An item selected in the WinUI tree becomes the selected item and is marked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSelectionChanged_FromTheWinUiTree_TakesTheItem()
    {
        var first = new NamedTreeItem("first");
        var second = new NamedTreeItem("second");
        var tree = new TreeView { ItemsSource = new ReactiveTreeItem[] { first, second } };
        var followed = false;
        var moved = false;
        await TestWindow.Show(tree, async () =>
        {
            var native = (NativeTreeView)tree;
            native.SelectedItem = first;
            followed = await TestWindow.WaitUntil(() => ReferenceEquals(tree.SelectedItem, first));
            tree.SelectedItem = second;
            moved = await TestWindow.WaitUntil(() => ReferenceEquals(native.SelectedItem, second));
        });

        await Assert.That(followed).IsTrue();
        await Assert.That(moved).IsTrue();
        await Assert.That(first.IsSelected).IsFalse();
        await Assert.That(second.IsSelected).IsTrue();
    }
}
