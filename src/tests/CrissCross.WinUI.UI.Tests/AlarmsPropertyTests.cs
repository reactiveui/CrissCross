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
using Alarms = CrissCross.Reactive.WinUI.UI.Controls.Alarms;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Alarms = CrissCross.WinUI.UI.Controls.Alarms;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Alarms"/>.</summary>
public sealed class AlarmsPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Alarms(),
                SettingCheck.Of<Alarms, object?>(
                    nameof(Alarms.AlarmItems),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.AlarmItems = value,
                    static owner => owner.AlarmItems),
                SettingCheck.Of<Alarms, object?>(
                    nameof(Alarms.AlarmItems),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(Alarms.AlarmItemsProperty, value),
                    static owner => owner.AlarmItems)) > 0)).IsTrue();
}
