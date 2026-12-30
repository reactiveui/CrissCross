// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>TreeViewItem</c>.</summary>
public sealed class TreeViewItemPropertyTests
{
    /// <summary>Verifies the tree controls make and accept tree items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Trees_MakeTreeItems()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static isItem =>
                {
                    var tree = new ProbeTree();
                    var node = new ProbeTreeNode();
                    var container = new Ui.TreeViewItem();
                    var item = isItem ? container : new object();
                    tree.Select(item);
                    return tree.Accepts(item) == isItem && node.Accepts(item) == isItem
                        && tree.Create() is Ui.TreeViewItem && node.Create() is Ui.TreeViewItem;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A tree view.</summary>
    [DebuggerDisplay("ProbeTree")]
    private sealed class ProbeTree : Ui.TreeView
    {
        /// <summary>Asks whether an item needs no container.</summary>
        /// <param name="item">The item.</param>
        /// <returns>True when it is its own container.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Accepts(object item) => IsItemItsOwnContainerOverride(item);

        /// <summary>Makes a container.</summary>
        /// <returns>The container.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal DependencyObject Create() => GetContainerForItemOverride();

        /// <summary>Reports a selection.</summary>
        /// <param name="item">The selected item.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Select(object item) => OnSelectedItemChanged(new(new(), item, SelectedItemChangedEvent));
    }

    /// <summary>A tree item.</summary>
    [DebuggerDisplay("ProbeTreeNode")]
    private sealed class ProbeTreeNode : Ui.TreeViewItem
    {
        /// <summary>Asks whether an item needs no container.</summary>
        /// <param name="item">The item.</param>
        /// <returns>True when it is its own container.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Accepts(object item) => IsItemItsOwnContainerOverride(item);

        /// <summary>Makes a container.</summary>
        /// <returns>The container.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal DependencyObject Create() => GetContainerForItemOverride();
    }
}
