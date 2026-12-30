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
using ThumbRate = CrissCross.Reactive.WinUI.UI.Controls.ThumbRate;
using ThumbRateState = CrissCross.Reactive.WinUI.UI.Controls.ThumbRateState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ThumbRate = CrissCross.WinUI.UI.Controls.ThumbRate;
using ThumbRateState = CrissCross.WinUI.UI.Controls.ThumbRateState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ThumbRate"/>.</summary>
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ThumbRate(),
                SettingCheck.Of<ThumbRate, ThumbRateState>(
                    nameof(ThumbRate.State),
                    Gen.Enum<ThumbRateState>(),
                    static (owner, value) => owner.State = value,
                    static owner => owner.State),
                SettingCheck.Of<ThumbRate, ThumbRateState>(
                    nameof(ThumbRate.State),
                    Gen.Enum<ThumbRateState>(),
                    static (owner, value) => owner.SetValue(ThumbRate.StateProperty, value),
                    static owner => owner.State)) > 0)).IsTrue();
}
