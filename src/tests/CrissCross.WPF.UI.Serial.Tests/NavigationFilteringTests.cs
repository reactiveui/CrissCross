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

/// <summary>Examples of filtering navigation entries.</summary>
public sealed class NavigationFilteringTests
{
    /// <summary>A filter hides the entries that do not match, also entries set after it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filter_HidesWhatDoesNotMatch()
    {
        NavigationModel home = new(null, []) { Name = "Home" };
        NavigationModel other = new(null, []) { Name = "Settings" };
        NavigationVMLeft list = new() { ItemsSource = (NavigationModel[])[home, other] };
        list.Filter = "Ho";
        var filtered = home.Visibility == Visibility.Visible && other.Visibility == Visibility.Collapsed;
        NavigationModel later = new(null, []) { Name = "Away" };
        list.ItemsSource = (NavigationModel[])[later];
        await Assert.That(filtered && later.Visibility == Visibility.Collapsed).IsTrue();
    }
}
