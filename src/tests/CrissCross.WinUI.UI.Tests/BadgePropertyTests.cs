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
using Badge = CrissCross.Reactive.WinUI.UI.Controls.Badge;
using ControlAppearance = CrissCross.Reactive.WinUI.UI.Controls.ControlAppearance;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Badge = CrissCross.WinUI.UI.Controls.Badge;
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Badge"/>.</summary>
public sealed class BadgePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Badge(),
                SettingCheck.Of<Badge, ControlAppearance>(
                    nameof(Badge.Appearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.Appearance = value,
                    static owner => owner.Appearance),
                SettingCheck.Of<Badge, ControlAppearance>(
                    nameof(Badge.Appearance),
                    Gen.Enum<ControlAppearance>(),
                    static (owner, value) => owner.SetValue(Badge.AppearanceProperty, value),
                    static owner => owner.Appearance)) > 0)).IsTrue();
}
