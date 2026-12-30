// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
#else
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>UnsafeReflection</c>.</summary>
public sealed class UnsafeReflectionPropertyTests
{
    /// <summary>A number no taskbar state has.</summary>
    private const int UnknownState = 99;

    /// <summary>A taskbar state outside the known ones shows no progress.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Cast_OfAnUnknownState_ShowsNoProgress() =>
        await Assert.That(UnsafeReflection.Cast((TaskBarProgressState)UnknownState)).IsEqualTo(ShObjIdl.ProgressFlag.TBPF_NOPROGRESS);
}
