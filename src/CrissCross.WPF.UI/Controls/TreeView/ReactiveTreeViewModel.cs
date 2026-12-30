// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>How WPF follows the root items.</content>
public partial class ReactiveTreeViewModel
{
    /// <summary>Observes the root items.</summary>
    /// <returns>A stream of the list of root items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal IObservable<ReactiveList<ReactiveTreeItem>> ObserveChildren() => this.WhenAnyValue(static x => x.Children);
}
