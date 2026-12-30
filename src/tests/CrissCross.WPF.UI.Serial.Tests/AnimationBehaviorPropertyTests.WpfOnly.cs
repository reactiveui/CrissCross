// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>AnimationBehavior</c>.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies the attached AnimateInDesignMode value is kept on the element it is set on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimateInDesignMode_IsKeptOnTheElement() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new System.Windows.Controls.Button(),
            AnimationBehavior.AnimateInDesignModeProperty,
            UiValues.Flag,
            AnimationBehavior.SetAnimateInDesignMode,
            AnimationBehavior.GetAnimateInDesignMode)).IsTrue();

    /// <summary>Verifies the attached AutoStart value is kept on the element it is set on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoStart_IsKeptOnTheElement() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new System.Windows.Controls.Button(),
            AnimationBehavior.AutoStartProperty,
            UiValues.Flag,
            AnimationBehavior.SetAutoStart,
            AnimationBehavior.GetAutoStart)).IsTrue();

    /// <summary>Verifies the attached CacheFramesInMemory value is kept on the element it is set on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CacheFramesInMemory_IsKeptOnTheElement() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new System.Windows.Controls.Button(),
            AnimationBehavior.CacheFramesInMemoryProperty,
            UiValues.Flag,
            AnimationBehavior.SetCacheFramesInMemory,
            AnimationBehavior.GetCacheFramesInMemory)).IsTrue();
}
