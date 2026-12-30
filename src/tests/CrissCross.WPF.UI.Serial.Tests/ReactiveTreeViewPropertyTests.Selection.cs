// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks selecting in the tree.</summary>
public sealed partial class ReactiveTreeViewPropertyTests
{
    /// <summary>Selecting a row that is not a tree item leaves no selected tree item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSelectedItemChanged_TracksTreeItemsOnly()
    {
        ReactiveTreeView tree = new();
        TreeViewItem row = new();
        _ = tree.Items.Add(row);
        var changes = 0;
        tree.SelectedItemChanged += (_, _) => changes++;
        row.IsSelected = true;
        await Assert.That(changes).IsEqualTo(1);
        await Assert.That(tree.SelectedItem).IsNull();
    }
}
