// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI;
using AppBar = CrissCross.Reactive.WinUI.UI.AppBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using AppBar = CrissCross.WinUI.UI.AppBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="AppBar"/>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AppBar(),
                SettingCheck.Of<AppBar, bool>(nameof(AppBar.AppBarEnabled), Gen.Bool, static (owner, value) => owner.AppBarEnabled = value, static owner => owner.AppBarEnabled),
                SettingCheck.Of<AppBar, bool>(
                    nameof(AppBar.AppBarEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(AppBar.AppBarEnabledProperty, value),
                    static owner => owner.AppBarEnabled),
                SettingCheck.Of<AppBar, ObservableCollection<FrameworkElement>>(
                    nameof(AppBar.AppBarLeft),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.AppBarLeft = value,
                    static owner => owner.AppBarLeft),
                SettingCheck.Of<AppBar, ObservableCollection<FrameworkElement>>(
                    nameof(AppBar.AppBarLeft),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(AppBar.AppBarLeftProperty, value),
                    static owner => owner.AppBarLeft),
                SettingCheck.Of<AppBar, ObservableCollection<FrameworkElement>>(
                    nameof(AppBar.AppBarRight),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.AppBarRight = value,
                    static owner => owner.AppBarRight),
                SettingCheck.Of<AppBar, ObservableCollection<FrameworkElement>>(
                    nameof(AppBar.AppBarRight),
                    Gen.Const(static () => new ObservableCollection<FrameworkElement>()),
                    static (owner, value) => owner.SetValue(AppBar.AppBarRightProperty, value),
                    static owner => owner.AppBarRight)) > 0)).IsTrue();
}
