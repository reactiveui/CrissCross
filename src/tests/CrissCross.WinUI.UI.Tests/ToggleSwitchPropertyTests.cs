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
using ToggleSwitch = CrissCross.Reactive.WinUI.UI.Controls.ToggleSwitch;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ToggleSwitch = CrissCross.WinUI.UI.Controls.ToggleSwitch;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ToggleSwitch"/>.</summary>
public sealed partial class ToggleSwitchPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ToggleSwitch(),
                SettingCheck.Of<ToggleSwitch, object?>(
                    nameof(ToggleSwitch.OffContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.OffContent = value,
                    static owner => owner.OffContent),
                SettingCheck.Of<ToggleSwitch, object?>(
                    nameof(ToggleSwitch.OffContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(ToggleSwitch.OffContentProperty, value),
                    static owner => owner.OffContent),
                SettingCheck.Of<ToggleSwitch, object?>(
                    nameof(ToggleSwitch.OnContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.OnContent = value,
                    static owner => owner.OnContent),
                SettingCheck.Of<ToggleSwitch, object?>(
                    nameof(ToggleSwitch.OnContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(ToggleSwitch.OnContentProperty, value),
                    static owner => owner.OnContent)) > 0)).IsTrue();
}
