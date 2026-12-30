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
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using InfoBarSeverity = CrissCross.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="InfoBar"/>.</summary>
public sealed partial class InfoBarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new InfoBar(),
                SettingCheck.Of<InfoBar, bool>(nameof(InfoBar.IsClosable), Gen.Bool, static (owner, value) => owner.IsClosable = value, static owner => owner.IsClosable),
                SettingCheck.Of<InfoBar, bool>(
                    nameof(InfoBar.IsClosable),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(InfoBar.IsClosableProperty, value),
                    static owner => owner.IsClosable),
                SettingCheck.Of<InfoBar, bool>(nameof(InfoBar.IsOpen), Gen.Bool, static (owner, value) => owner.IsOpen = value, static owner => owner.IsOpen),
                SettingCheck.Of<InfoBar, bool>(
                    nameof(InfoBar.IsOpen),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(InfoBar.IsOpenProperty, value),
                    static owner => owner.IsOpen),
                SettingCheck.Of<InfoBar, string>(nameof(InfoBar.Title), Gen.String, static (owner, value) => owner.Title = value, static owner => owner.Title),
                SettingCheck.Of<InfoBar, string>(
                    nameof(InfoBar.Title),
                    Gen.String,
                    static (owner, value) => owner.SetValue(InfoBar.TitleProperty, value),
                    static owner => owner.Title),
                SettingCheck.Of<InfoBar, string>(nameof(InfoBar.Message), Gen.String, static (owner, value) => owner.Message = value, static owner => owner.Message),
                SettingCheck.Of<InfoBar, string>(
                    nameof(InfoBar.Message),
                    Gen.String,
                    static (owner, value) => owner.SetValue(InfoBar.MessageProperty, value),
                    static owner => owner.Message),
                SettingCheck.Of<InfoBar, InfoBarSeverity>(
                    nameof(InfoBar.Severity),
                    Gen.Enum<InfoBarSeverity>(),
                    static (owner, value) => owner.Severity = value,
                    static owner => owner.Severity),
                SettingCheck.Of<InfoBar, InfoBarSeverity>(
                    nameof(InfoBar.Severity),
                    Gen.Enum<InfoBarSeverity>(),
                    static (owner, value) => owner.SetValue(InfoBar.SeverityProperty, value),
                    static owner => owner.Severity)) > 0)).IsTrue();
}
