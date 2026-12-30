// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.ReactiveTreeView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the selection of <c>ReactiveTreeView</c>.</summary>
public sealed partial class ReactiveTreeViewPropertyTests
{
    /// <summary>Only the selected item is marked, its ancestors are expanded, and it is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedItemAndSelectedItemProperty_MarkOnlyTheSelectedItem() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            Gen.Int[-1, 2].Array[1, 6],
            static (tree, choices) =>
            {
                var leaf = new NamedTreeItem("leaf");
                var branch = new NamedTreeItem("branch");
                branch.AddChild(leaf);
                var other = new NamedTreeItem("other");
                ReactiveTreeItem[] items = [branch, leaf, other];
                tree.SelectedItem = null;
                foreach (var choice in choices)
                {
                    var selected = choice < 0 ? null : items[choice];
                    tree.SelectedItem = selected;
                    if (!ReferenceEquals(tree.SelectedItem, selected)
                        || !ReferenceEquals(tree.GetValue(Subject.SelectedItemProperty), selected)
                        || !Array.TrueForAll(items, item => item.IsSelected == ReferenceEquals(item, selected))
                        || (ReferenceEquals(selected, leaf) && !branch.IsExpanded))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
