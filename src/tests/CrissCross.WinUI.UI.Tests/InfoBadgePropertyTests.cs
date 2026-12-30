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
using InfoBadge = CrissCross.Reactive.WinUI.UI.Controls.InfoBadge;
using InfoBadgeSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBadgeSeverity;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using InfoBadge = CrissCross.WinUI.UI.Controls.InfoBadge;
using InfoBadgeSeverity = CrissCross.WinUI.UI.Controls.InfoBadgeSeverity;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="InfoBadge"/>.</summary>
public sealed partial class InfoBadgePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new InfoBadge(),
                SettingCheck.Of<InfoBadge, InfoBadgeSeverity>(
                    nameof(InfoBadge.Severity),
                    Gen.Enum<InfoBadgeSeverity>(),
                    static (owner, value) => owner.Severity = value,
                    static owner => owner.Severity),
                SettingCheck.Of<InfoBadge, InfoBadgeSeverity>(
                    nameof(InfoBadge.Severity),
                    Gen.Enum<InfoBadgeSeverity>(),
                    static (owner, value) => owner.SetValue(InfoBadge.SeverityProperty, value),
                    static owner => owner.Severity),
                SettingCheck.Of<InfoBadge, string>(nameof(InfoBadge.Value), Gen.String, static (owner, value) => owner.Value = value, static owner => owner.Value),
                SettingCheck.Of<InfoBadge, string>(
                    nameof(InfoBadge.Value),
                    Gen.String,
                    static (owner, value) => owner.SetValue(InfoBadge.ValueProperty, value),
                    static owner => owner.Value),
                SettingCheck.Of<InfoBadge, IconElement?>(
                    nameof(InfoBadge.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<InfoBadge, IconElement?>(
                    nameof(InfoBadge.Icon),
                    Gen.Const(static () => (IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
                    static (owner, value) => owner.SetValue(InfoBadge.IconProperty, value),
                    static owner => owner.Icon)) > 0)).IsTrue();
}
