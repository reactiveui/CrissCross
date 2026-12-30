// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of following the view of a list.</summary>
public sealed class ColumnViewListsTests
{
    /// <summary>A loaded list follows its view until it unloads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartOnce_FollowsTheViewUntilUnloaded()
    {
        ListView list = new();
        ColumnViewLists.StartOnce(list, new(FrameworkElement.LoadedEvent));
        list.View = new System.Windows.Controls.GridView();
        var followed = list.ViewState == ListViewViewState.GridView;
        list.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        list.View = null;
        await Assert.That(followed && list.ViewState == ListViewViewState.GridView).IsTrue();
    }

    /// <summary>Releasing a list stops following its view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_StopsFollowing()
    {
        ListView list = new();
        ColumnViewLists.StartOnce(list, new(FrameworkElement.LoadedEvent));
        ColumnViewLists.Release(list);
        list.View = new System.Windows.Controls.GridView();
        await Assert.That(list.ViewState == ListViewViewState.Default).IsTrue();
    }
}
