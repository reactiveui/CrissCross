// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a tree node that reports selection and expansion changes.</summary>
[DebuggerDisplay("ReactiveTreeItem: {ViewModel}")]
[WinRT.GeneratedBindableCustomProperty]
public abstract partial class ReactiveTreeItem
{
    /// <summary>Indicates whether initial parent links have been established.</summary>
    private int _parentLinksInitialized;

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeItem"/> class.</summary>
    /// <param name="children">The initial child nodes. Their parent links are set when the child collection is first read.</param>
    protected ReactiveTreeItem(IEnumerable<ReactiveTreeItem> children) => _children.AddRange(children);

    /// <summary>Gets the live list of direct children. First access sets the initial parent links.</summary>
    /// <remarks>Use <see cref="AddChild"/> to add a node and update its parent link together.</remarks>
    public ReactiveList<ReactiveTreeItem> Children
    {
        get
        {
            EnsureParentLinks();
            return _children;
        }
    }

    /// <summary>Expands each ancestor, so that this node can be shown.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExpandAncestors() => _state.Parent?.ExpandPath();

    /// <summary>Establishes parent links for children supplied during construction.</summary>
    private void EnsureParentLinks()
    {
        if (Interlocked.Exchange(ref _parentLinksInitialized, 1) != 0)
        {
            return;
        }

        foreach (var child in _children)
        {
            child._state = child._state with { Parent = this };
        }
    }
}
