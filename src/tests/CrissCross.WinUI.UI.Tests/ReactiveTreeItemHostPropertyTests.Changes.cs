// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which changes of an item <c>ReactiveTreeItemHost</c> follows.</summary>
public sealed partial class ReactiveTreeItemHostPropertyTests
{
    /// <summary>A shown host outside a tree ignores other changes and selections, with or without an item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Item_ChangesOutsideATree_LeaveTheItemAsItIs()
    {
        var item = new NamedTreeItem("item");
        var host = new ReactiveTreeItemHost { Item = item };

        await TestWindow.Show(host, () =>
        {
            item.IsExpanded = true;
            item.IsSelected = true;
        });
        await TestWindow.Show(new ReactiveTreeItemHost(), static () => { });

        await Assert.That(item.IsSelected).IsTrue();
        await Assert.That(item.IsExpanded).IsTrue();
    }

    /// <summary>A shown host can be given a first item and then another one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Item_ReplacedWhileShown_IsTheNewOne()
    {
        var first = new NamedTreeItem("first");
        var second = new NamedTreeItem("second");
        var host = new ReactiveTreeItemHost();

        await TestWindow.Show(host, () =>
        {
            host.Item = first;
            host.Item = second;
            first.IsSelected = true;
        });

        await Assert.That(host.Item).IsSameReferenceAs(second);
    }
}
