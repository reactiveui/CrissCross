// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ControlMixins</c>.</summary>
public sealed class ControlMixinsTests
{
    /// <summary>A tree list that is missing, or a selector that gives nothing, gives no values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlattenAndSelect_AcceptsMissingItems()
    {
        var seen = 0;
        using var item = new Node("item");
        ReactiveTreeItem[] items = [null!, item];
        using var subscription = ControlMixins
            .FlattenAndSelect(
                new IEnumerable<ReactiveTreeItem>[] { null!, items }.ToObservable(),
                static _ => (IObservable<string>)null!)
            .Subscribe(_ => seen++);

        await Assert.That(seen).IsEqualTo(0);
    }

    /// <summary>Each item and child is asked for its values, and the first of each is skipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlattenAndSelect_FollowsTheChildrenAndSkipsTheFirstValue()
    {
        var seen = new List<string>();
        using var parent = new Node("parent");
        using var child = new Node("child");
        parent.AddChild(child);
        ReactiveTreeItem[] items = [parent];
        using var subscription = ControlMixins
            .FlattenAndSelect(
                new IEnumerable<ReactiveTreeItem>[] { items }.ToObservable(),
                static item => new[] { "first", (string)item.ViewModel }.ToObservable())
            .Subscribe(seen.Add);

        await Assert.That(seen).Contains("parent");
        await Assert.That(seen).Contains("child");
        await Assert.That(seen).DoesNotContain("first");
    }

    /// <summary>A tree node that shows its name.</summary>
    private sealed class Node : ReactiveTreeItem
    {
        /// <summary>Initializes a new instance of the <see cref="Node"/> class.</summary>
        /// <param name="name">The name of the node.</param>
        internal Node(string name) => ViewModel = name;

        /// <inheritdoc />
        public override object ViewModel { get; }
    }
}
