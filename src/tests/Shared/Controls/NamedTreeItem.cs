// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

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

/// <summary>A tree node identified by a name.</summary>
[DebuggerDisplay("NamedTreeItem: {ViewModel}")]
internal sealed class NamedTreeItem : ReactiveTreeItem
{
    /// <summary>Initializes a new instance of the <see cref="NamedTreeItem"/> class.</summary>
    /// <param name="name">The name.</param>
    internal NamedTreeItem(string name) => ViewModel = name;

    /// <summary>Initializes a new instance of the <see cref="NamedTreeItem"/> class.</summary>
    /// <param name="name">The name.</param>
    /// <param name="children">The children.</param>
    internal NamedTreeItem(string name, IEnumerable<ReactiveTreeItem> children)
        : base(children) => ViewModel = name;

    /// <inheritdoc/>
    public override object ViewModel { get; }
}
