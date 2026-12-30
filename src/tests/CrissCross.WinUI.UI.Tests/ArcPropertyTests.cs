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
using Arc = CrissCross.Reactive.WinUI.UI.Controls.Arc;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Arc = CrissCross.WinUI.UI.Controls.Arc;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Arc"/>.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Arc(),
                SettingCheck.Of<Arc, double>(nameof(Arc.StartAngle), ValidValues.Angle, static (owner, value) => owner.StartAngle = value, static owner => owner.StartAngle),
                SettingCheck.Of<Arc, double>(
                    nameof(Arc.StartAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.SetValue(Arc.StartAngleProperty, value),
                    static owner => owner.StartAngle),
                SettingCheck.Of<Arc, double>(nameof(Arc.EndAngle), ValidValues.Angle, static (owner, value) => owner.EndAngle = value, static owner => owner.EndAngle),
                SettingCheck.Of<Arc, double>(
                    nameof(Arc.EndAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.SetValue(Arc.EndAngleProperty, value),
                    static owner => owner.EndAngle),
                SettingCheck.Of<Arc, SweepDirection>(
                    nameof(Arc.SweepDirection),
                    Gen.Enum<SweepDirection>(),
                    static (owner, value) => owner.SweepDirection = value,
                    static owner => owner.SweepDirection),
                SettingCheck.Of<Arc, SweepDirection>(
                    nameof(Arc.SweepDirection),
                    Gen.Enum<SweepDirection>(),
                    static (owner, value) => owner.SetValue(Arc.SweepDirectionProperty, value),
                    static owner => owner.SweepDirection)) > 0)).IsTrue();
}
