// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>GifImage</c>.</summary>
public sealed class GifImagePropertyTests
{
    /// <summary>Verifies Stretch keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stretch_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.StretchProperty,
            Gen.Enum<Stretch>(),
            static (owner, value) => owner.Stretch = value,
            static owner => owner.Stretch)).IsTrue();

    /// <summary>Verifies StretchDirection keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StretchDirection_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.StretchDirectionProperty,
            Gen.Enum<StretchDirection>(),
            static (owner, value) => owner.StretchDirection = value,
            static owner => owner.StretchDirection)).IsTrue();

    /// <summary>Verifies CornerRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.CornerRadiusProperty,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();

    /// <summary>Verifies RepeatBehavior reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RepeatBehavior_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new GifImage(),
            GifImage.RepeatBehaviorProperty,
            static owner => owner.RepeatBehavior)).IsTrue();

    /// <summary>Verifies AnimationSpeedRatio keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationSpeedRatio_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.AnimationSpeedRatioProperty,
            UiValues.Number.Nullable(),
            static (owner, value) => owner.AnimationSpeedRatio = value,
            static owner => owner.AnimationSpeedRatio)).IsTrue();

    /// <summary>Verifies AnimationDuration keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationDuration_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.AnimationDurationProperty,
            ObjectValues.Durations,
            static (owner, value) => owner.AnimationDuration = value,
            static owner => owner.AnimationDuration)).IsTrue();

    /// <summary>Verifies AnimateInDesignMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimateInDesignMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.AnimateInDesignModeProperty,
            UiValues.Flag,
            static (owner, value) => owner.AnimateInDesignMode = value,
            static owner => owner.AnimateInDesignMode)).IsTrue();

    /// <summary>Verifies AutoStart keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoStart_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.AutoStartProperty,
            UiValues.Flag,
            static (owner, value) => owner.AutoStart = value,
            static owner => owner.AutoStart)).IsTrue();

    /// <summary>The repeat behavior is read back, and the corners start square.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RepeatBehavior_ReadsBackWhatWasSet()
    {
        var gif = new GifImage { RepeatBehavior = RepeatBehavior.Forever };
        await Assert.That(gif.RepeatBehavior == RepeatBehavior.Forever && gif.InnerCornerRadius == default).IsTrue();
    }
}
