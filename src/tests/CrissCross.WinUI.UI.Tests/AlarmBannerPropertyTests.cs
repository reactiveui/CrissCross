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
using AlarmBanner = CrissCross.Reactive.WinUI.UI.Controls.AlarmBanner;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AlarmBanner = CrissCross.WinUI.UI.Controls.AlarmBanner;
using InfoBarSeverity = CrissCross.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="AlarmBanner"/>.</summary>
public sealed partial class AlarmBannerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AlarmBanner(),
                SettingCheck.Of<AlarmBanner, bool>(nameof(AlarmBanner.IsActive), Gen.Bool, static (owner, value) => owner.IsActive = value, static owner => owner.IsActive),
                SettingCheck.Of<AlarmBanner, bool>(
                    nameof(AlarmBanner.IsActive),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(AlarmBanner.IsActiveProperty, value),
                    static owner => owner.IsActive),
                SettingCheck.Of<AlarmBanner, bool>(nameof(AlarmBanner.IsClosable), Gen.Bool, static (owner, value) => owner.IsClosable = value, static owner => owner.IsClosable),
                SettingCheck.Of<AlarmBanner, bool>(
                    nameof(AlarmBanner.IsClosable),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(AlarmBanner.IsClosableProperty, value),
                    static owner => owner.IsClosable),
                SettingCheck.Of<AlarmBanner, string>(nameof(AlarmBanner.Message), Gen.String, static (owner, value) => owner.Message = value, static owner => owner.Message),
                SettingCheck.Of<AlarmBanner, string>(
                    nameof(AlarmBanner.Message),
                    Gen.String,
                    static (owner, value) => owner.SetValue(AlarmBanner.MessageProperty, value),
                    static owner => owner.Message),
                SettingCheck.Of<AlarmBanner, InfoBarSeverity>(
                    nameof(AlarmBanner.Severity),
                    Gen.Enum<InfoBarSeverity>(),
                    static (owner, value) => owner.Severity = value,
                    static owner => owner.Severity),
                SettingCheck.Of<AlarmBanner, InfoBarSeverity>(
                    nameof(AlarmBanner.Severity),
                    Gen.Enum<InfoBarSeverity>(),
                    static (owner, value) => owner.SetValue(AlarmBanner.SeverityProperty, value),
                    static owner => owner.Severity),
                SettingCheck.Of<AlarmBanner, string>(
                    nameof(AlarmBanner.AcknowledgeText),
                    Gen.String,
                    static (owner, value) => owner.AcknowledgeText = value,
                    static owner => owner.AcknowledgeText),
                SettingCheck.Of<AlarmBanner, string>(
                    nameof(AlarmBanner.AcknowledgeText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(AlarmBanner.AcknowledgeTextProperty, value),
                    static owner => owner.AcknowledgeText),
                SettingCheck.Of<AlarmBanner, bool>(
                    nameof(AlarmBanner.IsAcknowledgeVisible),
                    Gen.Bool,
                    static (owner, value) => owner.IsAcknowledgeVisible = value,
                    static owner => owner.IsAcknowledgeVisible),
                SettingCheck.Of<AlarmBanner, bool>(
                    nameof(AlarmBanner.IsAcknowledgeVisible),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(AlarmBanner.IsAcknowledgeVisibleProperty, value),
                    static owner => owner.IsAcknowledgeVisible)) > 0)).IsTrue();
}
