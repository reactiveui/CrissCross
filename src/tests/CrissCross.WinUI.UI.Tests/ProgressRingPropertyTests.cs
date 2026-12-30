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
using ProgressRing = CrissCross.Reactive.WinUI.UI.Controls.ProgressRing;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ProgressRing = CrissCross.WinUI.UI.Controls.ProgressRing;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ProgressRing"/>.</summary>
public sealed partial class ProgressRingPropertyTests
{
    /// <summary>The largest difference between two angles that are the same.</summary>
    private const double Tolerance = 0.000_001D;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ProgressRing(),
                SettingCheck.Of<ProgressRing, double>(
                    nameof(ProgressRing.Progress),
                    ValidValues.Number,
                    static (owner, value) => owner.Progress = value,
                    static owner => owner.Progress),
                SettingCheck.Of<ProgressRing, double>(
                    nameof(ProgressRing.Progress),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(ProgressRing.ProgressProperty, value),
                    static owner => owner.Progress),
                SettingCheck.Of<ProgressRing, bool>(
                    nameof(ProgressRing.IsIndeterminate),
                    Gen.Bool,
                    static (owner, value) => owner.IsIndeterminate = value,
                    static owner => owner.IsIndeterminate),
                SettingCheck.Of<ProgressRing, bool>(
                    nameof(ProgressRing.IsIndeterminate),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ProgressRing.IsIndeterminateProperty, value),
                    static owner => owner.IsIndeterminate),
                SettingCheck.Of<ProgressRing, Brush?>(
                    nameof(ProgressRing.CoverRingStroke),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.CoverRingStroke = value,
                    static owner => owner.CoverRingStroke)) > 0)).IsTrue();

    /// <summary>Being active and being indeterminate are the same setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_AndIsIndeterminate_AreTheSame()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[1, 8].Sample(
            writes =>
            {
                inputs++;
                var ring = new ProgressRing();
                foreach (var (useActive, value) in writes)
                {
                    if (useActive)
                    {
                        ring.IsActive = value;
                    }
                    else
                    {
                        ring.IsIndeterminate = value;
                    }

                    failures += ring.IsActive == value && ring.IsIndeterminate == value ? 0 : 1;
                }
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }

    /// <summary>Checks the settings from CoverRingStroke on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromCoverRingStroke_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ProgressRing(),
                SettingCheck.Of<ProgressRing, Brush?>(
                    nameof(ProgressRing.CoverRingStroke),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(ProgressRing.CoverRingStrokeProperty, value),
                    static owner => owner.CoverRingStroke),
                SettingCheck.Of<ProgressRing, Visibility>(
                    nameof(ProgressRing.CoverRingVisibility),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.CoverRingVisibility = value,
                    static owner => owner.CoverRingVisibility),
                SettingCheck.Of<ProgressRing, Visibility>(
                    nameof(ProgressRing.CoverRingVisibility),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(ProgressRing.CoverRingVisibilityProperty, value),
                    static owner => owner.CoverRingVisibility),
                SettingCheck.Of<ProgressRing, double>(
                    nameof(ProgressRing.EngAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.EngAngle = value,
                    static owner => owner.EngAngle),
                SettingCheck.Of<ProgressRing, double>(
                    nameof(ProgressRing.EngAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.SetValue(ProgressRing.EngAngleProperty, value),
                    static owner => owner.EngAngle)) > 0)).IsTrue();

    /// <summary>Each new progress draws the arc to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_SetsTheEndAngle()
    {
        var failures = 0;
        var inputs = 0;
        ValidValues.Number.Array[1, 6].Sample(
            writes =>
            {
                inputs++;
                var ring = new ProgressRing();
                foreach (var progress in writes)
                {
                    ring.Progress = progress;
                    var expected = ProgressRing.GetEndAngle(progress);
                    failures += Math.Abs(ring.EngAngle - expected) < Tolerance ? 0 : 1;
                }
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
