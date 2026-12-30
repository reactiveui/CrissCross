// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="GifImage"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class GifImagePropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>The step that pauses an animation.</summary>
    private const int Pause = 2;

    /// <summary>Checks <c>CornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.CornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.CornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.CornerRadiusProperty.Name).IsEqualTo(nameof(GifImage.CornerRadius));
    }

    /// <summary>Checks <c>StretchDirection</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StretchDirection_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Media.StretchDirection>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.StretchDirection = value;
                return EqualityComparer<global::Avalonia.Media.StretchDirection>.Default.Equals(
                    target.StretchDirection,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.StretchDirectionProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.StretchDirectionProperty.Name).IsEqualTo(nameof(GifImage.StretchDirection));
    }

    /// <summary>Checks <c>SourceUri</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SourceUri_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Int[0, Largest].Select(static value => new Uri($"https://example.test/{value}")),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SourceUri = value;
                return EqualityComparer<Uri?>.Default.Equals(
                    target.SourceUri,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.SourceUriProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.SourceUriProperty.Name).IsEqualTo(nameof(GifImage.SourceUri));
    }

    /// <summary>Checks <c>AutoStart</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoStart_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AutoStart = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.AutoStart,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.AutoStartProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.AutoStartProperty.Name).IsEqualTo(nameof(GifImage.AutoStart));
    }

    /// <summary>Checks <c>RepeatCount</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RepeatCount_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RepeatCount = value;
                return EqualityComparer<int>.Default.Equals(
                    target.RepeatCount,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.RepeatCountProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.RepeatCountProperty.Name).IsEqualTo(nameof(GifImage.RepeatCount));
    }

    /// <summary>Checks <c>AnimationSpeedRatio</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationSpeedRatio_GivesBackWhatIsSet()
    {
        var unset = new GifImage().AnimationSpeedRatio;
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AnimationSpeedRatio = value;
                return EqualityComparer<double?>.Default.Equals(
                    target.AnimationSpeedRatio,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.AnimationSpeedRatioProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(unset).IsNull();
        await Assert.That(GifImage.AnimationSpeedRatioProperty.Name).IsEqualTo(nameof(GifImage.AnimationSpeedRatio));
    }

    /// <summary>Checks <c>IsAnimating</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAnimating_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsAnimating = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsAnimating,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.IsAnimatingProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.IsAnimatingProperty.Name).IsEqualTo(nameof(GifImage.IsAnimating));
    }

    /// <summary>Checks <c>CurrentFrameIndex</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentFrameIndex_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GifImage()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CurrentFrameIndex = value;
                return EqualityComparer<int>.Default.Equals(
                    target.CurrentFrameIndex,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GifImage.CurrentFrameIndexProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GifImage.CurrentFrameIndexProperty.Name).IsEqualTo(nameof(GifImage.CurrentFrameIndex));
    }

    /// <summary>Checks an animation is started, stopped and reset by its methods.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GifImage_FollowsItsAnimationMethods()
    {
        var image = new GifImage();
        Gen.Int[0, 3].Array[0, 8].Sample(
            steps =>
            {
                var animating = image.IsAnimating;
                foreach (var step in steps)
                {
                    Action action = step switch
                    {
                        0 => image.StartAnimation,
                        1 => image.StopAnimation,
                        Pause => image.PauseAnimation,
                        _ => image.ResetAnimation,
                    };
                    action();
                    animating = step == 0;
                }

                return image.IsAnimating == animating;
            },
            threads: 1);
        image.ResetAnimation();

        await Assert.That(image.CurrentFrameIndex).IsEqualTo(0);
    }
}
