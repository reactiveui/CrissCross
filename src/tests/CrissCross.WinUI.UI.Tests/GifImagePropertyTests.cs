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
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using ControlResourceLimits = CrissCross.Reactive.WinUI.UI.ControlResourceLimits;
using GifImage = CrissCross.Reactive.WinUI.UI.Controls.GifImage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using ControlResourceLimits = CrissCross.WinUI.UI.ControlResourceLimits;
using GifImage = CrissCross.WinUI.UI.Controls.GifImage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="GifImage"/>.</summary>
public sealed partial class GifImagePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GifImage(),
                SettingCheck.Of<GifImage, Uri?>(
                    nameof(GifImage.Source),
                    ValidValues.Count.Select(static number => new Uri($"https://example.com/{number}")).Null(),
                    static (owner, value) => owner.Source = value,
                    static owner => owner.Source),
                SettingCheck.Of<GifImage, Uri?>(
                    nameof(GifImage.Source),
                    ValidValues.Count.Select(static number => new Uri($"https://example.com/{number}")).Null(),
                    static (owner, value) => owner.SetValue(GifImage.SourceProperty, value),
                    static owner => owner.Source),
                SettingCheck.Of<GifImage, Stretch>(nameof(GifImage.Stretch), Gen.Enum<Stretch>(), static (owner, value) => owner.Stretch = value, static owner => owner.Stretch),
                SettingCheck.Of<GifImage, Stretch>(
                    nameof(GifImage.Stretch),
                    Gen.Enum<Stretch>(),
                    static (owner, value) => owner.SetValue(GifImage.StretchProperty, value),
                    static owner => owner.Stretch),
                SettingCheck.Of<GifImage, StretchDirection>(
                    nameof(GifImage.StretchDirection),
                    Gen.Enum<StretchDirection>(),
                    static (owner, value) => owner.StretchDirection = value,
                    static owner => owner.StretchDirection),
                SettingCheck.Of<GifImage, StretchDirection>(
                    nameof(GifImage.StretchDirection),
                    Gen.Enum<StretchDirection>(),
                    static (owner, value) => owner.SetValue(GifImage.StretchDirectionProperty, value),
                    static owner => owner.StretchDirection),
                SettingCheck.Of<GifImage, double?>(
                    nameof(GifImage.AnimationSpeedRatio),
                    ValidValues.Fraction.Nullable(),
                    static (owner, value) => owner.AnimationSpeedRatio = value,
                    static owner => owner.AnimationSpeedRatio),
                SettingCheck.Of<GifImage, double?>(
                    nameof(GifImage.AnimationSpeedRatio),
                    ValidValues.Fraction.Nullable(),
                    static (owner, value) => owner.SetValue(GifImage.AnimationSpeedRatioProperty, value),
                    static owner => owner.AnimationSpeedRatio),
                SettingCheck.Of<GifImage, bool>(
                    nameof(GifImage.AnimateInDesignMode),
                    Gen.Bool,
                    static (owner, value) => owner.AnimateInDesignMode = value,
                    static owner => owner.AnimateInDesignMode)) > 0)).IsTrue();

    /// <summary>Checks the settings from AnimateInDesignMode on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromAnimateInDesignMode_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GifImage(),
                SettingCheck.Of<GifImage, bool>(
                    nameof(GifImage.AnimateInDesignMode),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(GifImage.AnimateInDesignModeProperty, value),
                    static owner => owner.AnimateInDesignMode),
                SettingCheck.Of<GifImage, bool>(nameof(GifImage.AutoStart), Gen.Bool, static (owner, value) => owner.AutoStart = value, static owner => owner.AutoStart),
                SettingCheck.Of<GifImage, bool>(
                    nameof(GifImage.AutoStart),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(GifImage.AutoStartProperty, value),
                    static owner => owner.AutoStart),
                SettingCheck.Of<GifImage, ControlResourceLimits?>(
                    nameof(GifImage.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.ResourceLimits = value,
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<GifImage, ControlResourceLimits?>(
                    nameof(GifImage.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.SetValue(GifImage.ResourceLimitsProperty, value),
                    static owner => owner.ResourceLimits)) > 0)).IsTrue();
}
