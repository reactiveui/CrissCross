// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>AnimationBehavior</c>.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies the attached AnimateInDesignMode is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimateInDesignMode_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TargetAndOther(new Canvas(), new Canvas()),
            UiValues.Flag,
            static (pair, value) =>
            {
                var before = AnimationBehavior.GetAnimateInDesignMode(pair.Other);
                AnimationBehavior.SetAnimateInDesignMode(pair.Target, value);
                return Equals(AnimationBehavior.GetAnimateInDesignMode(pair.Target), value) && Equals(AnimationBehavior.GetAnimateInDesignMode(pair.Other), before);
            })).IsTrue();

    /// <summary>Verifies the attached AnimationDuration is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationDuration_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TargetAndOther(new Canvas(), new Canvas()),
            ObjectValues.Durations,
            static (pair, value) =>
            {
                var before = AnimationBehavior.GetAnimationDuration(pair.Other);
                AnimationBehavior.SetAnimationDuration(pair.Target, value);
                return Equals(AnimationBehavior.GetAnimationDuration(pair.Target), value) && Equals(AnimationBehavior.GetAnimationDuration(pair.Other), before);
            })).IsTrue();

    /// <summary>Verifies the attached AnimationSpeedRatio is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationSpeedRatio_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TargetAndOther(new Canvas(), new Canvas()),
            UiValues.Number.Nullable(),
            static (pair, value) =>
            {
                var before = AnimationBehavior.GetAnimationSpeedRatio(pair.Other);
                AnimationBehavior.SetAnimationSpeedRatio(pair.Target, value);
                return Equals(AnimationBehavior.GetAnimationSpeedRatio(pair.Target), value) && Equals(AnimationBehavior.GetAnimationSpeedRatio(pair.Other), before);
            })).IsTrue();

    /// <summary>Verifies the attached AutoStart is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoStart_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TargetAndOther(new Canvas(), new Canvas()),
            UiValues.Flag,
            static (pair, value) =>
            {
                var before = AnimationBehavior.GetAutoStart(pair.Other);
                AnimationBehavior.SetAutoStart(pair.Target, value);
                return Equals(AnimationBehavior.GetAutoStart(pair.Target), value) && Equals(AnimationBehavior.GetAutoStart(pair.Other), before);
            })).IsTrue();

    /// <summary>Verifies the attached CacheFramesInMemory is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CacheFramesInMemory_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TargetAndOther(new Canvas(), new Canvas()),
            UiValues.Flag,
            static (pair, value) =>
            {
                var before = AnimationBehavior.GetCacheFramesInMemory(pair.Other);
                AnimationBehavior.SetCacheFramesInMemory(pair.Target, value);
                return Equals(AnimationBehavior.GetCacheFramesInMemory(pair.Target), value) && Equals(AnimationBehavior.GetCacheFramesInMemory(pair.Other), before);
            })).IsTrue();
}
