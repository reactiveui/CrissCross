// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Image = Microsoft.UI.Xaml.Controls.Image;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>Checks the attached settings of <see cref="AnimationBehavior"/> through their fields and accessors.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>The largest number of seconds of a duration.</summary>
    private const int LongestSeconds = 1000;

    /// <summary>What an accessor sets the property field reports, and what the field sets the accessor reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AttachedSettings_AreSharedByAccessorAndField() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Image(),
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[1, LongestSeconds], Gen.Bool, Drawn.Of),
            static (image, values) =>
            {
                var (autoStart, cache, design, seconds, forever) = values;
                var duration = new Duration(TimeSpan.FromSeconds(seconds));
                var repeat = forever ? RepeatBehavior.Forever : new RepeatBehavior((double)seconds);
                var ratio = (double)seconds;
                var limits = new ControlResourceLimits();
                using var stream = new MemoryStream();

                AnimationBehavior.SetAutoStart(image, autoStart);
                AnimationBehavior.SetCacheFramesInMemory(image, cache);
                AnimationBehavior.SetAnimateInDesignMode(image, design);
                AnimationBehavior.SetAnimationDuration(image, duration);
                AnimationBehavior.SetAnimationSpeedRatio(image, ratio);
                AnimationBehavior.SetRepeatBehavior(image, repeat);
                AnimationBehavior.SetResourceLimits(image, limits);
                AnimationBehavior.SetSourceStream(image, stream);
                var fields = (bool)image.GetValue(AnimationBehavior.AutoStartProperty) == autoStart
                    && (bool)image.GetValue(AnimationBehavior.CacheFramesInMemoryProperty) == cache
                    && (bool)image.GetValue(AnimationBehavior.AnimateInDesignModeProperty) == design
                    && Equals(image.GetValue(AnimationBehavior.AnimationDurationProperty), duration)
                    && Equals(image.GetValue(AnimationBehavior.AnimationSpeedRatioProperty), ratio)
                    && Equals(image.GetValue(AnimationBehavior.RepeatBehaviorProperty), repeat)
                    && ReferenceEquals(image.GetValue(AnimationBehavior.ResourceLimitsProperty), limits)
                    && ReferenceEquals(image.GetValue(AnimationBehavior.SourceStreamProperty), stream)
                    && image.GetValue(AnimationBehavior.AnimatorProperty) is null;
                var accessors = AnimationBehavior.GetAutoStart(image) == autoStart
                    && AnimationBehavior.GetCacheFramesInMemory(image) == cache
                    && AnimationBehavior.GetAnimateInDesignMode(image) == design
                    && AnimationBehavior.GetAnimationDuration(image) == duration
                    && AnimationBehavior.GetAnimationSpeedRatio(image).Equals(ratio)
                    && AnimationBehavior.GetRepeatBehavior(image).Equals(repeat)
                    && ReferenceEquals(AnimationBehavior.GetResourceLimits(image), limits)
                    && ReferenceEquals(AnimationBehavior.GetSourceStream(image), stream)
                    && AnimationBehavior.GetAnimator(image) is null;
                AnimationBehavior.SetSourceStream(image, null);
                return fields && accessors && AnimationBehavior.GetSourceStream(image) is null;
            })).IsTrue();
}
