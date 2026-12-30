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
using BreadcrumbBarItem = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBarItem;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBarItem = CrissCross.WinUI.UI.Controls.BreadcrumbBarItem;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="BreadcrumbBarItem"/>.</summary>
public sealed partial class BreadcrumbBarItemPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BreadcrumbBarItem(),
                SettingCheck.Of<BreadcrumbBarItem, Type>(
                    nameof(BreadcrumbBarItem.NavigationType),
                    Gen.OneOf(typeof(int), typeof(string)),
                    static (owner, value) => owner.NavigationType = value,
                    static owner => owner.NavigationType),
                SettingCheck.Of<BreadcrumbBarItem, Type>(
                    nameof(BreadcrumbBarItem.NavigationType),
                    Gen.OneOf(typeof(int), typeof(string)),
                    static (owner, value) => owner.SetValue(BreadcrumbBarItem.NavigationTypeProperty, value),
                    static owner => owner.NavigationType),
                SettingCheck.Of<BreadcrumbBarItem, IconElement?>(
                    nameof(BreadcrumbBarItem.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<BreadcrumbBarItem, IconElement?>(
                    nameof(BreadcrumbBarItem.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(BreadcrumbBarItem.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<BreadcrumbBarItem, Thickness>(
                    nameof(BreadcrumbBarItem.IconMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.IconMargin = value,
                    static owner => owner.IconMargin),
                SettingCheck.Of<BreadcrumbBarItem, Thickness>(
                    nameof(BreadcrumbBarItem.IconMargin),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.SetValue(BreadcrumbBarItem.IconMarginProperty, value),
                    static owner => owner.IconMargin),
                SettingCheck.Of<BreadcrumbBarItem, bool>(nameof(BreadcrumbBarItem.IsLast), Gen.Bool, static (owner, value) => owner.IsLast = value, static owner => owner.IsLast),
                SettingCheck.Of<BreadcrumbBarItem, bool>(
                    nameof(BreadcrumbBarItem.IsLast),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(BreadcrumbBarItem.IsLastProperty, value),
                    static owner => owner.IsLast)) > 0)).IsTrue();
}
