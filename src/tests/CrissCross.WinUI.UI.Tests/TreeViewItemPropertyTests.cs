// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using TreeViewItem = CrissCross.Reactive.WinUI.UI.Controls.TreeViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using TreeViewItem = CrissCross.WinUI.UI.Controls.TreeViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TreeViewItem"/>.</summary>
public sealed partial class TreeViewItemPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TreeViewItem(),
                SettingCheck.Of<TreeViewItem, Visibility>(
                    nameof(TreeViewItem.IconVisibility),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.IconVisibility = value,
                    static owner => owner.IconVisibility),
                SettingCheck.Of<TreeViewItem, Visibility>(
                    nameof(TreeViewItem.IconVisibility),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(TreeViewItem.IconVisibilityProperty, value),
                    static owner => owner.IconVisibility)) > 0)).IsTrue();

    /// <summary>A new icon is kept and is shown, and no icon is hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_SetsTheIconVisibility()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null().Array[1, 6].Sample(
            icons =>
            {
                inputs++;
                var item = new TreeViewItem();
                foreach (var icon in icons)
                {
                    item.Icon = icon;
                    var expected = icon is null ? Visibility.Collapsed : Visibility.Visible;
                    failures += ReferenceEquals(item.Icon, icon) && item.IconVisibility == expected ? 0 : 1;
                }
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
