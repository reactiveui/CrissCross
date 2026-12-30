// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using ItemsSignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Collections.Generic.IEnumerable<CrissCross.Reactive.WPF.UI.Controls.ReactiveTreeItem>>;
using ValueSignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<int>;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using ItemsSignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Collections.Generic.IEnumerable<CrissCross.WPF.UI.Controls.ReactiveTreeItem>>;
using ValueSignal = ReactiveUI.Primitives.Signals.ReplaySignal<int>;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ReactiveTreeItem</c> and the flattening of a tree.</summary>
public sealed class ReactiveTreeItemPropertyTests
{
    /// <summary>The longest generated chain.</summary>
    private const int Longest = 6;

    /// <summary>Verifies expanding and collapsing walk from a node to the root, whether children came first or later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandPath_ReachesTheRoot()
    {
        Gen.Select(Gen.Int[1, Longest], Gen.Int[0, Longest - 1], Gen.Bool, Drawn.Of).Sample(static (length, pick, atConstruction) =>
        {
            var chain = Chain(length, atConstruction);
            var index = pick % length;
            chain[index].ExpandPath();
            var expanded = true;
            for (var i = 0; i < length; i++)
            {
                expanded &= chain[i].IsExpanded == (i <= index);
            }

            chain[index].CollapsePath();
            return expanded && Array.TrueForAll(chain, static item => !item.IsExpanded);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies removing a child detaches it from its parent only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveChild_DetachesFromTheParent()
    {
        Gen.Select(Gen.Int[1, Longest], Gen.Bool, Drawn.Of).Sample(static (length, atConstruction) =>
        {
            var chain = Chain(length, atConstruction);
            chain[0].RemoveChild();
            chain[^1].RemoveChild();
            return length == 1 || chain[length - 1 - 1].Children.Count == 0;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a removed node no longer expands or collapses the parent it left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveChild_ForgetsTheParent()
    {
        Gen.Select(Gen.Int[1 + 1, Longest], Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (length, atConstruction, expanded) =>
        {
            var chain = Chain(length, atConstruction);
            var child = chain[^1];
            var parent = chain[length - 1 - 1];
            child.RemoveChild();
            foreach (var node in chain)
            {
                node.IsExpanded = expanded;
            }

            child.ExpandPath();
            var untouchedByExpand = parent.IsExpanded == expanded;
            child.CollapsePath();
            return untouchedByExpand && parent.IsExpanded == expanded;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the flattened tree reports changes from every node, including ones added later, but not current values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlattenAndSelect_FollowsEveryNode()
    {
        Gen.Int[1, Longest].Sample(static length =>
        {
            var chain = Chain(length, true);
            using var roots = new ItemsSignal(1);
            roots.OnNext([chain[0]]);
            Dictionary<ReactiveTreeItem, ValueSignal> values = [];
            List<int> seen = [];
            using var subscription = roots.FlattenAndSelect(item => Source(values, item)).Subscribe(new ActionObserver<int>(seen.Add));
            var quiet = seen.Count == 0 && values.Count == length;
            using var added = new NamedTreeItem("added");
            chain[^1].AddChild(added);
            var followed = values.ContainsKey(added);
            values[added].OnNext(1);
            values[chain[0]].OnNext(1);
            return quiet && followed && seen.Count == 1 + 1;
        });
        await Task.CompletedTask;
    }

    /// <summary>Gets the value stream of a node.</summary>
    /// <param name="values">The streams.</param>
    /// <param name="item">The node.</param>
    /// <returns>The stream.</returns>
    private static ValueSignal Source(Dictionary<ReactiveTreeItem, ValueSignal> values, ReactiveTreeItem item)
    {
        ref var source = ref CollectionsMarshal.GetValueRefOrAddDefault(values, item, out var found);
        if (!found)
        {
            source = new(1);
            source.OnNext(0);
        }

        return source!;
    }

    /// <summary>Creates a chain of nodes.</summary>
    /// <param name="length">The number of nodes.</param>
    /// <param name="atConstruction">True to give each node its child when it is created.</param>
    /// <returns>The nodes, root first.</returns>
    private static NamedTreeItem[] Chain(int length, bool atConstruction)
    {
        var chain = new NamedTreeItem[length];
        for (var i = length - 1; i >= 0; i--)
        {
            chain[i] = atConstruction && i < length - 1 ? new("node", [chain[i + 1]]) : new("node");
            if (!atConstruction && i < length - 1)
            {
                chain[i].AddChild(chain[i + 1]);
            }
        }

        return chain;
    }
}
