// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NativeTreeView = Microsoft.UI.Xaml.Controls.TreeView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NativeTreeView = Microsoft.UI.Xaml.Controls.TreeView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of <c>TreeSelection</c>.</summary>
public sealed class TreeSelectionPropertyTests
{
    /// <summary>After any run of selections, only the last selected item is marked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_LeavesOnlyTheLastSelectionMarked()
    {
        var tree = new NativeTreeView();
        var found = true;
        Gen.Int[0, 2].Array[1, 6].Sample(
            picks =>
            {
                TestTreeItem[] items = [new("a"), new("b"), new("c")];
                ReactiveTreeItem? current = null;
                var isPushing = false;
                foreach (var pick in picks)
                {
                    TreeSelection.Apply(tree, current, items[pick], ref isPushing);
                    current = items[pick];
                }

                found &= !isPushing && Array.TrueForAll(items, item => item.IsSelected == ReferenceEquals(item, current));
            },
            threads: 1,
            iter: 50);

        await Assert.That(found).IsTrue();
    }
}
