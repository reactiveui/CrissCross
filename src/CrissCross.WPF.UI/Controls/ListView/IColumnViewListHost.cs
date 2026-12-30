// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>What <see cref="ColumnViewLists"/> needs from a list.</summary>
internal interface IColumnViewListHost : IColumnViewList
{
    /// <summary>Gets or sets the values that change while the list is in use.</summary>
    ListViewState WatchState { get; set; }

    /// <summary>Gets the subscription that waits for the list to unload.</summary>
    SerialDisposable Unloading { get; }
}
