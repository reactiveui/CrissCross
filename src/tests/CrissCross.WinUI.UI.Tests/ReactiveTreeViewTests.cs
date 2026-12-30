// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeTreeView = Microsoft.UI.Xaml.Controls.TreeView;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <see cref="ReactiveTreeView"/> takes over the selection of the WinUI tree.</summary>
public sealed class ReactiveTreeViewTests
{
    /// <summary>An item selected in the WinUI tree becomes the selected item and is marked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSelectionChanged_FromTheWinUiTree_TakesTheItem()
    {
        var item = new NamedTreeItem("item");
        var tree = new ReactiveTreeView { ItemsSource = new ReactiveTreeItem[] { item } };
        var followed = false;
        await TestWindow.Show(tree, async () =>
        {
            ((NativeTreeView)tree).SelectedItem = item;
            followed = await TestWindow.WaitUntil(() => ReferenceEquals(tree.SelectedItem, item));
        });

        await Assert.That(followed).IsTrue();
        await Assert.That(item.IsSelected).IsTrue();
    }
}
