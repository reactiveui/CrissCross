// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using TreeView = CrissCross.Reactive.WPF.UI.Controls.TreeView;
using TreeViewItem = CrissCross.Reactive.WPF.UI.Controls.TreeViewItem;
#else
using TreeView = CrissCross.WPF.UI.Controls.TreeView;
using TreeViewItem = CrissCross.WPF.UI.Controls.TreeViewItem;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Protected members of <c>TreeView</c>.</summary>
public sealed partial class TreeViewPropertyTests
{
    /// <summary>Rows get the themed container, and a selection is reported with its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProtectedMembers_WrapRowsAndReportSelection()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    ProbedTree tree = new();
                    var container = tree.Create();
                    object? heard = null;
                    tree.SelectedItemChanged += (_, e) => heard = e.NewValue;
                    tree.Select(name);
                    return container is TreeViewItem && tree.Accepts(container) && !tree.Accepts(name) && ReferenceEquals(heard, name);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A tree whose protected members the test can call.</summary>
    private sealed class ProbedTree : TreeView
    {
        /// <summary>Creates a container.</summary>
        /// <returns>The container.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal DependencyObject Create() => GetContainerForItemOverride();

        /// <summary>Asks whether a row is its own container.</summary>
        /// <param name="item">The row.</param>
        /// <returns>Whether it is.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Accepts(object item) => IsItemItsOwnContainerOverride(item);

        /// <summary>Reports a selection.</summary>
        /// <param name="value">The selected value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Select(object value) => OnSelectedItemChanged(new(new(), value, SelectedItemChangedEvent));
    }
}
