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
using AlarmItem = CrissCross.Reactive.WinUI.UI.Controls.AlarmItem;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AlarmItem = CrissCross.WinUI.UI.Controls.AlarmItem;
using InfoBarSeverity = CrissCross.WinUI.UI.Controls.InfoBarSeverity;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="AlarmItem"/>.</summary>
public sealed class AlarmItemPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AlarmItem(),
                SettingCheck.Of<AlarmItem, bool>(nameof(AlarmItem.IsActive), Gen.Bool, static (owner, value) => owner.IsActive = value, static owner => owner.IsActive),
                SettingCheck.Of<AlarmItem, bool>(nameof(AlarmItem.IsClosable), Gen.Bool, static (owner, value) => owner.IsClosable = value, static owner => owner.IsClosable),
                SettingCheck.Of<AlarmItem, bool>(
                    nameof(AlarmItem.IsAcknowledgeVisible),
                    Gen.Bool,
                    static (owner, value) => owner.IsAcknowledgeVisible = value,
                    static owner => owner.IsAcknowledgeVisible),
                SettingCheck.Of<AlarmItem, string>(nameof(AlarmItem.Message), Gen.String, static (owner, value) => owner.Message = value, static owner => owner.Message),
                SettingCheck.Of<AlarmItem, InfoBarSeverity>(
                    nameof(AlarmItem.Severity),
                    Gen.Enum<InfoBarSeverity>(),
                    static (owner, value) => owner.Severity = value,
                    static owner => owner.Severity),
                SettingCheck.Of<AlarmItem, string>(
                    nameof(AlarmItem.AcknowledgeText),
                    Gen.String,
                    static (owner, value) => owner.AcknowledgeText = value,
                    static owner => owner.AcknowledgeText)) > 0)).IsTrue();
}
