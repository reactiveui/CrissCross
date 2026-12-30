// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a tree node that reports selection and expansion changes.</summary>
[System.Diagnostics.DebuggerDisplay("ReactiveTreeItem: {ViewModel}")]
public abstract partial class ReactiveTreeItem
{
    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeItem"/> class.</summary>
    /// <param name="children">The initial child nodes, which become children of this node.</param>
    protected ReactiveTreeItem(IEnumerable<ReactiveTreeItem> children)
    {
        _children.AddRange(children);
        foreach (var child in _children)
        {
            child._state = child._state with { Parent = this };
        }
    }

    /// <summary>Gets the live list of direct children.</summary>
    /// <remarks>Use <see cref="AddChild"/> to add a node and update its parent link together.</remarks>
    public ReactiveList<ReactiveTreeItem> Children => _children;
}
