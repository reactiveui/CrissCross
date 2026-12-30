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
using NavigationViewItemHeader = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItemHeader;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using NavigationViewItemHeader = CrissCross.WinUI.UI.Controls.NavigationViewItemHeader;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="NavigationViewItemHeader"/>.</summary>
public sealed partial class NavigationViewItemHeaderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NavigationViewItemHeader(),
                SettingCheck.Of<NavigationViewItemHeader, string>(
                    nameof(NavigationViewItemHeader.Text),
                    Gen.String,
                    static (owner, value) => owner.Text = value,
                    static owner => owner.Text),
                SettingCheck.Of<NavigationViewItemHeader, string>(
                    nameof(NavigationViewItemHeader.Text),
                    Gen.String,
                    static (owner, value) => owner.SetValue(NavigationViewItemHeader.TextProperty, value),
                    static owner => owner.Text),
                SettingCheck.Of<NavigationViewItemHeader, IconElement?>(
                    nameof(NavigationViewItemHeader.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<NavigationViewItemHeader, IconElement?>(
                    nameof(NavigationViewItemHeader.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(NavigationViewItemHeader.IconProperty, value),
                    static owner => owner.Icon)) > 0)).IsTrue();
}
