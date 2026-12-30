// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Keeps the selection of a tree view and the items in step.</summary>
internal static class TreeSelection
{
    /// <summary>Marks the old and new items and passes the selection to the native tree.</summary>
    /// <param name="tree">The native tree.</param>
    /// <param name="oldValue">The earlier selection.</param>
    /// <param name="newValue">The new selection.</param>
    /// <param name="isPushing">Whether the selection is being passed to the native tree, so that its own change is ignored.</param>
    internal static void Apply(Microsoft.UI.Xaml.Controls.TreeView tree, object? oldValue, object? newValue, ref bool isPushing)
    {
        if (oldValue is ReactiveTreeItem oldItem)
        {
            oldItem.IsSelected = false;
        }

        if (newValue is ReactiveTreeItem newItem)
        {
            newItem.ExpandAncestors();
            newItem.IsSelected = true;
        }

        if (ReferenceEquals(tree.SelectedItem, newValue))
        {
            return;
        }

        var pushing = isPushing;
        isPushing = true;
        try
        {
            tree.SelectedItem = newValue;
        }
        finally
        {
            isPushing = pushing;
        }
    }
}
