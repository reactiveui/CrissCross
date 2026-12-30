// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ItemsSignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Collections.Generic.IEnumerable<CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeItem>>;
using ValueSignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<int>;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using ItemsSignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Collections.Generic.IEnumerable<CrissCross.WinUI.UI.Controls.ReactiveTreeItem>>;
using ValueSignal = ReactiveUI.Primitives.Signals.ReplaySignal<int>;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using ItemsSignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<System.Collections.Generic.IEnumerable<CrissCross.Reactive.WPF.UI.Controls.ReactiveTreeItem>>;
using ValueSignal = ReactiveUI.Primitives.Reactive.Signals.ReplaySignal<int>;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;
using ItemsSignal = ReactiveUI.Primitives.Signals.ReplaySignal<System.Collections.Generic.IEnumerable<CrissCross.WPF.UI.Controls.ReactiveTreeItem>>;
using ValueSignal = ReactiveUI.Primitives.Signals.ReplaySignal<int>;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ReactiveTreeItem</c> and the flattening of a tree.</summary>
public sealed partial class ReactiveTreeItemPropertyTests
{
    /// <summary>Verifies the node keeps its state values and name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_AreKept()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.String, Drawn.Of).Sample(static (expanded, selected, name) =>
        {
            using var item = new NamedTreeItem(name) { IsExpanded = expanded, IsSelected = selected };
            return item.IsExpanded == expanded && item.IsSelected == selected && item.Icon is null
                && Equals(item.ViewModel, name) && item.Children.Count == 0;
        });
        await Task.CompletedTask;
    }
}
