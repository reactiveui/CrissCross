// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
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

/// <summary>Properties of following the view of a list.</summary>
public sealed class ColumnViewListsPropertyTests
{
    /// <summary>The most changes of view.</summary>
    private const int MostChanges = 6;

    /// <summary>After any changes of view the state names the view that is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewState_FollowsEveryChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, MostChanges].Sample(
                static columns =>
                {
                    ListView list = new();
                    ColumnViewLists.StartOnce(list, new(FrameworkElement.LoadedEvent));
                    foreach (var isColumns in columns)
                    {
                        list.View = isColumns ? new System.Windows.Controls.GridView() : null;
                    }

                    var expected = columns[^1] ? ListViewViewState.GridView : ListViewViewState.Default;
                    var follows = list.ViewState == expected;
                    ColumnViewLists.Release(list);
                    return follows;
                },
                threads: 1);
            return true;
        }
    }
}
