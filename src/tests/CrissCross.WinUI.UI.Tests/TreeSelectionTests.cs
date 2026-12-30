// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NativeTreeView = Microsoft.UI.Xaml.Controls.TreeView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NativeTreeView = Microsoft.UI.Xaml.Controls.TreeView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>TreeSelection</c>.</summary>
public sealed class TreeSelectionTests
{
    /// <summary>The old item loses its mark, the new one gains it, and the push flag is restored.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_MovesTheMarkFromTheOldItemToTheNew()
    {
        var tree = new NativeTreeView();
        var first = new TestTreeItem("first");
        var second = new TestTreeItem("second");
        var isPushing = false;
        TreeSelection.Apply(tree, null, first, ref isPushing);
        var selected = first.IsSelected;
        TreeSelection.Apply(tree, first, second, ref isPushing);
        TreeSelection.Apply(tree, "not an item", tree.SelectedItem, ref isPushing);
        var seen = ($"{selected} {first.IsSelected} {second.IsSelected} {isPushing}");

        await Assert.That(seen).IsEqualTo("True False True False");
    }
}
