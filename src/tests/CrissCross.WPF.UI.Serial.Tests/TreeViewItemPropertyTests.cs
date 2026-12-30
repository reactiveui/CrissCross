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
using TreeViewItem = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.TreeViewItem;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TreeViewItem</c>.</summary>
public sealed class TreeViewItemPropertyTests
{
    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TreeViewItem(),
            TreeViewItem.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies IconVisibility keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconVisibility_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TreeViewItem(),
            TreeViewItem.IconVisibilityProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.IconVisibility = value,
            static owner => owner.IconVisibility)).IsTrue();

    /// <summary>A tree item shows its icon only while it has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TreeViewItem_ShowsItsIconOnlyWithOne()
    {
        var item = new TreeViewItem();
        var without = item.IconVisibility;
        item.Icon = new SymbolIcon();
        var with = item.IconVisibility;
        item.Icon = null;
        await Assert.That(without == Visibility.Collapsed && with == Visibility.Visible && item.IconVisibility == Visibility.Collapsed).IsTrue();
    }
}
