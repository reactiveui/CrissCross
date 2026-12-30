// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the mapping from the library's choices to the values Windows takes.</summary>
public sealed class UnsafeReflectionTests
{
    /// <summary>Each backdrop has its Windows value.</summary>
    /// <param name="backdrop">The choice.</param>
    /// <param name="expected">The name of the Windows value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(WindowBackdropType.Auto, "DWMSBT_AUTO")]
    [Arguments(WindowBackdropType.Mica, "DWMSBT_MAINWINDOW")]
    [Arguments(WindowBackdropType.Acrylic, "DWMSBT_TRANSIENTWINDOW")]
    [Arguments(WindowBackdropType.Tabbed, "DWMSBT_TABBEDWINDOW")]
    [Arguments(WindowBackdropType.None, "DWMSBT_NONE")]
    public async Task Cast_MapsEachBackdrop(WindowBackdropType backdrop, string expected) =>
        await Assert.That(UnsafeReflection.Cast(backdrop).ToString()).IsEqualTo(expected);

    /// <summary>Each corner preference has its Windows value.</summary>
    /// <param name="corner">The choice.</param>
    /// <param name="expected">The name of the Windows value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(WindowCornerPreference.Default, "DEFAULT")]
    [Arguments(WindowCornerPreference.DoNotRound, "DONOTROUND")]
    [Arguments(WindowCornerPreference.Round, "ROUND")]
    [Arguments(WindowCornerPreference.RoundSmall, "ROUNDSMALL")]
    public async Task Cast_MapsEachCorner(WindowCornerPreference corner, string expected) =>
        await Assert.That(UnsafeReflection.Cast(corner).ToString()).IsEqualTo(expected);

    /// <summary>Each progress state has its Windows flag.</summary>
    /// <param name="state">The choice.</param>
    /// <param name="expected">The name of the Windows flag.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TaskBarProgressState.None, "TBPF_NOPROGRESS")]
    [Arguments(TaskBarProgressState.Indeterminate, "TBPF_INDETERMINATE")]
    [Arguments(TaskBarProgressState.Normal, "TBPF_NORMAL")]
    [Arguments(TaskBarProgressState.Error, "TBPF_ERROR")]
    [Arguments(TaskBarProgressState.Paused, "TBPF_PAUSED")]
    public async Task Cast_MapsEachProgressState(TaskBarProgressState state, string expected) =>
        await Assert.That(UnsafeReflection.Cast(state).ToString()).IsEqualTo(expected);
}
